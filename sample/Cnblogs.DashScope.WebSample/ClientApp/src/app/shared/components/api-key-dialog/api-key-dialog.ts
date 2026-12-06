import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  inject,
  output,
  signal,
  viewChild,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { DotnetService } from '../../../core/dotnet/dotnet.service';
import { I18nService } from '../../../core/i18n/i18n.service';
import { ApiKeyStore } from '../../services/api-key.store';

/** Modal dialog for entering the DashScope credentials. */
@Component({
  selector: 'app-api-key-dialog',
  imports: [ReactiveFormsModule],
  templateUrl: './api-key-dialog.html',
  styleUrl: './api-key-dialog.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ApiKeyDialog {
  protected readonly i18n = inject(I18nService);
  protected readonly store = inject(ApiKeyStore);
  private readonly dotnet = inject(DotnetService);

  protected readonly closed = output<void>();

  protected readonly exchanging = signal(false);
  protected readonly exchangeError = signal<string | null>(null);

  private readonly formBuilder = new FormBuilder();
  protected readonly form = this.formBuilder.nonNullable.group({
    apiKey: this.store.apiKey(),
    workspaceId: this.store.workspaceId(),
    remember: this.store.remember(),
  });
  private readonly apiKeyInput = viewChild<ElementRef<HTMLInputElement>>('apiKeyInput');

  protected ngAfterViewInit(): void {
    this.apiKeyInput()?.nativeElement.focus();
  }

  protected save(): void {
    const { apiKey, workspaceId, remember } = this.form.getRawValue();
    this.store.apiKey.set(apiKey);
    this.store.workspaceId.set(workspaceId);
    this.store.remember.set(remember);
    this.store.save();
    this.closed.emit();
  }

  protected async exchangeTemporaryKey(): Promise<void> {
    const apiKey = this.form.getRawValue().apiKey.trim();
    if (apiKey.length === 0) {
      return;
    }

    this.store.apiKey.set(apiKey);
    this.store.workspaceId.set(this.form.getRawValue().workspaceId.trim());
    this.store.save();
    this.exchanging.set(true);
    this.exchangeError.set(null);
    try {
      const bridge = await this.dotnet.load();
      const temporary = JSON.parse(
        await bridge.issueTemporaryApiKeyAsync(crypto.randomUUID(), 3600),
      ) as { token: string };
      this.store.apiKey.set(temporary.token);
      this.store.remember.set(false);
      this.form.controls.apiKey.setValue(temporary.token);
      this.form.controls.remember.setValue(false);
      this.store.save();
    } catch (e) {
      this.exchangeError.set(e instanceof Error ? e.message : String(e));
    } finally {
      this.exchanging.set(false);
    }
  }
}
