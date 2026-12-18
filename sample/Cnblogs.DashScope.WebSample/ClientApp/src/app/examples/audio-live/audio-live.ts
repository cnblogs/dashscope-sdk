import {
  ChangeDetectionStrategy,
  Component,
  OnDestroy,
  computed,
  inject,
  signal,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DotnetService } from '../../core/dotnet/dotnet.service';
import { I18nService } from '../../core/i18n/i18n.service';
import { StreamEvent, newOperationId, parseStreamEvent } from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { MicCapture, PcmStreamPlayer, startMicCapture } from '../../shared/media/mic-capture';
import { strings } from './i18n';
import { csharpSnippet } from './code';

type ChatStatus = 'idle' | 'starting' | 'running' | 'stopped' | 'error';

interface TranscriptTurn {
  role: 'user' | 'assistant';
  text: string;
}

/** One transcript delta of the assistant and where it was spoken on the session timeline. */
interface TranscriptPart {
  readonly startMs: number | null;
  readonly text: string;
}

/** One line of the activity log: what the app did with a task or a call of the model. */
interface ActivityLine {
  kind: 'delegation' | 'feedback' | 'toolCall' | 'toolResult' | 'backend' | 'error';
  text: string;
}

interface FrontendModel {
  readonly id: string;
  /** Listens while it speaks, which needs the turn detection type duplex. */
  readonly duplex: boolean;
}

/** The data of an event envelope, by the keys the page reads. */
type EventData = Record<string, unknown>;

const MODELS: readonly FrontendModel[] = [
  { id: 'qwen-audio-4.0-realtime-preview', duplex: true },
  { id: 'qwen-audio-3.1-realtime-flash', duplex: false },
];
// The system voices of the frontend models, the first one is the recommended voice.
const VOICES = [
  'zhixia',
  'yunshu',
  'xiaoman',
  'wanfeng',
  'qingyou',
  'poxiao',
  'maiya',
  'wulong',
  'xuesong',
];
const DELEGATIONS = ['client', 'responses'] as const;
type Delegation = (typeof DELEGATIONS)[number];
// The reply arrives in audio chunks; the answering indicator outlives the last chunk carrying
// speech by this long.
const SPEAKING_HOLD_MS = 1500;
// User transcript deltas farther apart than this on the session timeline are separate turns.
const USER_TURN_GAP_MS = 1500;

function asText(value: unknown): string {
  return typeof value === 'string' ? value : '';
}

function asNumber(value: unknown): number | null {
  return typeof value === 'number' ? value : null;
}

