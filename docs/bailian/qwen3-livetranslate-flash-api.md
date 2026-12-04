> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 音视频翻译

> 本文介绍通过 OpenAI 兼容接口调用 qwen3-livetranslate-flash 模型的输入与输出参数。

<meta property="og:title" content="音视频翻译" />

<style>/\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   font-size: 14px;   line-height: 1.75;   color: inherit; } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start;   scrollbar-gutter: stable;   overscroll-behavior: contain; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } .rkb-api .rkb-api-examples pre \{ max-height: none; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } .rkb-api .rkb-api-examples \[data-component-part="code-block-root"] \{   height: auto !important;   max-height: none !important; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);     max-height: calc(100vh - var(--rkb-api-top) - 24px);     max-height: calc(100dvh - var(--rkb-api-top) - 24px);     overflow: auto;   } } @media (max-height: 500px) \{   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } } @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } }</style>

<style>/\* API Host: shared base styles, synchronized into pilot MDX pages. \*/ .api-host-bootstrap \{   display: none !important; }  .workspace-id-token \{   --workspace-id-color: #5d32bd;   display: inline-flex;   gap: 2px;   vertical-align: baseline; }  .dark .workspace-id-token, \[data-theme="dark"] .workspace-id-token \{   --workspace-id-color: #c3a7ff; }  .workspace-id-pencil \{   display: inline-grid;   place-items: center;   align-self: start;   flex: none;   width: 17px;   height: 20px;   padding: 0;   border: 0;   border-radius: 3px;   background: transparent;   color: var(--workspace-id-color);   cursor: pointer; }  .workspace-id-pencil:hover \{   background: color-mix(in srgb, var(--workspace-id-color) 10%, transparent); }  .workspace-id-pencil svg \{   width: 12px;   height: 12px;   fill: none;   stroke: currentColor;   stroke-width: 1.8;   stroke-linecap: round;   stroke-linejoin: round; }  .workspace-id-editor \{   min-width: 1ch;   display: block;   max-width: 100%;   color: var(--workspace-id-color);   font-style: italic;   font-weight: 650;   cursor: text;   text-decoration: underline dotted;   text-underline-offset: .2em;   overflow-wrap: anywhere; }  .workspace-id-editor:is(:empty, :has(> br:only-child)) \{   min-width: 8ch;   min-height: 1em;   border-bottom: 1px dotted currentColor; }  .workspace-id-token\[data-save-error] .workspace-id-editor \{   text-decoration-color: #b56a00; }  .workspace-id-editor:focus \{   font-style: normal;   outline: none;   background: color-mix(in srgb, var(--workspace-id-color) 10%, transparent);   border-radius: 3px;   text-decoration-style: solid; }  .api-host-help-popover \{   position: fixed;   inset: auto;   width: max-content;   max-width: calc(100vw - 24px);   margin: 0;   padding: 8px 12px;   border: 1px solid #dfe3eb;   border-radius: 8px;   background: #fff;   color: #242933;   box-shadow: 0 6px 24px rgb(0 0 0 / .12);   font-family: inherit;   font-size: 13px;   line-height: 1.6;   white-space: normal; }  .api-host-help-popover a \{   color: inherit;   text-decoration: underline;   text-underline-offset: 3px; }  html.dark .api-host-help-popover \{   border-color: #343840;   background: #16181d;   color: #e5e7eb; }  /\* Workspace ID reference endpoints. \*/ .api-host-region-fallback\[hidden] \{   display: none !important; }  .api-host-copy-control \{   align-items: center;   justify-content: center;   flex: none;   padding: 4px;   border: 0;   background: transparent;   color: var(--rkb-api-muted);   cursor: pointer; }  .api-host-copy-control:hover \{   background: var(--api-host-canvas);   color: var(--rkb-api-accent); }  .api-host-copy-control:focus-visible \{   outline: 1px solid var(--api-host-accent);   outline-offset: 1px; }  .workspace-id-copy-glyph \{   width: 16px;   height: 16px;   fill: none;   stroke: currentColor;   stroke-width: 1.5;   stroke-linecap: round;   stroke-linejoin: round;   pointer-events: none; }  .workspace-id-copy-feedback \{   position: relative; }  .workspace-id-copy-feedback:has(> \[data-copy-state]) \{   z-index: 11; }  .workspace-id-copy-feedback:has(> \[data-copy-state]) > \[aria-hidden="true"] \{   visibility: hidden; }  .workspace-id-copy-button > .workspace-id-copy-check, .workspace-id-copy-button\[data-copy-state="copied"] > :not(.workspace-id-copy-check) \{   display: none; }  .workspace-id-copy-button\[data-copy-state="copied"] > .workspace-id-copy-check \{   display: block;   width: 16px;   height: 16px;   fill: none;   stroke: currentColor;   stroke-width: 2;   stroke-linecap: round;   stroke-linejoin: round; }  .workspace-id-copy-status \{   position: absolute;   inset-block-start: 100%;   inset-inline-end: 0;   pointer-events: none; }  .workspace-id-copy-status:empty \{   width: 1px;   height: 1px;   overflow: hidden;   clip-path: inset(50%); }  .workspace-id-copy-status:not(:empty) \{   width: max-content;   max-width: min(210px, 65vw);   padding: 3px 7px;   border: 1px solid var(--rkb-api-border);   border-radius: 5px;   background: var(--adoc-color-bg, Canvas);   color: var(--adoc-color-text-primary, CanvasText);   font-size: 12px;   font-weight: 500;   line-height: 1.5; }  .workspace-id-pilot, .workspace-id-reference \{   --api-host-accent: var(--rkb-api-accent);   --api-host-canvas: color-mix(in srgb, currentColor 8%, transparent); }  .workspace-id-reference \{   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   container: rkb-api / inline-size;   margin-block: 16px; }  .workspace-id-reference .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650; }  .dark .workspace-id-pilot, \[data-theme="dark"] .workspace-id-pilot, .dark .workspace-id-reference, \[data-theme="dark"] .workspace-id-reference \{   color-scheme: dark; }  .workspace-id-pilot .rkb-api-fields > h2:not(:first-child) \{   margin-top: 32px; }  .workspace-id-endpoint \{   margin-block-end: 20px;   border: 1px solid var(--pt-color-line-200, var(--rkb-api-border));   border-radius: var(--pt-radius-lg, 12px);   background: var(--pt-color-neutral-50, var(--adoc-color-bg, Canvas)); }  .workspace-id-endpoint-toolbar \{   display: flex;   align-items: center;   gap: 6px;   min-width: 0;   padding: 5px 10px 5px 12px; }  .workspace-id-select-control \{   display: inline-grid;   align-items: center;   min-width: 0;   color: var(--rkb-api-muted); }  .workspace-id-region-control \{   margin-inline-start: auto; }  .workspace-id-select-control > \* \{   grid-area: 1 / 1; }  .workspace-id-select-control > select \{   appearance: none;   field-sizing: content;   min-width: 0;   min-height: 30px;   padding: 0 26px 0 10px;   border: 0;   border-radius: 6px;   background: transparent;   color: inherit;   font: inherit;   font-size: 12px;   font-weight: 500;   cursor: pointer; }  .workspace-id-select-control > svg \{   width: 14px;   height: 14px;   margin-inline-end: 7px;   justify-self: end;   fill: none;   stroke: currentColor;   stroke-width: 2;   stroke-linecap: round;   stroke-linejoin: round;   pointer-events: none; }  .workspace-id-select-control:hover \{   color: var(--rkb-api-accent); }  .workspace-id-select-control > select:hover \{   background: var(--api-host-canvas); }  .workspace-id-select-control > select:focus-visible \{   outline: 1px solid var(--rkb-api-accent);   outline-offset: 1px; }  .workspace-id-select-control > select\[data-pointer-focus]:focus \{   outline: none;   box-shadow: none; }  .workspace-id-endpoint .api-host-copy-control \{   display: inline-grid;   place-items: center;   width: 30px;   height: 30px;   margin: 0;   border-radius: 6px; }  @container rkb-api (max-width: 360px) \{   .workspace-id-endpoint-toolbar \{     gap: 4px;     padding-inline: 8px;   }    .workspace-id-region-control select \{     padding-inline: 4px 22px;   }    .workspace-id-region-control > svg \{     margin-inline-end: 4px;   }    .workspace-id-endpoint .api-host-copy-control \{     width: 28px;   } }  @container rkb-api (max-width: 335px) \{   .workspace-id-endpoint-toolbar \{     display: grid;     grid-template-columns: minmax(0, 1fr) auto;   }    .workspace-id-endpoint-title \{     grid-column: 1 / -1;   }    .workspace-id-region-control \{     margin-inline-start: 0;   } }  .workspace-id-endpoint-address \{   display: flex;   align-items: baseline;   gap: 6px;   margin: 0 8px 8px;   padding: 8px;   border-radius: 8px;   background: var(--rkb-api-surface); }  .rkb-api .workspace-id-endpoint .workspace-id-endpoint-address > code \{   display: block;   min-width: 0;   flex: 1;   padding: 0;   background-color: transparent;   font-family: ui-monospace, SFMono-Regular, Consolas, monospace;   font-size: 12px;   line-height: 1.7;   white-space: normal;   overflow-wrap: anywhere; }  .workspace-id-endpoint-address .workspace-id-token \{   max-width: 100%; }  .workspace-id-pilot .rkb-api-examples > .tabs > .tabs-header > ul \{   column-gap: 12px; }  .workspace-id-pilot .rkb-api-examples > .tabbed-content-box > .tab-box > .tab-item-container \{   display: flex;   flex: 1;   max-width: none;   overflow-x: auto;   overflow-y: hidden;   scrollbar-width: thin; }  .workspace-id-pilot .rkb-api-examples > .tabbed-content-box > .tab-box .tab-item \{   flex: none;   padding-inline: 6px !important; }  .workspace-id-pilot .rkb-api-examples > .tabbed-content-box > .tab-box > .tab-box-button \{   display: none; }  .workspace-id-save-status:not(:empty) \{   color: var(--rkb-api-muted);   font-size: 13px; }  .workspace-id-pilot .workspace-id-save-status:empty \{   margin: 0; }  .workspace-id-pilot .workspace-id-request :is(.code-group, .code-block, .help-code-block) \{   min-width: 0; }  .workspace-id-pilot .workspace-id-authorization \{   padding-block: 6px 14px;   margin-block-end: 12px; }  .workspace-id-endpoint-title \{   color: var(--rkb-api-muted);   font-size: 12px;   font-weight: 500;   white-space: nowrap; }</style>

<style>.rkb-api .rkb-api-children \{ margin-left: 0; padding-left: 0; border-left: 0; } @container rkb-api (max-width: 719px) \{   .rkb-api details > div \{ margin-left: 8px; margin-right: 8px; }   .rkb-api details > summary \{ padding-left: 8px; padding-right: 8px; } }</style>

> 相关文档：[音视频文件翻译-千问](/zh/model-studio/qwen3-livetranslate-flash)

> 不支持通过 DashScope 接口调用。

## OpenAI 兼容 <span id="d397bcc41eu3q" />

<div className="rkb-api workspace-id-reference">
  <div className="api-host-regions">
    <div className="api-host-region-fallback">
      <div className="rkb-api-endpoint" role="group" aria-label="华北2（北京）"><span className="rkb-api-method">POST</span><code><span>https</span>://WorkspaceId.cn-beijing.maas.aliyuncs.com/compatible-mode/v1/chat/completions</code></div>
      <div className="rkb-api-endpoint" role="group" aria-label="新加坡"><span className="rkb-api-method">POST</span><code><span>https</span>://WorkspaceId.ap-southeast-1.maas.aliyuncs.com/compatible-mode/v1/chat/completions</code></div>
    </div>
  </div>

  <p className="workspace-id-save-status" />
</div>

OpenAI SDK 的 `base_url` 为上述请求地址去掉末尾的 `/chat/completions`。

<Tip>
  阿里云百炼为华北2（北京）、新加坡地域推出了业务空间专属域名，<strong>能够为推理请求提供卓越的性能和更高的稳定性</strong>，建议迁移至新域名：

  - 华北2（北京）地域：从 `https://dashscope.aliyuncs.com` 迁移至 `https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com`
  - 新加坡地域：从 `https://dashscope-intl.aliyuncs.com` 迁移至 `https://{WorkspaceId}.ap-southeast-1.maas.aliyuncs.com`

  其中 `{WorkspaceId}` 为您的业务空间 ID，可在阿里云百炼控制台的<strong>业务空间详情</strong>页面查看。现有域名仍可正常使用。
</Tip>

> 您需要已[获取与配置 API Key](/zh/model-studio/get-api-key)并[配置API Key到环境变量](/zh/model-studio/configure-api-key-through-environment-variables)。若通过OpenAI SDK进行调用，需要[安装SDK](/zh/model-studio/install-sdk)。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ### 请求体 <span id="afcd41d2b57zf" />

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

        模型名称。支持的模型：qwen3-livetranslate-flash、qwen3-livetranslate-flash-2025-12-01。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>messages</code><span className="rkb-api-type">array</span><span className="rkb-api-required">（必选）</span></div>

        消息数组，用于向大模型传递上下文。仅支持传入一个 User Message。

        <div className="rkb-api-children">
          <Accordion title="消息类型" defaultOpen>
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>User Message</code><span className="rkb-api-type">object</span><span className="rkb-api-required">（必选）</span></div>

              用户消息。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array</span><span className="rkb-api-required">（必选）</span></div>

                    消息内容。

                    <div className="rkb-api-children">
                      <Accordion title="属性">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

                          可选值：

                          - `input_audio`

                            输入音频时需设为`input_audio`。
                          - `video_url`

                            输入视频文件时需设为`video_url`。
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>input\_audio</code><span className="rkb-api-type">object</span></div>

                          输入的音频信息。当`type`为`input_audio`时是必选参数。

                          <div className="rkb-api-children">
                            <Accordion title="属性">
                              <div className="rkb-api-field">
                                <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

                                音频的 URL 或Base64 Data URL。传入本地文件请参见：[输入 Base64 编码的本地文件](/zh/model-studio/qwen-omni#c516d1e824x03)。
                              </div>

                              <div className="rkb-api-field">
                                <div className="rkb-api-field-head"><code>format</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

                                输入音频的格式，如`mp3`、`wav`等。
                              </div>
                            </Accordion>
                          </div>
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>video\_url</code><span className="rkb-api-type">object</span></div>

                          输入的视频文件信息。当`type`为`video_url`时是必选参数。

                          <div className="rkb-api-children">
                            <Accordion title="属性">
                              <div className="rkb-api-field">
                                <div className="rkb-api-field-head"><code>url</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

                                视频文件的公网 URL 或 Base64 Data URL。输入本地视频文件请参见[输入 Base64 编码的本地文件](/zh/model-studio/qwen-omni#c516d1e824x03)。
                              </div>
                            </Accordion>
                          </div>
                        </div>
                      </Accordion>
                    </div>
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

                    用户消息的角色，固定为`user`。
                  </div>
                </Accordion>
              </div>
            </div>
          </Accordion>
        </div>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>stream</code><span className="rkb-api-type">boolean</span><span className="rkb-api-required">（必选）</span></div>

        默认值为 `false`

        是否以流式方式输出回复。模型仅支持流式输出方式调用，仅可设为`true`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>stream\_options</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

        流式输出的配置项，仅在 `stream` 为 `true` 时生效。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>include\_usage</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">（可选）</span></div>

              默认值为 `false`

              是否在<strong>最后一个数据块</strong>包含Token消耗信息。

              可选值：

              - `true`：包含；
              - `false`：不包含。
            </div>
          </Accordion>
        </div>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>modalities</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">（可选）</span></div>

        默认值为`["text"]`

        输出数据的模态。可选值：

        - `["text","audio"]`：输出文本与音频；
        - `["text"]`：仅输出文本。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>audio</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

        输出音频的音色与格式。`modalities`参数需为`["text","audio"]`。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

              输出音频的音色。请参见[支持的音色](/zh/model-studio/qwen3-livetranslate-flash#0a5bde7593gdk)。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>format</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

              输出音频的格式，仅支持设定为`wav`。
            </div>
          </Accordion>
        </div>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>max\_tokens</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">（可选）</span></div>

        用于限制模型输出的最大 Token 数。若生成内容超过此值，响应将被截断。

        默认值与最大值均为模型的最大输出长度，请参见[模型选型](/zh/model-studio/machine-translation#154957e783dxk)。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>seed</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">（可选）</span></div>

        随机数种子。用于确保在相同输入和参数下生成结果可复现。若调用时传入相同的 `seed` 且其他参数不变，模型将尽可能返回相同结果。

        取值范围：`[0,2 31 −1]`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>speech\_rate</code><span className="rkb-api-type">float</span><span className="rkb-api-optional">（可选）</span></div>

        默认值为1.0

        控制输出音频的语速。1.0为正常语速，小于1.0为慢速，大于1.0为快速。

        取值范围：\[0.5, 2.0]。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>temperature</code><span className="rkb-api-type">float</span><span className="rkb-api-optional">（可选）</span></div>

        默认值为0.000001

        采样温度，控制模型生成内容的多样性。temperature越高，生成的内容更多样，反之更确定。

        取值范围： \[0, 2)

        为了翻译的准确性，不建议修改该值。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>top\_p</code><span className="rkb-api-type">float</span><span className="rkb-api-optional">（可选）</span></div>

        默认值为0.8

        核采样的概率阈值，控制模型生成内容的多样性。

        top\_p越高，生成的内容更多样。反之更确定。

        取值范围：（0,1.0]

        为了翻译的准确性，不建议修改该值。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>presence\_penalty</code><span className="rkb-api-type">float</span><span className="rkb-api-optional">（可选）</span></div>

        默认值为0

        控制模型生成文本时的内容重复度。

        取值范围：\[-2.0, 2.0]。正值降低重复度，负值增加重复度。为了翻译的准确性，不建议修改该值。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>top\_k</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">（可选）</span></div>

        默认值为1

        生成过程中采样候选集的大小。例如，取值为50时，仅将单次生成中得分最高的50个Token组成随机采样的候选集。取值越大，生成的随机性越高；取值越小，生成的确定性越高。取值为None或当top\_k大于100时，表示不启用top\_k策略，此时仅有top\_p策略生效。

        取值需要大于或等于0。为了翻译的准确性，不建议修改该值。

        该参数非OpenAI标准参数。通过 Python SDK调用时，请放入 <strong>extra\_body</strong> 对象中，配置方式为：`extra_body={"top_k": xxx}`；通过 Node.js SDK 或 HTTP 方式调用时，请作为顶层参数传递。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>repetition\_penalty</code><span className="rkb-api-type">float</span><span className="rkb-api-optional">（可选）</span></div>

        默认值为1.05

        模型生成时连续序列中的重复度。提高repetition\_penalty时可以降低模型生成的重复度，1.0表示不做惩罚。取值大于0即可。为了翻译的准确性，不建议修改该值。

        该参数非OpenAI标准参数。通过 Python SDK调用时，请放入 <strong>extra\_body</strong> 对象中，配置方式为：`extra_body={"repetition_penalty": xxx}`；通过 Node.js SDK 或 HTTP 方式调用时，请作为顶层参数传递。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>translation\_options</code><span className="rkb-api-type">object</span><span className="rkb-api-required">（必选）</span></div>

        需配置的翻译参数。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>source\_lang</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

              源语言的英文全称，请参见[支持的语种](/zh/model-studio/qwen3-livetranslate-flash#4ffd192226f0s)。若不设置，模型会自动识别输入的语种。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>target\_lang</code><span className="rkb-api-type">string</span><span className="rkb-api-required">（必选）</span></div>

              目标语言的英文全称，请参见[支持的语种](/zh/model-studio/qwen3-livetranslate-flash#4ffd192226f0s)。
            </div>
          </Accordion>
        </div>

        该参数非OpenAI标准参数。通过 Python SDK调用时，请放入 <strong>extra\_body</strong> 对象中，配置方式为：`extra_body={"translation_options": xxx}`；通过 Node.js SDK 或 HTTP 方式调用时，请作为顶层参数传递。
      </div>
    </div>

    <div className="rkb-api-examples">
      <CodeGroup dropdown>
        ```python expandable
        import os
        from openai import OpenAI

        client = OpenAI(
            # 新加坡和北京地域的API Key不同。获取API Key：https://help.aliyun.com/zh/model-studio/get-api-key
            # 若没有配置环境变量，请用阿里云百炼API Key将下行替换为：api_key="sk-xxx",
            api_key=os.getenv("DASHSCOPE_API_KEY"),
            # 使用请求地址所选地域和业务空间的 API Key。
            base_url="https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1",
        )

        # ----------------音频输入 ----------------
        messages = [
            {
                "role": "user",
                "content": [
                    {
                        "type": "input_audio",
                        "input_audio": {
                            "data": "https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20250211/tixcef/cherry.wav",
                            "format": "wav",
                        },
                    }
                ],
            }
        ]

        # ----------------视频输入(需取消注释)----------------
        # messages = [
        #     {
        #         "role": "user",
        #         "content": [
        #             {
        #                 "type": "video_url",
        #                 "video_url": {
        #                     "url": "https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20241115/cqqkru/1.mp4"
        #                 },
        #             }
        #         ],
        #     },
        # ]

        completion = client.chat.completions.create(
            model="qwen3-livetranslate-flash",
            messages=messages,
            modalities=["text", "audio"],
            audio={"voice": "Cherry", "format": "wav"},
            stream=True,
            stream_options={"include_usage": True},
            extra_body={"translation_options": {"source_lang": "zh", "target_lang": "en"}},
        )

        for chunk in completion:
            print(chunk)
        ```

        ```javascript expandable
        import OpenAI from "openai";

        const client = new OpenAI({
            // 若没有配置环境变量，请用阿里云百炼API Key将下行替换为：apiKey: "sk-xxx",
            // 新加坡和北京地域的API Key不同。获取API Key：https://help.aliyun.com/zh/model-studio/get-api-key
            apiKey: process.env.DASHSCOPE_API_KEY,
            // 使用请求地址所选地域和业务空间的 API Key。
            baseURL: "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1",
        });

        // ---------------- 音频输入 ----------------
        const messages = [
            {
                role: "user",
                content: [
                    {
                        type: "input_audio",
                        input_audio: {
                            data: "https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20250211/tixcef/cherry.wav",
                            format: "wav",
                        },
                    },
                ],
            },
        ];

        // ---------------- 视频输入(需取消注释) ----------------
        // const messages = [
        //     {
        //         role: "user",
        //         content: [
        //             {
        //                 type: "video_url",
        //                 video_url: {
        //                     url: "https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20241115/cqqkru/1.mp4",
        //                 },
        //             },
        //         ],
        //     },
        // ];

        async function main() {
            const completion = await client.chat.completions.create({
                model: "qwen3-livetranslate-flash",
                messages: messages,
                modalities: ["text", "audio"],
                audio: { voice: "Cherry", format: "wav" },
                stream: true,
                stream_options: { include_usage: true },
                translation_options: { source_lang: "zh", target_lang: "en" },
            });

            for await (const chunk of completion) {
                console.log(JSON.stringify(chunk));
            }
        }

        main();
        ```

        ```bash expandable
        # ======= 重要提示 =======
        # 新加坡和北京地域的API Key不同。获取API Key：https://help.aliyun.com/zh/model-studio/get-api-key
        # 使用请求地址所选地域和业务空间的 API Key。
        # === 执行时请删除该注释 ===
        curl -X POST https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1/chat/completions \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
        -H "Content-Type: application/json" \
        -d '{
            "model": "qwen3-livetranslate-flash",
            "messages": [
                {
                    "role": "user",
                    "content": [
                        {
                            "type": "input_audio",
                            "input_audio": {
                                "data": "https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20250211/tixcef/cherry.wav",
                                "format": "wav"
                            }
                        }
                    ]
                }
            ],
            "modalities": ["text", "audio"],
            "audio": {
                "voice": "Cherry",
                "format": "wav"
            },
            "stream": true,
            "stream_options": {
                "include_usage": true
            },
            "translation_options": {
                "source_lang": "zh",
                "target_lang": "en"
            }
        }'
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ### chat响应chunk对象（流式输出） <span id="d48fc149a0w4n" />

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

        本次调用的唯一标识符。每个chunk对象有相同的 id。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>choices</code><span className="rkb-api-type">array</span></div>

        模型生成内容的数组。若设置`include_usage`参数为`true`，则`choices`在最后一个chunk中为空数组。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>delta</code><span className="rkb-api-type">object</span></div>

              请求的增量对象。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">string</span></div>

                    增量消息内容。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>reasoning\_content</code><span className="rkb-api-type">string</span></div>

                    该值固定为`null`。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>function\_call</code><span className="rkb-api-type">object</span></div>

                    该值固定为`null`。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>audio</code><span className="rkb-api-type">object</span></div>

                    输出的音频信息。

                    <div className="rkb-api-children">
                      <Accordion title="属性">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">string</span></div>

                          增量的 Base64 音频编码数据。
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>expires\_at</code><span className="rkb-api-type">integer</span></div>

                          创建请求时的时间戳。
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

                          输出音频的唯一标识符。
                        </div>
                      </Accordion>
                    </div>
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>refusal</code><span className="rkb-api-type">object</span></div>

                    该参数当前固定为`null`。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span></div>

                    增量消息对象的角色，只在第一个chunk中有值。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>tool\_calls</code><span className="rkb-api-type">array</span></div>

                    该值固定为`null`。
                  </div>
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>finish\_reason</code><span className="rkb-api-type">string</span></div>

              模型停止生成的原因。有以下情况：

              - 自然停止输出时为`stop`；
              - 生成未结束时为`null`；
              - 生成长度过长而结束为`length`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>index</code><span className="rkb-api-type">integer</span></div>

              当前响应在`choices`数组中的索引，固定为0。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>logprobs</code><span className="rkb-api-type">object</span></div>

              该值固定为`null`。
            </div>
          </Accordion>
        </div>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>created</code><span className="rkb-api-type">integer</span></div>

        本次请求被创建时的时间戳。每个chunk有相同的时间戳。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span></div>

        本次请求使用的模型。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

        始终为`chat.completion.chunk`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>service\_tier</code><span className="rkb-api-type">string</span></div>

        该值固定为`null`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>system\_fingerprint</code><span className="rkb-api-type">string</span></div>

        该值固定为`null`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object</span></div>

        本次请求消耗的Token。只在`include_usage`为`true`时，在最后一个chunk显示。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>completion\_tokens</code><span className="rkb-api-type">integer</span></div>

              模型输出的 Token 数。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>prompt\_tokens</code><span className="rkb-api-type">integer</span></div>

              输入 Token 数。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>total\_tokens</code><span className="rkb-api-type">integer</span></div>

              总 Token 数，为`prompt_tokens`与`completion_tokens`的总和。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>completion\_tokens\_details</code><span className="rkb-api-type">object</span></div>

              输出 Token 的详细信息。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>audio\_tokens</code><span className="rkb-api-type">integer</span></div>

                    输出的音频 Token 数。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>reasoning\_tokens</code><span className="rkb-api-type">integer</span></div>

                    该值固定为`null`。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>text\_tokens</code><span className="rkb-api-type">integer</span></div>

                    输出文本 Token 数。
                  </div>
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>prompt\_tokens\_details</code><span className="rkb-api-type">object</span></div>

              输入 Token的细粒度分类。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>audio\_tokens</code><span className="rkb-api-type">integer</span></div>

                    输入音频的 Token 数。

                    > 视频文件中的音频 Token 数通过本参数返回。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>text\_tokens</code><span className="rkb-api-type">integer</span></div>

                    输入文本的 Token 数。该值固定为0。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>video\_tokens</code><span className="rkb-api-type">integer</span></div>

                    输入视频的 Token 数。
                  </div>
                </Accordion>
              </div>
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      <CodeGroup>
        ```json 文本输出chunk
        {
          "id": "chatcmpl-c22a54b8-40cc-4a1d-988b-f84cdf86868f",
          "choices": [
            {
              "delta": {
                "content": " of",
                "function_call": null,
                "refusal": null,
                "role": null,
                "tool_calls": null
              },
              "finish_reason": null,
              "index": 0,
              "logprobs": null
            }
          ],
          "created": 1764755440,
          "model": "qwen3-livetranslate-flash",
          "object": "chat.completion.chunk",
          "service_tier": null,
          "system_fingerprint": null,
          "usage": null
        }
        ```

        ```json 音频输出chunk expandable
        {
          "id": "chatcmpl-c22a54b8-40cc-4a1d-988b-f84cdf86868f",
          "choices": [
            {
              "delta": {
                "content": null,
                "function_call": null,
                "refusal": null,
                "role": null,
                "tool_calls": null,
                "audio": {
                  "data": "///+//7////+////////////AAAAAAAAAAABA......",
                  "expires_at": 1764755440,
                  "id": "audio_c22a54b8-40cc-4a1d-988b-f84cdf86868f"
                }
              },
              "finish_reason": null,
              "index": 0,
              "logprobs": null
            }
          ],
          "created": 1764755440,
          "model": "qwen3-livetranslate-flash",
          "object": "chat.completion.chunk",
          "service_tier": null,
          "system_fingerprint": null,
          "usage": null
        }
        ```

        ```json Token 消耗chunk expandable
        {
          "id": "chatcmpl-c22a54b8-40cc-4a1d-988b-f84cdf86868f",
          "choices": [],
          "created": 1764755440,
          "model": "qwen3-livetranslate-flash",
          "object": "chat.completion.chunk",
          "service_tier": null,
          "system_fingerprint": null,
          "usage": {
            "completion_tokens": 242,
            "prompt_tokens": 415,
            "total_tokens": 657,
            "completion_tokens_details": {
              "accepted_prediction_tokens": null,
              "audio_tokens": 191,
              "reasoning_tokens": null,
              "rejected_prediction_tokens": null,
              "text_tokens": 51
            },
            "prompt_tokens_details": {
              "audio_tokens": 415,
              "cached_tokens": null,
              "text_tokens": 0
            }
          }
        }
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div dangerouslySetInnerHTML={{__html: "<img class=\"api-host-bootstrap\" src=\"data:image/png;base64,\" alt=\"\" width=\"1\" height=\"1\" onerror=\"this.onerror=null;&#10;const content=this.closest(&#x27;.icms-help-docs-content&#x27;);&#10;if(!content)return;&#10;if(window.modelStudioAPIHost)&#123;window.modelStudioAPIHost.schedule();&#125;&#10;else if(!document.getElementById(&#x27;model-studio-api-host-script&#x27;))&#123;&#10;const script=document.createElement(&#x27;script&#x27;);&#10;script.id=&#x27;model-studio-api-host-script&#x27;;&#10;const origin=location.hostname===&#x27;pre-help.aliyun.com&#x27;?&#x27;https://pre-sfm-cn-doc.alibaba-inc.com&#x27;:location.hostname===&#x27;help.aliyun.com&#x27;?&#x27;https://docs.bailian.console.aliyun.com&#x27;:location.origin;&#10;script.src=origin+&#x27;/api-host.js?v=806f6085eea1&#x27;;&#10;script.onerror=()=>&#123;&#10;script.remove();&#10;if(content.querySelector(&#x27;.api-host-load-error&#x27;))return;&#10;const status=content.querySelector(&#x27;.workspace-id-save-status&#x27;)||document.createElement(&#x27;p&#x27;);&#10;status.classList.add(&#x27;api-host-load-error&#x27;);&#10;status.setAttribute(&#x27;role&#x27;,&#x27;status&#x27;);&#10;status.textContent="业务空间 ID 编辑未加载，请刷新页面重试。";&#10;if(!status.isConnected)content.prepend(status);&#10;&#125;;&#10;document.head.append(script);&#10;&#125;\">"}} />
