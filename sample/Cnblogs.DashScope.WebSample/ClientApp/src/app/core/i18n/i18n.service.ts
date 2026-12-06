import { Injectable, signal } from '@angular/core';
import { en } from './translations/en';
import { TranslationKey, zh } from './translations/zh';

export type Locale = 'zh' | 'en';

const LOCALE_STORAGE_KEY = 'dashscope-web-sample.locale';

type Dictionary = Partial<Record<TranslationKey, string>> & Record<string, string>;

const DICTIONARIES: Record<Locale, Dictionary> = { zh, en };

/** Signal based i18n, templates stay reactive through the locale signal. */
@Injectable({ providedIn: 'root' })
export class I18nService {
  readonly locale = signal<Locale>(this.initialLocale());

  /** Translate a key with the current locale, accepts `{name}` placeholders. */
  t(key: string, params?: Record<string, string | number>): string {
    const translated = DICTIONARIES[this.locale()][key] ?? key;
    if (params === undefined) {
      return translated;
    }

    return translated.replace(/\{(\w+)\}/g, (match, name) =>
      Object.hasOwn(params, name) ? String(params[name]) : match,
    );
  }

  /**
   * Merge the example-local strings of one example into the dictionaries, keys are used as
   * given (conventionally prefixed with the example id). Called from the example component,
   * keeps shared translation files free of example churn.
   */
  registerExample(strings: Record<Locale, Record<string, string>>): void {
    for (const locale of ['zh', 'en'] as const) {
      Object.assign(DICTIONARIES[locale], strings[locale]);
    }
  }

  setLocale(locale: Locale): void {
    this.locale.set(locale);
    document.documentElement.lang = locale;
    localStorage.setItem(LOCALE_STORAGE_KEY, locale);
  }

  toggleLocale(): void {
    this.setLocale(this.locale() === 'zh' ? 'en' : 'zh');
  }

  private initialLocale(): Locale {
    const stored = localStorage.getItem(LOCALE_STORAGE_KEY);
    if (stored === 'zh' || stored === 'en') {
      return stored;
    }

    return (navigator.language || '').toLowerCase().startsWith('zh') ? 'zh' : 'en';
  }
}