/** Live voice agent: a duplex voice conversation over the Qwen-Audio-Live websocket. */
@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-audio-live',
  templateUrl: './audio-live.html',
  styleUrl: './audio-live.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AudioLive implements OnDestroy {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;
  protected readonly models = MODELS;
  protected readonly voices = VOICES;
  protected readonly delegations = DELEGATIONS;

  protected readonly model = signal(MODELS[0].id);
  protected readonly voice = signal(VOICES[0]);
  protected readonly delegation = signal<Delegation>('client');
  protected readonly instructions = signal('');

  protected readonly status = signal<ChatStatus>('idle');
  // the audio of the reply carries speech
  protected readonly answering = signal(false);
  // the server confirmed the microphone switch
  protected readonly muted = signal(false);
  protected readonly mutePending = signal(false);
  protected readonly turns = signal<TranscriptTurn[]>([]);
  protected readonly userDraft = signal('');
  protected readonly assistantDraft = signal('');
  protected readonly activity = signal<ActivityLine[]>([]);
  protected readonly backendReasoning = signal('');
  protected readonly backendOutput = signal('');
  protected readonly seconds = signal<number | null>(null);
  protected readonly closedReason = signal('');
  protected readonly errorMessage = signal('');

  protected readonly isRunning = computed(
    () => this.status() === 'running' || this.status() === 'starting',
  );
  protected readonly needsWorkspace = computed(
    () => this.apiKeyStore.workspaceId().trim().length === 0,
  );
  protected readonly hasTranscript = computed(
    () =>
      this.turns().length > 0 || this.userDraft().length > 0 || this.assistantDraft().length > 0,
  );
  protected readonly hasActivity = computed(
    () =>
      this.activity().length > 0 ||
      this.backendReasoning().length > 0 ||
      this.backendOutput().length > 0,
  );
  protected readonly callStateClass = computed(() => {
    if (this.answering()) {
      return 'animate-pulse bg-indigo-500';
    }
    return this.muted() ? 'bg-slate-400' : 'bg-emerald-500';
  });

  private operationId = '';
  private mic?: MicCapture;
  private readonly player = new PcmStreamPlayer(24000);
  private answeringTimer?: ReturnType<typeof setTimeout>;
  // where the draft of the user ends on the session timeline and whether the model answered in
  // between: they tell whether the next user delta continues the draft
  private modelAnswered = false;
  private userTimelineEnd: number | null = null;
  // the reply under way, its deltas with the points of the timeline they were spoken at
  private assistantParts: TranscriptPart[] = [];

  constructor() {
    this.i18n.registerExample(strings);
    this.instructions.set(this.i18n.t('audio-live.defaultInstructions.client'));
  }

  /** The two delegation modes demonstrate different tasks: the default prompt follows the mode. */
  protected selectDelegation(delegation: Delegation): void {
    const previous = this.delegation();
    if (this.instructions() === this.i18n.t(`audio-live.defaultInstructions.${previous}`)) {
      this.instructions.set(this.i18n.t(`audio-live.defaultInstructions.${delegation}`));
    }
    this.delegation.set(delegation);
  }

  protected modelLabel(option: FrontendModel): string {
    return (
      option.id +
      this.i18n.t(option.duplex ? 'audio-live.model.duplex' : 'audio-live.model.serverVad')
    );
  }

  /** The label of one line of the activity log, colored by who acted. */
  protected activityClass(kind: ActivityLine['kind']): string {
    const color =
      kind === 'error'
        ? 'bg-red-50 text-red-600 dark:bg-red-950/60 dark:text-red-300'
        : kind === 'delegation' || kind === 'backend'
          ? 'bg-emerald-50 text-emerald-700 dark:bg-emerald-950/60 dark:text-emerald-300'
          : 'bg-indigo-50 text-indigo-600 dark:bg-indigo-950/60 dark:text-indigo-300';
    return `mr-2 rounded px-1.5 py-0.5 text-xs font-medium ${color}`;
  }

  protected async start(): Promise<void> {
    if (this.apiKeyStore.hasKey() === false) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('apiKey.required'));
      return;
    }

    // the live api is only served on the workspace domain
    if (this.needsWorkspace()) {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('audio-live.workspaceRequired'));
      return;
    }

    this.status.set('starting');
    this.turns.set([]);
    this.userDraft.set('');
    this.assistantDraft.set('');
    this.activity.set([]);
    this.backendReasoning.set('');
    this.backendOutput.set('');
    this.seconds.set(null);
    this.closedReason.set('');
    this.errorMessage.set('');
    this.muted.set(false);
    this.modelAnswered = false;
    this.userTimelineEnd = null;
    this.assistantParts = [];

    let mic: MicCapture;
    try {
      mic = await startMicCapture((pcmBase64) => void this.sendAudio(pcmBase64));
    } catch {
      this.status.set('error');
      this.errorMessage.set(this.i18n.t('audio-live.micDenied'));
      return;
    }
    this.mic = mic;

    this.operationId = newOperationId();
    try {
      const bridge = await this.dotnet.load();
      await bridge.startAudioLiveAsync(
        JSON.stringify({
          model: this.model(),
          voice: this.voice(),
          delegation: this.delegation(),
          instructions: this.instructions().trim(),
        }),
        this.operationId,
        (chunk) => this.handleEvent(chunk),
      );
    } catch (e) {
      this.status.set('error');
      this.errorMessage.set(e instanceof Error ? e.message : String(e));
    }

    this.commitDrafts();
    this.cleanup();
    if (this.isRunning()) {
      this.status.set('stopped');
    }
  }

  /** Ends the session: the microphone stops first, the session.close follows. */
  protected stop(): void {
    this.mic?.stop();
    this.mic = undefined;
    this.dotnet
      .load()
      .then((bridge) => bridge.stopAudioLiveAsync(this.operationId))
      .catch(() => {
        /* the session is gone with the runtime */
      });
  }

  protected async toggleMute(): Promise<void> {
    // the switch of the page follows the muted / unmuted event of the server
    this.mutePending.set(true);
    try {
      const bridge = await this.dotnet.load();
      await bridge.setAudioLiveMutedAsync(this.operationId, this.muted() === false);
    } catch (e) {
      this.mutePending.set(false);
      this.addActivity('error', e instanceof Error ? e.message : String(e));
    }
  }

  private cancel(): void {
    this.dotnet
      .load()
      .then((bridge) => bridge.cancel(this.operationId))
      .catch(() => {
        /* the runtime failed to load, nothing to cancel */
      });
  }

  private async sendAudio(pcmBase64: string): Promise<void> {
    // the audio goes in once the configuration of the session was confirmed
    if (this.status() !== 'running') {
      return;
    }

    try {
      const bridge = await this.dotnet.load();
      await bridge.sendAudioLiveAudioAsync(this.operationId, pcmBase64);
    } catch {
      /* the session ended underneath the chunk */
    }
  }

  private handleEvent(chunk: string): void {
    const event = parseStreamEvent(chunk);
    switch (event.type) {
      case 'started':
        this.status.set('running');
        break;
      case 'audio':
        this.player.play(event.audioBase64);
        if (event.speaking === true) {
          this.markSpeaking();
        }
        break;
      case 'event':
        this.handleLiveEvent(event);
        break;
      case 'delta':
        // the text of the backend model (responses delegation)
        if (event.reasoning) {
          this.backendReasoning.update((current) => current + event.reasoning);
        }
        if (event.content) {
          this.backendOutput.update((current) => current + event.content);
        }
        break;
      case 'done':
      case 'cancelled':
        this.status.set('stopped');
        this.finish();
        break;
      case 'error':
        this.status.set('error');
        this.errorMessage.set(event.message);
        this.finish();
        break;
    }
  }

  private handleLiveEvent(event: Extract<StreamEvent, { type: 'event' }>): void {
    const data: EventData = event.data ?? {};
    switch (event.eventType) {
      case 'session.input_transcript.delta':
        this.handleUserTranscript(event);
        break;
      case 'session.output_transcript.delta':
        this.handleAssistantTranscript(event);
        break;
      case 'session.input_audio.muted':
        this.mutePending.set(false);
        this.muted.set(true);
        break;
      case 'session.input_audio.unmuted':
        this.mutePending.set(false);
        this.muted.set(false);
        break;
      case 'delegation':
        this.addActivity(
          'delegation',
          this.i18n.t('audio-live.delegated', { summary: asText(data['summary']) }),
        );
        break;
      case 'feedback':
        this.addActivity(
          'feedback',
          this.i18n.t(this.feedbackKey(asText(data['kind'])), { content: asText(data['content']) }),
        );
        break;
      case 'tool_call':
        this.addActivity(
          'toolCall',
          this.i18n.t('audio-live.toolCall', {
            name: asText(data['name']),
            arguments: asText(data['arguments']),
          }),
        );
        break;
      case 'tool_result':
        this.addActivity(
          'toolResult',
          this.i18n.t('audio-live.toolResult', { result: asText(data['result']) }),
        );
        break;
      case 'backend':
        this.activity.update((current) => [...current, this.describeBackend(data)]);
        break;
      case 'usage':
        this.seconds.set(asNumber(data['seconds']));
        break;
      case 'closed':
        this.closedReason.set(asText(data['reason']));
        this.seconds.set(asNumber(data['seconds']) ?? this.seconds());
        break;
      case 'error':
        this.addActivity('error', `${asText(data['code'])}: ${asText(data['message'])}`.trim());
        break;
    }
  }

  /** A progress (thinking), a result (commentary) or a question for the user (instruction). */
  private feedbackKey(kind: string): string {
    const keys: Record<string, string> = {
      thinking: 'audio-live.feedback.thinking',
      commentary: 'audio-live.feedback.commentary',
      instruction: 'audio-live.feedback.instruction',
    };
    return keys[kind] ?? keys['thinking'];
  }

  /** A task of the backend model: running, completed, or failed with the reason the server gave. */
  private describeBackend(data: EventData): ActivityLine {
    const status = asText(data['status']);
    const progress = asText(data['progress']);
    let kind: ActivityLine['kind'] = 'backend';
    let text: string;
    if (status === 'failed') {
      kind = 'error';
      const reason = [asText(data['code']), asText(data['message'])]
        .filter((part) => part.length > 0)
        .join(': ');
      text = this.i18n.t('audio-live.backendFailed') + (reason.length > 0 ? ` (${reason})` : '');
      // the backend task fails this way when the api key belongs to another workspace: a browser
      // sends no X-DashScope-WorkSpace header, which would name the workspace of the session
      if (asText(data['code']) === 'InternalError') {
        text += this.i18n.t('audio-live.backendFailedKeyHint');
      }
    } else {
      text = this.i18n.t(
        status === 'running' ? 'audio-live.backendRunning' : 'audio-live.backendDone',
      );
    }

    return { kind, text: progress.length > 0 ? `${text}: ${progress}` : text };
  }

  private addActivity(kind: ActivityLine['kind'], text: string): void {
    this.activity.update((current) => [...current, { kind, text }]);
  }

  private markSpeaking(): void {
    // the model answers the words of the user heard so far: they are a turn of their own now
    if (this.userDraft().length > 0) {
      this.commitTurn('user', this.userDraft());
    }
    this.modelAnswered = true;
    this.answering.set(true);
    clearTimeout(this.answeringTimer);
    this.answeringTimer = setTimeout(() => this.answering.set(false), SPEAKING_HOLD_MS);
  }

  private handleUserTranscript(event: Extract<StreamEvent, { type: 'event' }>): void {
    const startMs = event.startMs ?? null;
    const gap =
      startMs !== null && this.userTimelineEnd !== null ? startMs - this.userTimelineEnd : null;
    // the deltas of one utterance lie close to each other on the session timeline, the next
    // utterance lies further out or comes after a reply
    const continues =
      this.userDraft().length > 0 &&
      (gap !== null ? gap <= USER_TURN_GAP_MS : this.modelAnswered === false);
    if (continues === false) {
      // the duplex model acknowledges an utterance before its transcript arrives: what it said
      // since the user started is the reply to their words, what it said before is a turn of its own
      this.endReplyBefore(startMs);
      this.commitTurn('user', this.userDraft());
      this.modelAnswered = false;
    }

    this.userDraft.update((current) => current + (event.delta ?? ''));
    if (event.endMs != null) {
      this.userTimelineEnd = event.endMs;
    }
  }

  /** Ends the reply under way where the utterance that starts at startMs begins. */
  private endReplyBefore(startMs: number | null): void {
    const earlier = this.assistantParts.filter(
      (part) => startMs === null || part.startMs === null || part.startMs < startMs,
    );
    this.assistantParts = this.assistantParts.filter((part) => earlier.includes(part) === false);
    this.assistantDraft.set(this.assistantParts.map((part) => part.text).join(''));
    this.addTurn('assistant', earlier.map((part) => part.text).join(''));
  }

  private handleAssistantTranscript(event: Extract<StreamEvent, { type: 'event' }>): void {
    // the model answers the words of the user heard so far: they are a turn of their own now
    if (this.userDraft().length > 0) {
      this.commitTurn('user', this.userDraft());
    }
    this.modelAnswered = true;
    this.assistantParts.push({ startMs: event.startMs ?? null, text: event.delta ?? '' });
    this.assistantDraft.update((current) => current + (event.delta ?? ''));
  }

  private commitDrafts(): void {
    this.commitTurn('user', this.userDraft());
    this.commitTurn('assistant', this.assistantDraft());
  }

  private commitTurn(role: 'user' | 'assistant', text: string): void {
    if (role === 'user') {
      this.userDraft.set('');
    } else {
      this.assistantDraft.set('');
      this.assistantParts = [];
    }

    this.addTurn(role, text);
  }

  private addTurn(role: 'user' | 'assistant', text: string): void {
    const trimmed = text.trim();
    if (trimmed.length === 0) {
      return;
    }

    this.turns.update((current) => [...current, { role, text: trimmed }]);
  }

  private finish(): void {
    this.commitDrafts();
    this.cleanup();
  }

  private cleanup(): void {
    this.mic?.stop();
    this.mic = undefined;
    this.player.stop();
    this.mutePending.set(false);
    this.answering.set(false);
    clearTimeout(this.answeringTimer);
    this.answeringTimer = undefined;
  }

  ngOnDestroy(): void {
    // a session that is still connecting is dropped, a running one ends with session.close
    if (this.status() === 'starting') {
      this.cancel();
    } else {
      this.stop();
    }
    this.cleanup();
  }
}
