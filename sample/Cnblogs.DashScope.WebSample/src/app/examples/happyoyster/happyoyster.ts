import { ChangeDetectionStrategy, Component, OnDestroy, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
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

// The request example of the Bailian docs. The first frame is required and must be a
// landscape image, a world without one is rejected.
const DEFAULT_PROMPT =
  '第三人称跟拍：一名身穿黑色防寒服、头戴黑色头盔的骑手骑着黑色雪地摩托驶向远方，履带扬起细雪。前方是积雪覆盖的针叶林，更远处是日照岩壁的陡峭雪山与蓝天白云。冬日晴空，雪地高光强烈，开阔冷冽。';
const DEFAULT_FIRST_FRAME_URL =
  'https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/images/6a4b3c2d1e0f9fc6.png';
// The docs recommend polling the build status every 3 to 5 seconds.
const BUILD_POLL_MS = 5000;

/** HappyOyster world model: world build polling, travel tickets and journey videos. */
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

  private buildTimer?: ReturnType<typeof setTimeout>;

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
  }
}
