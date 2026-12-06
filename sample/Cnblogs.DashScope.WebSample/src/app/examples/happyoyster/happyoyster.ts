import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  OnDestroy,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HappyOysterEngine, isSdkError } from '@happy-oyster/js-sdk';
import type { AdventureCommand, Travel, TravelInfo, TravelStatus } from '@happy-oyster/js-sdk';
import { DotnetService } from '../../core/dotnet/dotnet.service';
import { I18nService } from '../../core/i18n/i18n.service';
import { BridgeApi, newOperationId } from '../../core/dotnet/bridge-api';
import { CodeBlock } from '../../shared/components/code-block/code-block';
import { ApiKeyStore } from '../../shared/services/api-key.store';
import { strings } from './i18n';
import { csharpSnippet } from './code';

interface WorldListItem {
  encryptedWorldId: string;
  status: string;
  name?: string;
}

interface WorldBuildStatus {
  status: string;
  name?: string;
  firstFrame?: string;
}

interface TravelListItem {
  encryptedTravelId: string;
  status: string;
  durationSec?: number;
}

interface ArtifactVideo {
  url?: string;
  status: string;
  durationSec?: number;
}

/** One sendCommand dimension and the value sent while its key or button is held. */
interface CommandSpec {
  dimension: 'translation' | 'rotation' | 'interaction';
  value: string;
}

// The request example of the Bailian docs. The first frame is required and must be a
// landscape image, a world without one is rejected.
const DEFAULT_PROMPT =
  '第三人称跟拍：一名身穿黑色防寒服、头戴黑色头盔的骑手骑着黑色雪地摩托驶向远方，履带扬起细雪。前方是积雪覆盖的针叶林，更远处是日照岩壁的陡峭雪山与蓝天白云。冬日晴空，雪地高光强烈，开阔冷冽。';
const DEFAULT_FIRST_FRAME_URL =
  'https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/images/6a4b3c2d1e0f9fc6.png';
// The docs recommend polling the build status every 3 to 5 seconds.
const BUILD_POLL_MS = 5000;
// The sample only drives the adventure mode; the bridge and the web sdk must point at the
// same region (the bridge is pinned to the default region) and workspace.
const SDK_REGION = 'cn-beijing';
const SDK_MODEL = 'happyoyster-1.0-adventure';
// The command vocabulary of the @happy-oyster/js-sdk readme, keyboard to sendCommand mapping.
const KEY_COMMANDS: Record<string, CommandSpec> = {
  KeyW: { dimension: 'translation', value: 'Front' },
  ArrowUp: { dimension: 'translation', value: 'Front' },
  KeyS: { dimension: 'translation', value: 'Back' },
  ArrowDown: { dimension: 'translation', value: 'Back' },
  KeyA: { dimension: 'translation', value: 'Left' },
  ArrowLeft: { dimension: 'translation', value: 'Left' },
  KeyD: { dimension: 'translation', value: 'Right' },
  ArrowRight: { dimension: 'translation', value: 'Right' },
  KeyQ: { dimension: 'rotation', value: 'Mouse_Left' },
  KeyE: { dimension: 'rotation', value: 'Mouse_Right' },
  Space: { dimension: 'interaction', value: 'Jump' },
};
// Hold to move means sending continuously; the sdk throttles to ~24 fps itself.
const COMMAND_INTERVAL_MS = 50;

