import { ChangeDetectionStrategy, Component, computed, inject, input, signal } from '@angular/core';
import * as Prism from 'prismjs';
import 'prismjs/components/prism-bash';
import 'prismjs/components/prism-csharp';
import 'prismjs/components/prism-json';
import { I18nService } from '../../../core/i18n/i18n.service';

export type CodeLanguage = 'csharp' | 'bash' | 'json';

/** Read-only highlighted code with a copy button. */
@Component({
  selector: 'app-code-block',
  templateUrl: './code-block.html',
  styleUrl: './code-block.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CodeBlock {
  readonly code = input.required<string>();
  readonly language = input<CodeLanguage>('csharp');

  protected readonly copied = signal(false);
  protected readonly highlighted = computed(() => {
    const language = this.language();
    const grammar = Prism.languages[language];
    return grammar === undefined
      ? Prism.util.encode(this.code())
      : Prism.highlight(this.code(), grammar, language);
  });

  protected readonly i18n = inject(I18nService);

  protected async copy(): Promise<void> {
    await navigator.clipboard.writeText(this.code());
    this.copied.set(true);
    setTimeout(() => this.copied.set(false), 1500);
  }
}
