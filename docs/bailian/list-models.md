> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询模型列表

> 查询百炼平台上可用的模型列表，支持按模型作者、模态类型、模型能力、部署模式等条件筛选，并获取模型的定价和上下文长度等信息。

<meta property="og:title" content="查询模型列表" />

<style>/\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   font-size: 14px;   line-height: 1.75;   color: inherit; } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start;   scrollbar-gutter: stable;   overscroll-behavior: contain; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } .rkb-api .rkb-api-examples pre \{ max-height: none; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } .rkb-api .rkb-api-examples \[data-component-part="code-block-root"] \{   height: auto !important;   max-height: none !important; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);     max-height: calc(100vh - var(--rkb-api-top) - 24px);     max-height: calc(100dvh - var(--rkb-api-top) - 24px);     overflow: auto;   } } @media (max-height: 500px) \{   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } } @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } }</style>

<style>/\* API Host: shared base styles, synchronized into pilot MDX pages. \*/ .api-host-bootstrap \{   display: none !important; }  .workspace-id-token \{   --workspace-id-color: #5d32bd;   display: inline-flex;   gap: 2px;   vertical-align: baseline; }  .dark .workspace-id-token, \[data-theme="dark"] .workspace-id-token \{   --workspace-id-color: #c3a7ff; }  .workspace-id-pencil \{   display: inline-grid;   place-items: center;   align-self: start;   flex: none;   width: 17px;   height: 20px;   padding: 0;   border: 0;   border-radius: 3px;   background: transparent;   color: var(--workspace-id-color);   cursor: pointer; }  .workspace-id-pencil:hover \{   background: color-mix(in srgb, var(--workspace-id-color) 10%, transparent); }  .workspace-id-pencil svg \{   width: 12px;   height: 12px;   fill: none;   stroke: currentColor;   stroke-width: 1.8;   stroke-linecap: round;   stroke-linejoin: round; }  .workspace-id-editor \{   min-width: 1ch;   display: block;   max-width: 100%;   color: var(--workspace-id-color);   font-style: italic;   font-weight: 650;   cursor: text;   text-decoration: underline dotted;   text-underline-offset: .2em;   overflow-wrap: anywhere; }  .workspace-id-editor:is(:empty, :has(> br:only-child)) \{   min-width: 8ch;   min-height: 1em;   border-bottom: 1px dotted currentColor; }  .workspace-id-token\[data-save-error] .workspace-id-editor \{   text-decoration-color: #b56a00; }  .workspace-id-editor:focus \{   font-style: normal;   outline: none;   background: color-mix(in srgb, var(--workspace-id-color) 10%, transparent);   border-radius: 3px;   text-decoration-style: solid; }  .api-host-help-popover \{   position: fixed;   inset: auto;   width: max-content;   max-width: calc(100vw - 24px);   margin: 0;   padding: 8px 12px;   border: 1px solid #dfe3eb;   border-radius: 8px;   background: #fff;   color: #242933;   box-shadow: 0 6px 24px rgb(0 0 0 / .12);   font-family: inherit;   font-size: 13px;   line-height: 1.6;   white-space: normal; }  .api-host-help-popover a \{   color: inherit;   text-decoration: underline;   text-underline-offset: 3px; }  html.dark .api-host-help-popover \{   border-color: #343840;   background: #16181d;   color: #e5e7eb; }  /\* Workspace ID reference endpoints. \*/ .api-host-region-fallback\[hidden] \{   display: none !important; }  .api-host-copy-control \{   align-items: center;   justify-content: center;   flex: none;   padding: 4px;   border: 0;   background: transparent;   color: var(--rkb-api-muted);   cursor: pointer; }  .api-host-copy-control:hover \{   background: var(--api-host-canvas);   color: var(--rkb-api-accent); }  .api-host-copy-control:focus-visible \{   outline: 1px solid var(--api-host-accent);   outline-offset: 1px; }  .workspace-id-copy-glyph \{   width: 16px;   height: 16px;   fill: none;   stroke: currentColor;   stroke-width: 1.5;   stroke-linecap: round;   stroke-linejoin: round;   pointer-events: none; }  .workspace-id-copy-feedback \{   position: relative; }  .workspace-id-copy-feedback:has(> \[data-copy-state]) \{   z-index: 11; }  .workspace-id-copy-feedback:has(> \[data-copy-state]) > \[aria-hidden="true"] \{   visibility: hidden; }  .workspace-id-copy-button > .workspace-id-copy-check, .workspace-id-copy-button\[data-copy-state="copied"] > :not(.workspace-id-copy-check) \{   display: none; }  .workspace-id-copy-button\[data-copy-state="copied"] > .workspace-id-copy-check \{   display: block;   width: 16px;   height: 16px;   fill: none;   stroke: currentColor;   stroke-width: 2;   stroke-linecap: round;   stroke-linejoin: round; }  .workspace-id-copy-status \{   position: absolute;   inset-block-start: 100%;   inset-inline-end: 0;   pointer-events: none; }  .workspace-id-copy-status:empty \{   width: 1px;   height: 1px;   overflow: hidden;   clip-path: inset(50%); }  .workspace-id-copy-status:not(:empty) \{   width: max-content;   max-width: min(210px, 65vw);   padding: 3px 7px;   border: 1px solid var(--rkb-api-border);   border-radius: 5px;   background: var(--adoc-color-bg, Canvas);   color: var(--adoc-color-text-primary, CanvasText);   font-size: 12px;   font-weight: 500;   line-height: 1.5; }  .workspace-id-pilot, .workspace-id-reference \{   --api-host-accent: var(--rkb-api-accent);   --api-host-canvas: color-mix(in srgb, currentColor 8%, transparent); }  .workspace-id-reference \{   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   container: rkb-api / inline-size;   margin-block: 16px; }  .workspace-id-reference .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650; }  .dark .workspace-id-pilot, \[data-theme="dark"] .workspace-id-pilot, .dark .workspace-id-reference, \[data-theme="dark"] .workspace-id-reference \{   color-scheme: dark; }  .workspace-id-pilot .rkb-api-fields > h2:not(:first-child) \{   margin-top: 32px; }  .workspace-id-endpoint \{   margin-block-end: 20px;   border: 1px solid var(--pt-color-line-200, var(--rkb-api-border));   border-radius: var(--pt-radius-lg, 12px);   background: var(--pt-color-neutral-50, var(--adoc-color-bg, Canvas)); }  .workspace-id-endpoint-toolbar \{   display: flex;   align-items: center;   gap: 6px;   min-width: 0;   padding: 5px 10px 5px 12px; }  .workspace-id-select-control \{   display: inline-grid;   align-items: center;   min-width: 0;   color: var(--rkb-api-muted); }  .workspace-id-region-control \{   margin-inline-start: auto; }  .workspace-id-select-control > \* \{   grid-area: 1 / 1; }  .workspace-id-select-control > select \{   appearance: none;   field-sizing: content;   min-width: 0;   min-height: 30px;   padding: 0 26px 0 10px;   border: 0;   border-radius: 6px;   background: transparent;   color: inherit;   font: inherit;   font-size: 12px;   font-weight: 500;   cursor: pointer; }  .workspace-id-select-control > svg \{   width: 14px;   height: 14px;   margin-inline-end: 7px;   justify-self: end;   fill: none;   stroke: currentColor;   stroke-width: 2;   stroke-linecap: round;   stroke-linejoin: round;   pointer-events: none; }  .workspace-id-select-control:hover \{   color: var(--rkb-api-accent); }  .workspace-id-select-control > select:hover \{   background: var(--api-host-canvas); }  .workspace-id-select-control > select:focus-visible \{   outline: 1px solid var(--rkb-api-accent);   outline-offset: 1px; }  .workspace-id-select-control > select\[data-pointer-focus]:focus \{   outline: none;   box-shadow: none; }  .workspace-id-endpoint .api-host-copy-control \{   display: inline-grid;   place-items: center;   width: 30px;   height: 30px;   margin: 0;   border-radius: 6px; }  @container rkb-api (max-width: 360px) \{   .workspace-id-endpoint-toolbar \{     gap: 4px;     padding-inline: 8px;   }    .workspace-id-region-control select \{     padding-inline: 4px 22px;   }    .workspace-id-region-control > svg \{     margin-inline-end: 4px;   }    .workspace-id-endpoint .api-host-copy-control \{     width: 28px;   } }  @container rkb-api (max-width: 335px) \{   .workspace-id-endpoint-toolbar \{     display: grid;     grid-template-columns: minmax(0, 1fr) auto;   }    .workspace-id-endpoint-title \{     grid-column: 1 / -1;   }    .workspace-id-region-control \{     margin-inline-start: 0;   } }  .workspace-id-endpoint-address \{   display: flex;   align-items: baseline;   gap: 6px;   margin: 0 8px 8px;   padding: 8px;   border-radius: 8px;   background: var(--rkb-api-surface); }  .rkb-api .workspace-id-endpoint .workspace-id-endpoint-address > code \{   display: block;   min-width: 0;   flex: 1;   padding: 0;   background-color: transparent;   font-family: ui-monospace, SFMono-Regular, Consolas, monospace;   font-size: 12px;   line-height: 1.7;   white-space: normal;   overflow-wrap: anywhere; }  .workspace-id-endpoint-address .workspace-id-token \{   max-width: 100%; }  .workspace-id-pilot .rkb-api-examples > .tabs > .tabs-header > ul \{   column-gap: 12px; }  .workspace-id-pilot .rkb-api-examples > .tabbed-content-box > .tab-box > .tab-item-container \{   display: flex;   flex: 1;   max-width: none;   overflow-x: auto;   overflow-y: hidden;   scrollbar-width: thin; }  .workspace-id-pilot .rkb-api-examples > .tabbed-content-box > .tab-box .tab-item \{   flex: none;   padding-inline: 6px !important; }  .workspace-id-pilot .rkb-api-examples > .tabbed-content-box > .tab-box > .tab-box-button \{   display: none; }  .workspace-id-save-status:not(:empty) \{   color: var(--rkb-api-muted);   font-size: 13px; }  .workspace-id-pilot .workspace-id-save-status:empty \{   margin: 0; }  .workspace-id-pilot .workspace-id-request :is(.code-group, .code-block, .help-code-block) \{   min-width: 0; }  .workspace-id-pilot .workspace-id-authorization \{   padding-block: 6px 14px;   margin-block-end: 12px; }  .workspace-id-endpoint-title \{   color: var(--rkb-api-muted);   font-size: 12px;   font-weight: 500;   white-space: nowrap; }  /\* Model list example layout. \*/ .rkb-api.workspace-id-pilot .rkb-api-examples \{   max-height: none;   overflow: visible;   scrollbar-gutter: auto; }  @media screen \{   .rkb-api.workspace-id-pilot .workspace-id-response     :is(\[data-component-part="code-block-root"], .help-code-block pre) \{     max-height: var(--model-list-response-height, min(22rem, 42dvh)) !important;     overflow: auto;   } }  @media screen and (height \< 46.3125em) \{   .rkb-api.workspace-id-pilot .rkb-api-examples \{     position: static;   } }  @media screen and (height >= 46.3125em) \{   @container rkb-api (min-width: 720px) \{     .rkb-api.workspace-id-pilot .rkb-api-examples \{       /\* Leave room for the scenario tabs, card headers and gaps in the sticky column. \*/       --model-list-code-height: calc(100dvh - var(--rkb-api-top) - 16rem);       --model-list-request-height: clamp(14rem, calc(var(--model-list-code-height) \* .45), 24rem);       --model-list-response-height: min(22rem, calc(var(--model-list-code-height) - var(--model-list-request-height)));     }      .rkb-api.workspace-id-pilot .workspace-id-request       :is(\[data-component-part="code-block-root"], .help-code-block pre) \{       max-height: var(--model-list-request-height) !important;       overflow: auto;     }   } }  .workspace-id-pilot .rkb-api-field li \{   font-size: 14px;   line-height: 1.75; }  .workspace-id-pilot .rkb-api-field \[data-component-part="accordion-title"], .icms-help-docs-content .workspace-id-pilot .rkb-api-field .collapse .expandable-title-bold .title p \{   font-size: 12px;   font-weight: 500; }  .workspace-id-pilot .workspace-id-request > .code-group > \[data-component-part="code-group-tab-bar"] > :first-child > span \{   display: none; }  .workspace-id-pilot .workspace-id-request > .code-group > \[data-component-part="code-group-tab-bar"] > :first-child::before, .workspace-id-pilot .workspace-id-example-labeled \[data-component-part="code-block-header-filename"]::before, .workspace-id-pilot :is(.workspace-id-request, .workspace-id-response) .help-code-block .left-tools::before \{   content: var(--model-list-example-title); }  .workspace-id-pilot .workspace-id-request > .code-group > \[data-component-part="code-group-tab-bar"] > :first-child::before, .workspace-id-pilot :is(.workspace-id-request, .workspace-id-response) \[data-component-part="code-block-header-filename"], .workspace-id-pilot .workspace-id-example-labeled \[data-component-part="code-block-header-filename"]::before, .workspace-id-pilot :is(.workspace-id-request, .workspace-id-response) .help-code-block .left-tools::before \{   color: var(--rkb-api-muted);   font-size: 12px;   font-weight: 500;   white-space: nowrap; }  .workspace-id-pilot .workspace-id-example-labeled \[data-component-part="code-block-header-filename"] \{   font-size: 0; }  .workspace-id-pilot :is(.workspace-id-request, .workspace-id-response)   :is(\[data-component-part="code-group-tab-bar"], \[data-component-part="code-block-header"]) \{   align-items: center;   min-height: 38px;   padding-inline: 12px; }  .workspace-id-pilot .workspace-id-request   :is(\[data-component-part="code-group-tab-bar"], \[data-component-part="code-block-header"], .code-tools) \{   position: relative;   z-index: 1; }  .workspace-id-pilot .workspace-id-request   \[data-component-part="code-group-tab-bar"] button\[aria-haspopup="menu"] \{   padding-block: 0;   border-radius: 6px; }  .workspace-id-pilot .workspace-id-request   \[data-component-part="code-group-tab-bar"] button\[aria-haspopup="menu"] > div \{   min-height: 30px;   padding-block: 0;   border-radius: 6px;   color: var(--rkb-api-muted); }  .workspace-id-pilot .workspace-id-request   \[data-component-part="code-group-tab-bar"] button\[aria-haspopup="menu"] > div:hover \{   background: var(--api-host-canvas);   color: var(--rkb-api-accent); }  .workspace-id-pilot :is(.workspace-id-request, .workspace-id-response)   :is(button\[data-testid="copy-code-button"], .help-code-block .copy-btn) \{   display: inline-grid;   place-items: center;   flex: none;   width: 30px;   height: 30px;   padding: 0;   color: var(--rkb-api-muted); }  .workspace-id-pilot :is(.workspace-id-request, .workspace-id-response)   :is(button\[data-testid="copy-code-button"], .help-code-block .copy-btn):hover \{   color: var(--rkb-api-accent); }  .workspace-id-pilot :is(.workspace-id-request, .workspace-id-response)   button\[data-testid="copy-code-button"] > svg \{   color: inherit; }  .icms-help-docs-content .workspace-id-pilot .help-code-block .code-tools .copy-btn \{   color: var(--rkb-api-muted); }  .icms-help-docs-content .workspace-id-pilot .help-code-block .code-tools .copy-btn:hover \{   color: var(--rkb-api-accent); }  .workspace-id-pilot .help-code-block .copy-btn.help-icon-fuzhi:has(> .workspace-id-copy-glyph)::before, .workspace-id-pilot .help-code-block .copy-btn:not(.help-icon-fuzhi) > .workspace-id-copy-glyph \{   display: none; }  .workspace-id-pilot .workspace-id-request > .code-group \{   border-radius: 12px; }  .workspace-id-pilot .workspace-id-request pre, .workspace-id-pilot .workspace-id-request pre > code \{   min-inline-size: 0;   max-inline-size: 100%;   white-space: pre-wrap;   overflow-wrap: anywhere; }  .workspace-id-pilot :is(.workspace-id-request, .workspace-id-response) .help-code-block \{   padding: 0 8px 8px;   border: 1px solid var(--rkb-api-border);   border-radius: 12px;   background: var(--adoc-color-bg, #fff); }  .workspace-id-pilot .workspace-id-request .tabbed-codeblock-box \{   border: 0; }  .icms-help-docs-content .workspace-id-pilot .workspace-id-request .tabbed-codeblock-box.workspace-id-language-dropdown > .tab-box \{   display: none; }  .workspace-id-pilot :is(.workspace-id-request, .workspace-id-response) .help-code-block > .code-tools \{   position: static;   display: flex;   align-items: center;   justify-content: space-between;   width: auto;   min-height: 38px;   margin: 0;   padding: 0 12px;   border-radius: 11px 11px 0 0;   background: transparent;   box-shadow: none; }  .workspace-id-pilot :is(.workspace-id-request, .workspace-id-response) .help-code-block pre \{   margin: 0;   border-radius: 8px;   background: var(--rkb-api-surface); }  .workspace-id-pilot .workspace-id-request .help-code-block .right-tools \{   display: flex;   align-items: center;   flex: none;   gap: 6px; }</style>

<span id="a1b2c3d4e5f010" />

<span id="前提条件" />

<div className="rkb-api workspace-id-pilot">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <span id="a1b2c3d4e5f020" />

      <span id="请求说明" />

      <span id="请求地址" />

      <div className="api-host-regions">
        <div className="api-host-region-fallback">
          <Tabs>
            <Tab title="华北2（北京）">
              <div className="rkb-api-endpoint" role="group" aria-label="华北2（北京）"><span className="rkb-api-method">GET</span><code><span>https</span>://WorkspaceId.cn-beijing.maas.aliyuncs.com/api/v1/models</code></div>
            </Tab>

            <Tab title="新加坡">
              <div className="rkb-api-endpoint" role="group" aria-label="新加坡"><span className="rkb-api-method">GET</span><code><span>https</span>://WorkspaceId.ap-southeast-1.maas.aliyuncs.com/api/v1/models</code></div>
            </Tab>

            <Tab title="中国香港">
              <div className="rkb-api-endpoint" role="group" aria-label="中国香港"><span className="rkb-api-method">GET</span><code><span>https</span>://WorkspaceId.cn-hongkong.maas.aliyuncs.com/api/v1/models</code></div>
            </Tab>

            <Tab title="日本（东京）">
              <div className="rkb-api-endpoint" role="group" aria-label="日本（东京）"><span className="rkb-api-method">GET</span><code><span>https</span>://WorkspaceId.ap-northeast-1.maas.aliyuncs.com/api/v1/models</code></div>
            </Tab>

            <Tab title="德国（法兰克福）">
              <div className="rkb-api-endpoint" role="group" aria-label="德国（法兰克福）"><span className="rkb-api-method">GET</span><code><span>https</span>://WorkspaceId.eu-central-1.maas.aliyuncs.com/api/v1/models</code></div>
            </Tab>

            <Tab title="美国（弗吉尼亚）">
              <div className="rkb-api-endpoint" role="group" aria-label="美国（弗吉尼亚）"><span className="rkb-api-method">GET</span><code><span>https</span>://dashscope-us.aliyuncs.com/api/v1/models</code></div>
            </Tab>
          </Tabs>
        </div>
      </div>

      <p className="workspace-id-save-status" />

      <div className="rkb-api-group">
        ## 请求头

        <div className="rkb-api-field workspace-id-authorization">
          <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">String</span><span className="rkb-api-required">必填</span></div>

          格式为 `Bearer <API Key>`。在所选地域的 [API Key 管理](https://bailian.console.aliyun.com/cn-beijing/model/settings/api-key)页面选择业务空间并获取 API Key。
        </div>
      </div>

      <span id="a1b2c3d4e5f100" />

      <span id="请求参数" />

      <span id="查询参数-query-string" />

      <div className="rkb-api-group">
        ## 查询参数

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">String</span><span className="rkb-api-optional">可选</span></div>

          按模型名称进行模糊搜索。示例：`qwen`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">String</span><span className="rkb-api-optional">可选</span></div>

          按模型 ID 进行精确查询。示例：`qwen3.8-max`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>language</code><span className="rkb-api-type">String</span><span className="rkb-api-optional">可选</span></div>

          返回结果的语言。

          - `zh-CN`：中文
          - `en-US`：英文
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page\_no</code><span className="rkb-api-type">Integer</span><span className="rkb-api-optional">可选</span></div>

          页码，从 1 开始。默认值：`1`。查询后续页时递增 `page_no`，根据响应中 `output` 下的 `total` 字段判断是否读完。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page\_size</code><span className="rkb-api-type">Integer</span><span className="rkb-api-optional">可选</span></div>

          每页返回的模型数量。默认值：`20`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>providers</code><span className="rkb-api-type">Array\[String]</span><span className="rkb-api-optional">可选</span></div>

          按模型作者筛选。DashScope Python SDK 2.x 的 `provider` 参数只在客户端筛选当前页，返回对象的 `total_count` 仍为筛选前的总数。

          <span id="accordion-providers-可选值" />

          <Accordion title="点击查看可选值">
            - `qwen`：阿里巴巴-千问
            - `zhipu-ai`：智谱AI
            - `wan`：阿里巴巴-万相
            - `qwen-domain-model`：阿里巴巴-领域模型
            - `mini-max`：MiniMax
            - `moonshot-ai`：月之暗面
            - `deepseek`：DeepSeek
            - `happyhorse`：阿里巴巴-HappyHorse
            - `kling`：可灵AI
            - `pixverse`：PixVerse
            - `vidu`：Vidu
            - `tripo`：Tripo
            - `xiaomi`：小米MiMo
          </Accordion>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>inference\_providers</code><span className="rkb-api-type">Array\[String]</span><span className="rkb-api-optional">可选</span></div>

          按推理服务供应商筛选。

          <span id="accordion-inference-providers-可选值" />

          <Accordion title="点击查看可选值">
            - `aliyun-bailian`：阿里云百炼
            - `alibaba-cloud-modelstudio`：Alibaba Cloud Model Studio
            - `siliconflow`：硅基流动
            - `moonshot`：Kimi
            - `mini-max`：MiniMax
            - `kling`：Kling AI
            - `vidu`：Vidu
            - `pixverse`：PixVerse
            - `vanchin`：快手万擎
            - `xiaomi`：小米MiMo
            - `zhipu-ai`：Zhipu AI
            - `tripo`：Tripo
          </Accordion>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>capabilities</code><span className="rkb-api-type">Array\[String]</span><span className="rkb-api-optional">可选</span></div>

          按文本生成、深度思考等模型能力筛选。此参数需通过 HTTP API 使用。

          <span id="accordion-capabilities-可选值" />

          <Accordion title="点击查看可选值">
            - `Reasoning`：深度思考
            - `VU`：视觉理解
            - `IG`：图片生成
            - `VG`：视频生成
            - `ASR`：语音识别
            - `TTS`：语音合成
            - `ME`：多模态向量
            - `Realtime-Omni`：实时全模态
            - `Multimodal-Omni`：全模态
            - `Realtime-Text-to-Speech`：实时语音合成
            - `TG`：文本生成
            - `TR`：文本向量
            - `Realtime-ASR`：实时语音识别
            - `Realtime-Audio-Translate`：实时语音翻译
            - `3D-generation`：3D 生成
            - `Realtime-Chatting`：实时语音对话

            传入多个值时重复参数名，例如 `capabilities=TG&capabilities=Reasoning`，返回支持文本生成或深度思考的模型。
          </Accordion>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>features</code><span className="rkb-api-type">Array\[String]</span><span className="rkb-api-optional">可选</span></div>

          按模型特性筛选，如 function calling 和结构化输出。 此参数需通过 HTTP API 使用。

          <span id="accordion-features-可选值" />

          - `model-experience`：模型体验
          - `function-calling`：function calling
          - `structured-outputs`：结构化输出
          - `web-search`：联网搜索
          - `prefix-completion`：前缀续写
          - `cache`：cache缓存
          - `batch`：批量推理
          - `fine-tuning`：模型调优
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>context\_window</code><span className="rkb-api-type">Integer</span><span className="rkb-api-optional">可选</span></div>

          按上下文长度筛选，返回上下文长度严格小于该值的模型。示例：`20000`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>service\_site</code><span className="rkb-api-type">String</span><span className="rkb-api-optional">可选</span></div>

          按部署模式筛选。不传时返回所有部署模式的模型。

          <span id="accordion-service-site-可选值" />

          - `global`：全球
          - `international`：国际
          - `asia-pacific-china`：中国
          - `cn-hongkong`：中国香港
          - `european-union`：欧盟
          - `united-states`：美国
          - `japan`：日本
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>supports</code><span className="rkb-api-type">Array\[String]</span><span className="rkb-api-optional">可选</span></div>

          按模型支持的应用场景筛选。默认值：`inference`。

          <span id="accordion-supports-可选值" />

          - `inference`：支持推理的模型
          - `deploy`：支持部署的模型
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>deployment\_methods</code><span className="rkb-api-type">Array\[String]</span><span className="rkb-api-optional">可选</span></div>

          按部署方式筛选。

          <span id="accordion-deployment-methods-可选值" />

          - `ptu`：预置吞吐量（Provisioned Throughput Unit）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>deployment\_ptu\_service\_tiers</code><span className="rkb-api-type">Array\[String]</span><span className="rkb-api-optional">可选</span></div>

          按 PTU 类型筛选，使用时需同时设置 `deployment_methods` 包含 `ptu`。
        </div>
      </div>

      <span id="返回说明" />

      ## 返回参数 <span id="a1b2c3d4e5f300" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>code</code><span className="rkb-api-type">String | null</span></div>

          错误码。查询成功时为 `null`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>message</code><span className="rkb-api-type">String | null</span></div>

          错误信息。查询成功时为 `null`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>success</code><span className="rkb-api-type">Boolean</span></div>

          查询是否成功。
        </div>

        <div className="rkb-api-field">
          <span id="accordion-output-models" />

          <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">Object</span></div>

          模型列表及分页信息。

          <Accordion title="查看子字段">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>total</code><span className="rkb-api-type">Number</span></div>

              符合条件的模型总数。DashScope Python SDK 2.x 在返回对象的 `total_count` 字段中提供该值。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>page\_no</code><span className="rkb-api-type">Number</span></div>

              当前页码。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>page\_size</code><span className="rkb-api-type">Number</span></div>

              每页条数。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>models</code><span className="rkb-api-type">Array\[Object]</span></div>

              模型列表，每个元素为一个模型对象。分页响应示例仅保留一条模型记录。

              <Accordion title="查看子字段">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">String</span></div>

                  模型 ID，用于 API 调用时指定模型。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">String</span></div>

                  模型的名称。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">String</span></div>

                  模型的功能描述。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>provider</code><span className="rkb-api-type">String</span></div>

                  模型作者，如 `qwen`。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>capabilities</code><span className="rkb-api-type">Array\[String]</span></div>

                  模型支持的能力，取值与查询参数 `capabilities` 一致。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>inference\_provider</code><span className="rkb-api-type">String</span></div>

                  推理服务供应商，如 `aliyun-bailian`。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>features</code><span className="rkb-api-type">Array\[String]</span></div>

                  模型支持的特性，取值与查询参数 `features` 一致。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>prices</code><span className="rkb-api-type">Array\[Object]</span></div>

                  模型定价信息，按计费区间返回。

                  <Accordion title="查看子字段">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>prices</code><span className="rkb-api-type">Array\[Object]</span></div>

                      该计费区间的价格列表。

                      <Accordion title="查看子字段">
                        - `type`：计费项。
                        - `price`：单价。
                        - `price_unit`：单位，如“每百万tokens”。
                        - `price_name`：价格描述，如“输入”。
                        - `time_band`（String）：该价格条目的时段标识。示例值为 `standard`。
                      </Accordion>
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>range\_name</code><span className="rkb-api-type">String</span></div>

                      分段名称。无分段计费时为 `Default`，有分段计费时为具体区间，如 `32k<Input<=128k`。
                    </div>
                  </Accordion>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>published\_time</code><span className="rkb-api-type">String</span></div>

                  模型发布时间，格式：`yyyy-MM-dd HH:mm:ss`。可能为 `null`。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>inference\_metadata</code><span className="rkb-api-type">Object</span></div>

                  模型的输入输出模态信息。

                  <Accordion title="查看子字段">
                    - `response_modality`（Array\[String]）：输出模态。
                    - `request_modality`（Array\[String]）：输入模态。

                    输入和输出模态的可选值：

                    - `Text`
                    - `Image`
                    - `Audio`
                    - `Video`
                  </Accordion>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>model\_info</code><span className="rkb-api-type">Object</span></div>

                  模型的上下文长度信息。字段值为 `null` 表示无限制或不适用。

                  <Accordion title="查看子字段">
                    - `context_window`（Integer）：上下文窗口总长度
                    - `max_input_tokens`（Integer）：最大输入 Token 数
                    - `max_output_tokens`（Integer）：最大输出 Token 数
                    - `max_reasoning_tokens`（Integer）：最大推理 Token 数
                    - `reasoning_max_input_tokens`（Integer）：最大输入（思考）
                    - `reasoning_max_output_tokens`（Integer）：最大输出（思考）
                  </Accordion>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>equivalent\_snapshot</code><span className="rkb-api-type">String</span></div>

                  对应的快照模型
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>inference\_offline\_info</code><span className="rkb-api-type">Object</span></div>

                  推理场景下线信息。

                  <Accordion title="查看子字段">
                    下线信息条目（`$`）包含以下字段。

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>offline\_time</code><span className="rkb-api-type">Date</span></div>

                      预计下线时间。
                    </div>
                  </Accordion>
                </div>
              </Accordion>
            </div>
          </Accordion>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">String</span></div>

          请求 ID，用于问题排查。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      <span id="a1b2c3d4e5f400" />

      <span id="请求示例" />

      <span id="a1b2c3d4e5f500" />

      <span id="返回示例" />

      <Tabs>
        <Tab title="默认查询">
          <div className="workspace-id-request" role="group" aria-label="请求示例">
            <CodeGroup dropdown>
              ```bash title="curl"
              curl --get "https://WorkspaceId.cn-beijing.maas.aliyuncs.com/api/v1/models" \
                  -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
                  -d "page_no=1" \
                  -d "page_size=20"
              ```

              ```python title="Python SDK"
              import os
              import dashscope

              client = dashscope.Client(
                  api_key=os.getenv('DASHSCOPE_API_KEY'),
                  base_url="https://WorkspaceId.cn-beijing.maas.aliyuncs.com/api/v1",
              )

              resp = client.models.list(
                  page_no=1,
                  page_size=20,
              )
              # 返回分页对象：resp.models 为当前页模型列表，resp.total_count 为符合条件的模型总数
              print(resp.models)
              ```
            </CodeGroup>
          </div>

          <div className="workspace-id-response" role="group" aria-label="响应示例">
            ```json title="响应示例" height="240" expandable
            {
                "code": null,
                "message": null,
                "success": true,
                "output": {
                    "total": 373,
                    "page_no": 1,
                    "page_size": 20,
                    "models": [
                        {
                            "model": "qwen3.8-max",
                            "name": "Qwen3.8-Max",
                            "description": "2.4万亿参数MoE旗舰，编程与办公能力全面跃升，可自主编程十数天交付完整项目。胜任法律、金融、设计等数百种专业任务，一次对话端到端交付生产级成果。原生视觉理解贯穿规划、执行与验证全流程，支持超长文档与长视频的深度语义解析。长程任务中自主规划与闭环迭代，持续进化。",
                            "provider": "qwen",
                            "capabilities": ["Reasoning", "VU", "TG"],
                            "inference_provider": "aliyun-bailian",
                            "features": ["cache", "function-calling"],
                            "prices": [
                                {
                                    "prices": [
                                        {
                                            "type": "input_token",
                                            "price": "12",
                                            "price_unit": "每百万tokens",
                                            "price_name": "输入",
                                            "time_band": "standard"
                                        },
                                        {
                                            "type": "output_token",
                                            "price": "36",
                                            "price_unit": "每百万tokens",
                                            "price_name": "输出",
                                            "time_band": "standard"
                                        }
                                    ],
                                    "range_name": "Default"
                                }
                            ],
                            "published_time": "2026-08-02 12:14:32",
                            "inference_metadata": {
                                "response_modality": ["Text"],
                                "request_modality": ["Image", "Text", "Video"]
                            },
                            "model_info": {
                                "context_window": 1000000,
                                "max_input_tokens": 991808,
                                "max_output_tokens": 131072,
                                "max_reasoning_tokens": 262144,
                                "reasoning_max_input_tokens": 983616,
                                "reasoning_max_output_tokens": 131072
                            }
                        }
                    ]
                },
                "request_id": "实际请求 ID"
            }
            ```
          </div>
        </Tab>

        <Tab title="按模型 ID 查询">
          <div className="workspace-id-request" role="group" aria-label="请求示例">
            <CodeGroup dropdown>
              ```bash title="curl"
              curl --get "https://WorkspaceId.cn-beijing.maas.aliyuncs.com/api/v1/models" \
                  -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
                  -d "model=qwen3.8-max" \
                  -d "page_no=1" \
                  -d "page_size=20"
              ```

              ```python title="Python SDK"
              import os
              import dashscope

              client = dashscope.Client(
                  api_key=os.getenv("DASHSCOPE_API_KEY"),
                  base_url="https://WorkspaceId.cn-beijing.maas.aliyuncs.com/api/v1",
              )

              model = client.models.get("qwen3.8-max")
              print(model)
              ```
            </CodeGroup>
          </div>

          <div className="workspace-id-response" role="group" aria-label="响应示例">
            ```json title="响应示例" height="240" expandable
            {
                "code": null,
                "message": null,
                "success": true,
                "output": {
                    "total": 1,
                    "page_no": 1,
                    "page_size": 20,
                    "models": [
                        {
                            "model": "qwen3.8-max",
                            "name": "Qwen3.8-Max",
                            "description": "2.4万亿参数MoE旗舰，编程与办公能力全面跃升，可自主编程十数天交付完整项目。胜任法律、金融、设计等数百种专业任务，一次对话端到端交付生产级成果。原生视觉理解贯穿规划、执行与验证全流程，支持超长文档与长视频的深度语义解析。长程任务中自主规划与闭环迭代，持续进化。",
                            "provider": "qwen",
                            "capabilities": ["Reasoning", "VU", "TG"],
                            "inference_provider": "aliyun-bailian",
                            "features": ["cache", "function-calling"],
                            "prices": [
                                {
                                    "prices": [
                                        {
                                            "type": "input_token",
                                            "price": "12",
                                            "price_unit": "每百万tokens",
                                            "price_name": "输入",
                                            "time_band": "standard"
                                        },
                                        {
                                            "type": "output_token",
                                            "price": "36",
                                            "price_unit": "每百万tokens",
                                            "price_name": "输出",
                                            "time_band": "standard"
                                        }
                                    ],
                                    "range_name": "Default"
                                }
                            ],
                            "published_time": "2026-08-02 12:14:32",
                            "inference_metadata": {
                                "response_modality": ["Text"],
                                "request_modality": ["Image", "Text", "Video"]
                            },
                            "model_info": {
                                "context_window": 1000000,
                                "max_input_tokens": 991808,
                                "max_output_tokens": 131072,
                                "max_reasoning_tokens": 262144,
                                "reasoning_max_input_tokens": 983616,
                                "reasoning_max_output_tokens": 131072
                            }
                        }
                    ]
                },
                "request_id": "实际请求 ID"
            }
            ```
          </div>
        </Tab>

        <Tab title="按模型作者查询">
          <div className="workspace-id-request" role="group" aria-label="请求示例">
            ```bash title="请求示例"
            curl --get "https://WorkspaceId.cn-beijing.maas.aliyuncs.com/api/v1/models" \
                -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
                -d "providers=qwen" \
                -d "page_no=1" \
                -d "page_size=100"
            ```
          </div>

          <div className="workspace-id-response" role="group" aria-label="响应示例">
            ```json title="响应示例" height="240" expandable
            {
                "code": null,
                "message": null,
                "success": true,
                "output": {
                    "total": 147,
                    "page_no": 1,
                    "page_size": 100,
                    "models": [
                        {
                            "model": "qwen3.8-max",
                            "name": "Qwen3.8-Max",
                            "description": "2.4万亿参数MoE旗舰，编程与办公能力全面跃升，可自主编程十数天交付完整项目。胜任法律、金融、设计等数百种专业任务，一次对话端到端交付生产级成果。原生视觉理解贯穿规划、执行与验证全流程，支持超长文档与长视频的深度语义解析。长程任务中自主规划与闭环迭代，持续进化。",
                            "provider": "qwen",
                            "capabilities": ["Reasoning", "VU", "TG"],
                            "inference_provider": "aliyun-bailian",
                            "features": ["cache", "function-calling"],
                            "prices": [
                                {
                                    "prices": [
                                        {
                                            "type": "input_token",
                                            "price": "12",
                                            "price_unit": "每百万tokens",
                                            "price_name": "输入",
                                            "time_band": "standard"
                                        },
                                        {
                                            "type": "output_token",
                                            "price": "36",
                                            "price_unit": "每百万tokens",
                                            "price_name": "输出",
                                            "time_band": "standard"
                                        }
                                    ],
                                    "range_name": "Default"
                                }
                            ],
                            "published_time": "2026-08-02 12:14:32",
                            "inference_metadata": {
                                "response_modality": ["Text"],
                                "request_modality": ["Image", "Text", "Video"]
                            },
                            "model_info": {
                                "context_window": 1000000,
                                "max_input_tokens": 991808,
                                "max_output_tokens": 131072,
                                "max_reasoning_tokens": 262144,
                                "reasoning_max_input_tokens": 983616,
                                "reasoning_max_output_tokens": 131072
                            }
                        }
                    ]
                },
                "request_id": "实际请求 ID"
            }
            ```
          </div>
        </Tab>

        <Tab title="按能力查询">
          <div className="workspace-id-request" role="group" aria-label="请求示例">
            ```bash title="请求示例"
            curl --get "https://WorkspaceId.cn-beijing.maas.aliyuncs.com/api/v1/models" \
                -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
                -d "capabilities=TG" \
                -d "page_no=1" \
                -d "page_size=20"
            ```
          </div>

          <div className="workspace-id-response" role="group" aria-label="响应示例">
            ```json title="响应示例" height="240" expandable
            {
                "code": null,
                "message": null,
                "success": true,
                "output": {
                    "total": 108,
                    "page_no": 1,
                    "page_size": 20,
                    "models": [
                        {
                            "model": "qwen3.8-max",
                            "name": "Qwen3.8-Max",
                            "description": "2.4万亿参数MoE旗舰，编程与办公能力全面跃升，可自主编程十数天交付完整项目。胜任法律、金融、设计等数百种专业任务，一次对话端到端交付生产级成果。原生视觉理解贯穿规划、执行与验证全流程，支持超长文档与长视频的深度语义解析。长程任务中自主规划与闭环迭代，持续进化。",
                            "provider": "qwen",
                            "capabilities": ["Reasoning", "VU", "TG"],
                            "inference_provider": "aliyun-bailian",
                            "features": ["cache", "function-calling"],
                            "prices": [
                                {
                                    "prices": [
                                        {
                                            "type": "input_token",
                                            "price": "12",
                                            "price_unit": "每百万tokens",
                                            "price_name": "输入",
                                            "time_band": "standard"
                                        },
                                        {
                                            "type": "output_token",
                                            "price": "36",
                                            "price_unit": "每百万tokens",
                                            "price_name": "输出",
                                            "time_band": "standard"
                                        }
                                    ],
                                    "range_name": "Default"
                                }
                            ],
                            "published_time": "2026-08-02 12:14:32",
                            "inference_metadata": {
                                "response_modality": ["Text"],
                                "request_modality": ["Image", "Text", "Video"]
                            },
                            "model_info": {
                                "context_window": 1000000,
                                "max_input_tokens": 991808,
                                "max_output_tokens": 131072,
                                "max_reasoning_tokens": 262144,
                                "reasoning_max_input_tokens": 983616,
                                "reasoning_max_output_tokens": 131072
                            }
                        }
                    ]
                },
                "request_id": "实际请求 ID"
            }
            ```
          </div>
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## 错误码 <span id="a1b2c3d4e5f600" />

如果调用失败，会返回错误信息。更多错误码及解决方法，请参见[错误信息](/zh/model-studio/error-code)。

<div dangerouslySetInnerHTML={{__html: "<img class=\"api-host-bootstrap\" src=\"data:image/png;base64,\" alt=\"\" width=\"1\" height=\"1\" onerror=\"this.onerror=null;&#10;const content=this.closest(&#x27;.icms-help-docs-content&#x27;);&#10;if(!content)return;&#10;if(window.modelStudioAPIHost)&#123;window.modelStudioAPIHost.schedule();&#125;&#10;else if(!document.getElementById(&#x27;model-studio-api-host-script&#x27;))&#123;&#10;const script=document.createElement(&#x27;script&#x27;);&#10;script.id=&#x27;model-studio-api-host-script&#x27;;&#10;const origin=location.hostname===&#x27;pre-help.aliyun.com&#x27;?&#x27;https://pre-sfm-cn-doc.alibaba-inc.com&#x27;:location.hostname===&#x27;help.aliyun.com&#x27;?&#x27;https://docs.bailian.console.aliyun.com&#x27;:location.origin;&#10;script.src=origin+&#x27;/api-host.js?v=806f6085eea1&#x27;;&#10;script.onerror=()=>&#123;&#10;script.remove();&#10;if(content.querySelector(&#x27;.api-host-load-error&#x27;))return;&#10;const status=content.querySelector(&#x27;.workspace-id-save-status&#x27;)||document.createElement(&#x27;p&#x27;);&#10;status.classList.add(&#x27;api-host-load-error&#x27;);&#10;status.setAttribute(&#x27;role&#x27;,&#x27;status&#x27;);&#10;status.textContent="业务空间 ID 编辑未加载，请刷新页面重试。";&#10;if(!status.isConnected)content.prepend(status);&#10;&#125;;&#10;document.head.append(script);&#10;&#125;\">"}} />
