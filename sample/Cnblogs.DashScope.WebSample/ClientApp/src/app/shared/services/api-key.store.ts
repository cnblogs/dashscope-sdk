import { Injectable, computed, inject, signal } from '@angular/core';
import { DotnetService } from '../../core/dotnet/dotnet.service';

const API_KEY_STORAGE_KEY = 'dashscope-web-sample.api-key';
const WORKSPACE_STORAGE_KEY = 'dashscope-web-sample.workspace-id';
const REMEMBER_STORAGE_KEY = 'dashscope-web-sample.remember';

/** Holds the user provided DashScope credentials and mirrors them into the .NET bridge. */
@Injectable({ providedIn: 'root' })
export class ApiKeyStore {
  private readonly dotnet = inject(DotnetService);

  readonly apiKey = signal('');
  readonly workspaceId = signal('');
  readonly remember = signal(true);
  readonly hasKey = computed(() => this.apiKey().length > 0);

  constructor() {
    const storedKey = localStorage.getItem(API_KEY_STORAGE_KEY) ?? '';
    const storedWorkspace = localStorage.getItem(WORKSPACE_STORAGE_KEY) ?? '';
    const storedRemember = localStorage.getItem(REMEMBER_STORAGE_KEY) !== 'false';
    this.apiKey.set(storedKey);
    this.workspaceId.set(storedWorkspace);
    this.remember.set(storedRemember);
    if (storedKey.length > 0) {
      this.applyToBridge(storedKey, storedWorkspace);
    }
  }

  save(): void {
    const apiKey = this.apiKey().trim();
    const workspaceId = this.workspaceId().trim();
    this.apiKey.set(apiKey);
    this.workspaceId.set(workspaceId);
    this.applyToBridge(apiKey, workspaceId);

    if (this.remember() && apiKey.length > 0) {
      localStorage.setItem(API_KEY_STORAGE_KEY, apiKey);
      localStorage.setItem(WORKSPACE_STORAGE_KEY, workspaceId);
      localStorage.setItem(REMEMBER_STORAGE_KEY, 'true');
    } else {
      localStorage.removeItem(API_KEY_STORAGE_KEY);
      localStorage.removeItem(WORKSPACE_STORAGE_KEY);
      localStorage.removeItem(REMEMBER_STORAGE_KEY);
    }
  }

  clear(): void {
    this.apiKey.set('');
    this.workspaceId.set('');
    this.save();
  }

  private applyToBridge(apiKey: string, workspaceId: string): void {
    this.dotnet
      .load()
      .then((bridge) => bridge.configure(apiKey, workspaceId.length > 0 ? workspaceId : null))
      .catch(() => {
        /* the runtime load error surfaces through DotnetService.status */
      });
  }
}
