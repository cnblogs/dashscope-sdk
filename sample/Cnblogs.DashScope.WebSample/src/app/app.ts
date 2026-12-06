import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { I18nService } from './core/i18n/i18n.service';
import { ThemeService } from './core/theme/theme.service';
import { EXAMPLE_CATEGORIES } from './examples/registry';
import { ApiKeyDialog } from './shared/components/api-key-dialog/api-key-dialog';
import { ApiKeyStore } from './shared/services/api-key.store';

@Component({
  imports: [RouterLink, RouterLinkActive, RouterOutlet, ApiKeyDialog],
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrl: './app.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {
  protected readonly i18n = inject(I18nService);
  protected readonly theme = inject(ThemeService);
  protected readonly apiKeyStore = inject(ApiKeyStore);

  protected readonly categories = EXAMPLE_CATEGORIES;
  protected readonly menuOpen = signal(false);
  protected readonly apiKeyDialogOpen = signal(false);

  protected closeMenu(): void {
    this.menuOpen.set(false);
  }
}
