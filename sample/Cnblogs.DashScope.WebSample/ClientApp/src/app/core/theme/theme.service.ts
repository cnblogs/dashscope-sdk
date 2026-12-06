import { Injectable, signal } from '@angular/core';

export type Theme = 'light' | 'dark' | 'system';

const THEME_STORAGE_KEY = 'dashscope-web-sample.theme';

/** Light/dark theme with a system option, persisted in localStorage. */
@Injectable({ providedIn: 'root' })
export class ThemeService {
  readonly theme = signal<Theme>(this.initialTheme());
  readonly isDark = signal(document.documentElement.classList.contains('dark'));

  private readonly media = matchMedia('(prefers-color-scheme: dark)');

  constructor() {
    this.media.addEventListener('change', () => {
      if (this.theme() === 'system') {
        this.apply('system');
      }
    });
    this.apply(this.theme());
  }

  setTheme(theme: Theme): void {
    this.theme.set(theme);
    localStorage.setItem(THEME_STORAGE_KEY, theme);
    this.apply(theme);
  }

  toggleTheme(): void {
    this.setTheme(this.isDark() ? 'light' : 'dark');
  }

  private apply(theme: Theme): void {
    const dark = theme === 'dark' || (theme === 'system' && this.media.matches);
    document.documentElement.classList.toggle('dark', dark);
    this.isDark.set(dark);
  }

  private initialTheme(): Theme {
    const stored = localStorage.getItem(THEME_STORAGE_KEY);
    return stored === 'light' || stored === 'dark' || stored === 'system' ? stored : 'system';
  }
}
