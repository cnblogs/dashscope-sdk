import { Injectable, signal } from '@angular/core';
import { BridgeApi, NamespaceExports, bridgeOf } from './bridge-api';

interface DotnetRuntime {
  getConfig(): { mainAssemblyName: string };
  getAssemblyExports(assemblyName: string): Promise<NamespaceExports>;
}

/** The builder exported as `dotnet` by _framework/dotnet.js, see the wasmbrowser template. */
interface DotnetRuntimeBuilder {
  withDiagnosticTracing(enabled: boolean): DotnetRuntimeBuilder;
  create(): Promise<DotnetRuntime>;
}

/** Loads the .NET WebAssembly runtime and exposes the typed bridge. */
@Injectable({ providedIn: 'root' })
export class DotnetService {
  readonly status = signal<'idle' | 'loading' | 'ready' | 'failed'>('idle');
  readonly error = signal<string | null>(null);

  private bridge?: BridgeApi;

  /** Boots the runtime once, later calls reuse it. */
  async load(): Promise<BridgeApi> {
    const loaded = this.bridge;
    if (loaded) {
      return loaded;
    }

    if (this.status() === 'loading') {
      return this.waitForBridge();
    }

    this.status.set('loading');
    this.error.set(null);
    try {
      // Resolved at runtime, relative to the deploying base path — never touched by the bundler.
      // The './' prefix is required, bare specifiers fail the browser module resolution.
      const specifier = './_framework/dotnet.js';
      const runtimeModule = (await import(specifier)) as { dotnet: DotnetRuntimeBuilder };
      const runtime = await runtimeModule.dotnet.withDiagnosticTracing(false).create();
      const config = runtime.getConfig();
      const exports = await runtime.getAssemblyExports(`${config.mainAssemblyName}`);
      this.bridge = bridgeOf(exports);
      this.status.set('ready');
      return this.bridge;
    } catch (e) {
      this.status.set('failed');
      this.error.set(e instanceof Error ? e.message : String(e));
      throw e;
    }
  }

  private waitForBridge(): Promise<BridgeApi> {
    return new Promise((resolve, reject) => {
      const poll = () => {
        if (this.bridge) {
          resolve(this.bridge);
        } else if (this.status() === 'failed') {
          reject(this.error());
        } else {
          setTimeout(poll, 100);
        }
      };
      poll();
    });
  }
}