/** HappyOyster world model: world build polling, live travel playback and journey videos. */
@Component({
  imports: [FormsModule, CodeBlock],
  selector: 'app-happyoyster',
  templateUrl: './happyoyster.html',
  styleUrl: './happyoyster.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HappyOyster implements OnDestroy {
  protected readonly i18n = inject(I18nService);
  protected readonly apiKeyStore = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly snippet = csharpSnippet;

  protected readonly prompt = signal(DEFAULT_PROMPT);
  protected readonly firstFrameUrl = signal(DEFAULT_FIRST_FRAME_URL);

  protected readonly worlds = signal<WorldListItem[]>([]);
  protected readonly selectedWorldId = signal('');
  protected readonly worldStatus = signal('');
  protected readonly worldName = signal('');
  protected readonly worldFirstFrame = signal('');

  protected readonly credential = signal('');
  protected readonly credentialExpiresIn = signal(0);

  protected readonly travels = signal<TravelListItem[]>([]);
  protected readonly selectedTravelId = signal('');
  protected readonly videos = signal<ArtifactVideo[]>([]);

  protected readonly creating = signal(false);
  protected readonly buildSeconds = signal(0);
  protected readonly errorMessage = signal('');

  // live playback state, driven by the travel statusChanged event
  protected readonly travelPhase = signal<TravelStatus>('idle');
  protected readonly travelInfo = signal<TravelInfo | null>(null);
  protected readonly travelFirstFrame = signal('');

  private readonly travelVideo = viewChild<ElementRef<HTMLVideoElement>>('travelVideo');

  private buildTimer?: ReturnType<typeof setTimeout>;
  private commandTimer?: ReturnType<typeof setInterval>;
  private engine?: HappyOysterEngine;
  private engineHost = '';
  private travel?: Travel;
  private readonly travelOffs: Array<() => void> = [];
  // dimension -> input id (key code or control button id) -> held value, last entry wins
  private readonly heldMoves = new Map<string, string>();
  private readonly heldTurns = new Map<string, string>();

  constructor() {
    this.i18n.registerExample(strings);
  }

  protected async createWorld(): Promise<void> {
    const prompt = this.prompt().trim();
    const firstFrameUrl = this.firstFrameUrl().trim();
    if (prompt.length === 0 || firstFrameUrl.length === 0) {
      this.errorMessage.set(this.i18n.t('happyoyster.inputRequired'));
      return;
    }

    this.creating.set(true);
    await this.run(async (bridge) => {
      const created = JSON.parse(
        await bridge.happyOysterCreateWorldAsync(
          JSON.stringify({ prompt, firstFrameUrl }),
          newOperationId(),
        ),
      ) as WorldBuildStatus & { encryptedWorldId: string };
      this.selectedWorldId.set(created.encryptedWorldId);
      this.worldStatus.set(created.status);
      this.worldName.set(created.name ?? '');
      this.worldFirstFrame.set(firstFrameUrl);

      // the new world shows up in the list right away, its status follows the polling
      await this.loadWorlds(bridge);
      this.buildSeconds.set(0);
      this.scheduleBuildPoll(created.encryptedWorldId, BUILD_POLL_MS);
    });
    this.creating.set(false);
  }

  protected async refreshWorlds(): Promise<void> {
    await this.run((bridge) => this.loadWorlds(bridge));
  }

  protected async selectWorld(encryptedWorldId: string): Promise<void> {
    this.stopBuildPolling();
    this.selectedWorldId.set(encryptedWorldId);
    this.worldFirstFrame.set('');
    await this.run(async (bridge) => {
      const detail = JSON.parse(
        await bridge.happyOysterGetWorldDetailAsync(encryptedWorldId, newOperationId()),
      ) as { world: { status: string; name?: string; firstFrameImage?: { url?: string } } };
      this.worldStatus.set(detail.world.status);
      this.worldName.set(detail.world.name ?? '');
      this.worldFirstFrame.set(detail.world.firstFrameImage?.url ?? '');
    });
  }

  protected async deleteWorld(encryptedWorldId: string): Promise<void> {
    if (confirm(this.i18n.t('happyoyster.deleteConfirm')) === false) {
      return;
    }

    await this.run(async (bridge) => {
      await bridge.happyOysterDeleteWorldAsync(encryptedWorldId, newOperationId());
      if (this.selectedWorldId() === encryptedWorldId) {
        this.stopBuildPolling();
        this.selectedWorldId.set('');
      }
      await this.loadWorlds(bridge);
    });
  }

  protected async getTravelCredential(): Promise<void> {
    await this.run(async (bridge) => {
      const ticket = JSON.parse(
        await bridge.happyOysterGetTravelCredentialAsync(this.selectedWorldId(), newOperationId()),
      ) as { ticket: string; expiresIn: number };
      this.credential.set(ticket.ticket);
      this.credentialExpiresIn.set(ticket.expiresIn);
    });
  }

  /** Enters the selected world with the issued ticket through @happy-oyster/js-sdk. */
  protected async startTravel(): Promise<void> {
    const ticket = this.credential().trim();
    const workspaceId = this.apiKeyStore.workspaceId().trim();
    if (this.travelPhase() !== 'idle') {
      return;
    }
    if (ticket.length === 0) {
      this.errorMessage.set(this.i18n.t('happyoyster.credentialRequired'));
      return;
    }
    if (workspaceId.length === 0) {
      this.errorMessage.set(this.i18n.t('happyoyster.workspaceRequired'));
      return;
    }

    this.travelPhase.set('prepare');
    this.travelFirstFrame.set('');
    await this.run(async (bridge) => {
      const videoElement = await this.waitForVideoElement();
      // the sdk authenticates with a short lived bailian api key, not the ticket
      const temporary = JSON.parse(
        await bridge.issueTemporaryApiKeyAsync(newOperationId(), 3600),
      ) as { token: string };
      const apiHost = `${workspaceId}.${SDK_REGION}.maas.aliyuncs.com`;
      const engine = this.ensureEngine(temporary.token, apiHost);
      const travel = engine.createTravel({ ticket, videoElement });
      this.attachTravel(travel);
      await travel.start();
      // the statusChanged handler has already moved the phase to running
    });
  }

  /** Ends the session, releases resources and drops the consumed single use ticket. */
  protected async endTravel(): Promise<void> {
    const travel = this.travel;
    this.travel = undefined;
    this.detachTravel();
    this.releaseControls();
    if (travel !== undefined) {
      try {
        await travel.end();
      } catch {
        // the session is gone either way, the ticket stays consumed
      }
    }
    this.travelPhase.set('idle');
    this.travelInfo.set(null);
    this.travelFirstFrame.set('');
    this.credential.set('');
    this.credentialExpiresIn.set(0);
    // the finished journey shows up in the travel list with its videos
    await this.refreshTravels();
  }

  protected holdDown(
    event: Event,
    dimension: 'translation' | 'rotation',
    id: string,
    value: string,
  ): void {
    event.preventDefault();
    this.commandDown(dimension, id, value);
  }

  protected holdUp(event: Event, dimension: 'translation' | 'rotation', id: string): void {
    event.preventDefault();
    this.commandUp(dimension, id);
  }

  protected jump(event: Event): void {
    event.preventDefault();
    this.jumpOnce();
  }

  protected phaseText(): string {
    return this.i18n.t(`happyoyster.phase.${this.travelPhase()}`);
  }

  private jumpOnce(): void {
    const travel = this.travel;
    if (travel === undefined || travel.can('sendCommand') === false) {
      return;
    }
    void travel.sendCommand({ interaction: 'Jump' });
  }

  protected async refreshTravels(): Promise<void> {
    await this.run(async (bridge) => {
      const list = JSON.parse(await bridge.happyOysterListTravelsAsync(newOperationId())) as {
        items: TravelListItem[];
      };
      this.travels.set(list.items);
    });
  }

  protected async selectTravel(encryptedTravelId: string): Promise<void> {
    this.selectedTravelId.set(encryptedTravelId);
    await this.run(async (bridge) => {
      const artifacts = JSON.parse(
        await bridge.happyOysterGetTravelArtifactsAsync(encryptedTravelId, newOperationId()),
      ) as { videos: ArtifactVideo[] };
      this.videos.set(artifacts.videos.filter((video) => video.url !== undefined));
    });
  }

  private async loadWorlds(bridge: BridgeApi): Promise<void> {
    const list = JSON.parse(await bridge.happyOysterListWorldsAsync(newOperationId())) as {
      items: WorldListItem[];
    };
    this.worlds.set(list.items);
  }

  // The next poll is scheduled once the previous one returned, slow requests do not pile up.
  private scheduleBuildPoll(encryptedWorldId: string, delayMs: number): void {
    this.buildTimer = setTimeout(() => void this.pollBuild(encryptedWorldId), delayMs);
  }

  private async pollBuild(encryptedWorldId: string): Promise<void> {
    try {
      const bridge = await this.dotnet.load();
      const status = JSON.parse(
        await bridge.happyOysterGetWorldBuildStatusAsync(encryptedWorldId, newOperationId()),
      ) as WorldBuildStatus;
      this.worldStatus.set(status.status);
      this.worldName.set(status.name ?? '');
      if (status.firstFrame !== undefined && status.firstFrame.length > 0) {
        this.worldFirstFrame.set(status.firstFrame);
      }
      this.worlds.update((items) =>
        items.map((item) =>
          item.encryptedWorldId === encryptedWorldId
            ? { ...item, status: status.status, name: status.name ?? item.name }
            : item,
        ),
      );

      if (status.status === 'generating' || status.status === 'pending') {
        this.buildSeconds.update((seconds) => seconds + BUILD_POLL_MS / 1000);
        this.scheduleBuildPoll(encryptedWorldId, BUILD_POLL_MS);
      } else {
        this.buildTimer = undefined;
      }
    } catch (e) {
      // every poll would fail the same way, the world stays in the list for a later refresh
      this.buildTimer = undefined;
      this.errorMessage.set(e instanceof Error ? e.message : String(e));
    }
  }

  private stopBuildPolling(): void {
    clearTimeout(this.buildTimer);
    this.buildTimer = undefined;
  }

  /** The phase signal above renders the player section, wait for Angular to commit it. */
  private waitForVideoElement(): Promise<HTMLVideoElement> {
    return new Promise((resolve, reject) => {
      const poll = (attempt: number): void => {
        const video = this.travelVideo()?.nativeElement;
        if (video !== undefined) {
          resolve(video);
        } else if (attempt >= 50) {
          reject(new Error(this.i18n.t('happyoyster.videoMissing')));
        } else {
          setTimeout(() => poll(attempt + 1), 50);
        }
      };
      poll(0);
    });
  }

  // One engine serves one APIHost + model; only the short lived token is refreshed per travel.
  private ensureEngine(token: string, apiHost: string): HappyOysterEngine {
    if (this.engine === undefined || this.engineHost !== apiHost) {
      this.engine = new HappyOysterEngine({ APIHost: apiHost, model: SDK_MODEL, logLevel: 'warn' });
      this.engineHost = apiHost;
    }
    this.engine.updateToken(token);
    return this.engine;
  }

  private attachTravel(travel: Travel): void {
    this.travel = travel;
    this.travelOffs.push(
      travel.on('statusChanged', (status) => {
        this.travelPhase.set(status);
        if (status !== 'running') {
          this.releaseControls();
        }
      }),
      travel.on('travelInfoReady', (info) => this.travelInfo.set(info)),
      travel.on('firstFrameGenerated', (firstFrame) => this.travelFirstFrame.set(firstFrame)),
      travel.onError((error) => {
        this.errorMessage.set(
          isSdkError(error) ? `${error.code}: ${error.message}` : String(error),
        );
      }),
    );
    window.addEventListener('keydown', this.onKeydown);
    window.addEventListener('keyup', this.onKeyup);
    // a blurred window never sees the keyup, drop every held command to avoid walking on
    window.addEventListener('blur', this.releaseControls);
  }

  private detachTravel(): void {
    for (const off of this.travelOffs) {
      off();
    }
    this.travelOffs.length = 0;
    window.removeEventListener('keydown', this.onKeydown);
    window.removeEventListener('keyup', this.onKeyup);
    window.removeEventListener('blur', this.releaseControls);
  }

  private readonly onKeydown = (event: KeyboardEvent): void => {
    if (this.travelPhase() !== 'running') {
      return;
    }
    const command = KEY_COMMANDS[event.code];
    if (command === undefined) {
      return;
    }
    event.preventDefault();
    if (event.repeat) {
      return;
    }
    if (command.dimension === 'interaction') {
      this.jumpOnce();
      return;
    }
    this.commandDown(command.dimension, event.code, command.value);
  };

  private readonly onKeyup = (event: KeyboardEvent): void => {
    const command = KEY_COMMANDS[event.code];
    if (command !== undefined && command.dimension !== 'interaction') {
      this.commandUp(command.dimension, event.code);
    }
  };

  private commandDown(dimension: 'translation' | 'rotation', id: string, value: string): void {
    const travel = this.travel;
    if (travel?.can('sendCommand') === false) {
      return;
    }
    (dimension === 'translation' ? this.heldMoves : this.heldTurns).set(id, value);
    if (this.commandTimer === undefined) {
      this.commandTimer = setInterval(() => this.dispatchHeldCommands(), COMMAND_INTERVAL_MS);
    }
    this.dispatchHeldCommands();
  }

  private commandUp(dimension: 'translation' | 'rotation', id: string): void {
    const held = dimension === 'translation' ? this.heldMoves : this.heldTurns;
    if (held.delete(id) === false) {
      return;
    }
    if (this.heldMoves.size === 0 && this.heldTurns.size === 0) {
      this.stopCommandLoop();
    }
    // releasing the last key sends one explicit None per dimension as the docs require
    this.dispatchHeldCommands();
  }

  private dispatchHeldCommands(): void {
    const travel = this.travel;
    if (travel === undefined) {
      return;
    }
    const moves = [...this.heldMoves.values()];
    const turns = [...this.heldTurns.values()];
    const command: AdventureCommand = {
      translation: moves.at(-1) ?? 'None',
      rotation: turns.at(-1) ?? 'None',
    };
    travel.sendCommand(command).catch((error) => {
      this.errorMessage.set(isSdkError(error) ? `${error.code}: ${error.message}` : String(error));
    });
  }

  private stopCommandLoop(): void {
    clearInterval(this.commandTimer);
    this.commandTimer = undefined;
  }

  /** Drops every held command and stops the send loop. */
  private readonly releaseControls = (): void => {
    this.heldMoves.clear();
    this.heldTurns.clear();
    this.stopCommandLoop();
  };

  /** Runs a bridge call, routing thrown errors into the error banner. */
  private async run(
    action: (bridge: Awaited<ReturnType<DotnetService['load']>>) => Promise<void>,
  ): Promise<void> {
    this.errorMessage.set('');
    try {
      const bridge = await this.dotnet.load();
      if (this.apiKeyStore.hasKey() === false) {
        this.errorMessage.set(this.i18n.t('apiKey.required'));
        return;
      }

      await action(bridge);
    } catch (e) {
      this.errorMessage.set(e instanceof Error ? e.message : String(e));
    }
  }

  ngOnDestroy(): void {
    this.stopBuildPolling();
    this.releaseControls();
    this.detachTravel();
    void this.travel?.end().catch(() => {
      /* the page is going away */
    });
  }
}
