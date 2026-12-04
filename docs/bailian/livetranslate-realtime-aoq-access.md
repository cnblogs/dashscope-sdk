> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-LiveTranslate-Realtime AOQ 接入

> Qwen-LiveTranslate-Realtime AOQ 接入

<style>/\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   font-size: 14px;   line-height: 1.75;   color: inherit; } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start;   scrollbar-gutter: stable;   overscroll-behavior: contain; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } .rkb-api .rkb-api-examples pre \{ max-height: none; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } .rkb-api .rkb-api-examples \[data-component-part="code-block-root"] \{   height: auto !important;   max-height: none !important; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);     max-height: calc(100vh - var(--rkb-api-top) - 24px);     max-height: calc(100dvh - var(--rkb-api-top) - 24px);     overflow: auto;   } } @media (max-height: 500px) \{   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } } @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } }</style>

<style>/\* API Host: shared base styles, synchronized into pilot MDX pages. \*/ .api-host-bootstrap \{   display: none !important; }  .workspace-id-token \{   --workspace-id-color: #5d32bd;   display: inline-flex;   gap: 2px;   vertical-align: baseline; }  .dark .workspace-id-token, \[data-theme="dark"] .workspace-id-token \{   --workspace-id-color: #c3a7ff; }  .workspace-id-pencil \{   display: inline-grid;   place-items: center;   align-self: start;   flex: none;   width: 17px;   height: 20px;   padding: 0;   border: 0;   border-radius: 3px;   background: transparent;   color: var(--workspace-id-color);   cursor: pointer; }  .workspace-id-pencil:hover \{   background: color-mix(in srgb, var(--workspace-id-color) 10%, transparent); }  .workspace-id-pencil svg \{   width: 12px;   height: 12px;   fill: none;   stroke: currentColor;   stroke-width: 1.8;   stroke-linecap: round;   stroke-linejoin: round; }  .workspace-id-editor \{   min-width: 1ch;   display: block;   max-width: 100%;   color: var(--workspace-id-color);   font-style: italic;   font-weight: 650;   cursor: text;   text-decoration: underline dotted;   text-underline-offset: .2em;   overflow-wrap: anywhere; }  .workspace-id-editor:is(:empty, :has(> br:only-child)) \{   min-width: 8ch;   min-height: 1em;   border-bottom: 1px dotted currentColor; }  .workspace-id-token\[data-save-error] .workspace-id-editor \{   text-decoration-color: #b56a00; }  .workspace-id-editor:focus \{   font-style: normal;   outline: none;   background: color-mix(in srgb, var(--workspace-id-color) 10%, transparent);   border-radius: 3px;   text-decoration-style: solid; }  .api-host-help-popover \{   position: fixed;   inset: auto;   width: max-content;   max-width: calc(100vw - 24px);   margin: 0;   padding: 8px 12px;   border: 1px solid #dfe3eb;   border-radius: 8px;   background: #fff;   color: #242933;   box-shadow: 0 6px 24px rgb(0 0 0 / .12);   font-family: inherit;   font-size: 13px;   line-height: 1.6;   white-space: normal; }  .api-host-help-popover a \{   color: inherit;   text-decoration: underline;   text-underline-offset: 3px; }  html.dark .api-host-help-popover \{   border-color: #343840;   background: #16181d;   color: #e5e7eb; }  /\* Workspace ID reference endpoints. \*/ .api-host-region-fallback\[hidden] \{   display: none !important; }  .api-host-copy-control \{   align-items: center;   justify-content: center;   flex: none;   padding: 4px;   border: 0;   background: transparent;   color: var(--rkb-api-muted);   cursor: pointer; }  .api-host-copy-control:hover \{   background: var(--api-host-canvas);   color: var(--rkb-api-accent); }  .api-host-copy-control:focus-visible \{   outline: 1px solid var(--api-host-accent);   outline-offset: 1px; }  .workspace-id-copy-glyph \{   width: 16px;   height: 16px;   fill: none;   stroke: currentColor;   stroke-width: 1.5;   stroke-linecap: round;   stroke-linejoin: round;   pointer-events: none; }  .workspace-id-copy-feedback \{   position: relative; }  .workspace-id-copy-feedback:has(> \[data-copy-state]) \{   z-index: 11; }  .workspace-id-copy-feedback:has(> \[data-copy-state]) > \[aria-hidden="true"] \{   visibility: hidden; }  .workspace-id-copy-button > .workspace-id-copy-check, .workspace-id-copy-button\[data-copy-state="copied"] > :not(.workspace-id-copy-check) \{   display: none; }  .workspace-id-copy-button\[data-copy-state="copied"] > .workspace-id-copy-check \{   display: block;   width: 16px;   height: 16px;   fill: none;   stroke: currentColor;   stroke-width: 2;   stroke-linecap: round;   stroke-linejoin: round; }  .workspace-id-copy-status \{   position: absolute;   inset-block-start: 100%;   inset-inline-end: 0;   pointer-events: none; }  .workspace-id-copy-status:empty \{   width: 1px;   height: 1px;   overflow: hidden;   clip-path: inset(50%); }  .workspace-id-copy-status:not(:empty) \{   width: max-content;   max-width: min(210px, 65vw);   padding: 3px 7px;   border: 1px solid var(--rkb-api-border);   border-radius: 5px;   background: var(--adoc-color-bg, Canvas);   color: var(--adoc-color-text-primary, CanvasText);   font-size: 12px;   font-weight: 500;   line-height: 1.5; }  .workspace-id-pilot, .workspace-id-reference \{   --api-host-accent: var(--rkb-api-accent);   --api-host-canvas: color-mix(in srgb, currentColor 8%, transparent); }  .workspace-id-reference \{   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   container: rkb-api / inline-size;   margin-block: 16px; }  .workspace-id-reference .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650; }  .dark .workspace-id-pilot, \[data-theme="dark"] .workspace-id-pilot, .dark .workspace-id-reference, \[data-theme="dark"] .workspace-id-reference \{   color-scheme: dark; }  .workspace-id-pilot .rkb-api-fields > h2:not(:first-child) \{   margin-top: 32px; }  .workspace-id-endpoint \{   margin-block-end: 20px;   border: 1px solid var(--pt-color-line-200, var(--rkb-api-border));   border-radius: var(--pt-radius-lg, 12px);   background: var(--pt-color-neutral-50, var(--adoc-color-bg, Canvas)); }  .workspace-id-endpoint-toolbar \{   display: flex;   align-items: center;   gap: 6px;   min-width: 0;   padding: 5px 10px 5px 12px; }  .workspace-id-select-control \{   display: inline-grid;   align-items: center;   min-width: 0;   color: var(--rkb-api-muted); }  .workspace-id-region-control \{   margin-inline-start: auto; }  .workspace-id-select-control > \* \{   grid-area: 1 / 1; }  .workspace-id-select-control > select \{   appearance: none;   field-sizing: content;   min-width: 0;   min-height: 30px;   padding: 0 26px 0 10px;   border: 0;   border-radius: 6px;   background: transparent;   color: inherit;   font: inherit;   font-size: 12px;   font-weight: 500;   cursor: pointer; }  .workspace-id-select-control > svg \{   width: 14px;   height: 14px;   margin-inline-end: 7px;   justify-self: end;   fill: none;   stroke: currentColor;   stroke-width: 2;   stroke-linecap: round;   stroke-linejoin: round;   pointer-events: none; }  .workspace-id-select-control:hover \{   color: var(--rkb-api-accent); }  .workspace-id-select-control > select:hover \{   background: var(--api-host-canvas); }  .workspace-id-select-control > select:focus-visible \{   outline: 1px solid var(--rkb-api-accent);   outline-offset: 1px; }  .workspace-id-select-control > select\[data-pointer-focus]:focus \{   outline: none;   box-shadow: none; }  .workspace-id-endpoint .api-host-copy-control \{   display: inline-grid;   place-items: center;   width: 30px;   height: 30px;   margin: 0;   border-radius: 6px; }  @container rkb-api (max-width: 360px) \{   .workspace-id-endpoint-toolbar \{     gap: 4px;     padding-inline: 8px;   }    .workspace-id-region-control select \{     padding-inline: 4px 22px;   }    .workspace-id-region-control > svg \{     margin-inline-end: 4px;   }    .workspace-id-endpoint .api-host-copy-control \{     width: 28px;   } }  @container rkb-api (max-width: 335px) \{   .workspace-id-endpoint-toolbar \{     display: grid;     grid-template-columns: minmax(0, 1fr) auto;   }    .workspace-id-endpoint-title \{     grid-column: 1 / -1;   }    .workspace-id-region-control \{     margin-inline-start: 0;   } }  .workspace-id-endpoint-address \{   display: flex;   align-items: baseline;   gap: 6px;   margin: 0 8px 8px;   padding: 8px;   border-radius: 8px;   background: var(--rkb-api-surface); }  .rkb-api .workspace-id-endpoint .workspace-id-endpoint-address > code \{   display: block;   min-width: 0;   flex: 1;   padding: 0;   background-color: transparent;   font-family: ui-monospace, SFMono-Regular, Consolas, monospace;   font-size: 12px;   line-height: 1.7;   white-space: normal;   overflow-wrap: anywhere; }  .workspace-id-endpoint-address .workspace-id-token \{   max-width: 100%; }  .workspace-id-pilot .rkb-api-examples > .tabs > .tabs-header > ul \{   column-gap: 12px; }  .workspace-id-pilot .rkb-api-examples > .tabbed-content-box > .tab-box > .tab-item-container \{   display: flex;   flex: 1;   max-width: none;   overflow-x: auto;   overflow-y: hidden;   scrollbar-width: thin; }  .workspace-id-pilot .rkb-api-examples > .tabbed-content-box > .tab-box .tab-item \{   flex: none;   padding-inline: 6px !important; }  .workspace-id-pilot .rkb-api-examples > .tabbed-content-box > .tab-box > .tab-box-button \{   display: none; }  .workspace-id-save-status:not(:empty) \{   color: var(--rkb-api-muted);   font-size: 13px; }  .workspace-id-pilot .workspace-id-save-status:empty \{   margin: 0; }  .workspace-id-pilot .workspace-id-request :is(.code-group, .code-block, .help-code-block) \{   min-width: 0; }  .workspace-id-pilot .workspace-id-authorization \{   padding-block: 6px 14px;   margin-block-end: 12px; }  .workspace-id-endpoint-title \{   color: var(--rkb-api-muted);   font-size: 12px;   font-weight: 500;   white-space: nowrap; }</style>

<style>.rkb-api .rkb-api-children \{ margin-left: 0; padding-left: 0; border-left: 0; } @container rkb-api (max-width: 719px) \{   .rkb-api details > div \{ margin-left: 8px; margin-right: 8px; }   .rkb-api details > summary \{ padding-left: 8px; padding-right: 8px; } }</style>

<span id="conn-aoq-title" />

AOQ 将媒体与模型事件分轨传输。SDK 负责媒体采集、编解码、传输和播放；应用通过 Data 轨发送模型事件并处理回复。本页使用 Qwen-LiveTranslate-Realtime 的媒体方向和事件协议。

## 适用范围

本文面向 Qwen-LiveTranslate-Realtime 系列，模型清单参见[实时音视频翻译](/zh/model-studio/qwen3-5-livetranslate-flash-realtime#8f2355abeb4ei)。本页示例使用 `qwen3.8-livetranslate-flash-realtime`。`qwen3.5-livetranslate-flash-realtime` 的配置和事件字段不同，详见[客户端事件](/zh/model-studio/live-translator-client-events)。

- 使用所选地域和业务空间对应的 [API Key](/zh/model-studio/get-api-key) 与 [API Host](https://bailian.console.aliyun.com/cn-beijing/settings/workspace)（不含协议和路径）。

- 北京域名：`{WorkspaceId}.cn-beijing.maas.aliyuncs.com`；新加坡域名：`{WorkspaceId}.ap-southeast-1.maas.aliyuncs.com`。

- API Key 只保存在服务端，不放入浏览器或移动端应用。

- 使用麦克风采集音频时，按平台要求申请麦克风权限。

- 从 [SDK 下载](/zh/model-studio/realtime-sdk-download#sdkdl-h2-aoq)获取对应平台的 SDK。

## 鉴权与连接凭证 <span id="authentication" />

<Note>
  如需了解完整的鉴权流程，请参见[建连鉴权详解](/zh/model-studio/realtime-api-overview#tkauth-auth-detail-title)。
</Note>

由业务 AppServer 发起以下请求。请先[配置 API Key 到环境变量](/zh/model-studio/get-api-key#20b17d4430qvt)。`clientIp` 选填，不填时使用请求网关的 IP。

<div className="rkb-api workspace-id-reference">
  <div className="api-host-regions">
    <div className="api-host-region-fallback">
      <div className="rkb-api-endpoint" role="group" aria-label="华北2（北京）"><span className="rkb-api-method">POST</span><code><span>https</span>://WorkspaceId.cn-beijing.maas.aliyuncs.com/api/v1/webrtc/realtime?model=qwen3.8-livetranslate-flash-realtime</code></div>
      <div className="rkb-api-endpoint" role="group" aria-label="新加坡"><span className="rkb-api-method">POST</span><code><span>https</span>://WorkspaceId.ap-southeast-1.maas.aliyuncs.com/api/v1/webrtc/realtime?model=qwen3.8-livetranslate-flash-realtime</code></div>
    </div>
  </div>

  <p className="workspace-id-save-status" />
</div>

#### 参数说明 <span id="tkauth-aoq-request-fields-title" />

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>endpoint</code></div>

        <div className="rkb-api-meta">根据业务情况选择接入域名</div>

        <p>指定对应的接入域名，详情请参见<a href="/zh/model-studio/regions">选择地域、服务部署范围和接入域名</a>。如果使用<a href="/zh/model-studio/token-plan-overview">Token Plan</a>，接入域名中的 <code>WorkspaceId</code> 固定为 <code>token-plan</code>。</p>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>Content-Type</code></div>

        <div className="rkb-api-meta"><code>application/json</code></div>

        <p>指定消息类型</p>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>Authorization</code></div>

        <div className="rkb-api-meta"><code>Bearer \<YOUR\_API\_KEY></code></div>

        <p>填写API Key</p>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>x-dashscope-rtc-transport</code></div>

        <div className="rkb-api-meta"><code>moq</code></div>

        <p>指定使用 AOQ 协议</p>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>clientIp</code></div>

        <div className="rkb-api-meta">客户端真实公网 IP</div>

        <p>选填。不填写时，默认使用请求百炼网关的 IP；填写后以 clientIp 为准。服务 会根据客户端 IP 分配最佳的 Relay 接入点</p>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```bash
      export ENDPOINT="{WorkspaceId}.cn-beijing.maas.aliyuncs.com"
      curl -X POST \
        "https://${ENDPOINT}/api/v1/webrtc/realtime?model=qwen3.8-livetranslate-flash-realtime" \
        -H "Authorization: Bearer ${DASHSCOPE_API_KEY}" \
        -H "Content-Type: application/json" \
        -H "x-dashscope-rtc-transport: moq" \
        -d '{}'
      ```

      如需指定客户端公网 IP，将请求体中的 `-d '{}'` 替换为 `-d '{"clientIp":"<客户端公网 IP>"}'`。
    </div>
  </div>
</div>

#### 响应参数说明 <span id="tkauth-aoq-response-fields-title" />

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>sid</code></div>

        <p>会话唯一标识</p>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>aoqTokenForClient</code></div>

        <p>客户端连接令牌，传给 SDK 的 token 字段</p>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>clientRelayEndpoints</code></div>

        Relay 接入点数组。响应示例中的数组元素包含以下字段：

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>endpoint</code></div>

              Relay 接入点地址。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>port</code></div>

              Relay 接入点端口。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>route\_index</code></div>

              下方 iOS 示例在该字段缺省时使用数组下标。
            </div>
          </Accordion>
        </div>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>clientRelayCertFingerprint</code></div>

        <p>Relay TLS 证书指纹</p>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>sidExpiresInSecs</code></div>

        <p>临时建连 Token 的有效期（秒）。仅当请求设置 <code>tokenExpiresInSecs</code> 时返回，值与请求一致；未设置时不返回。</p>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>extraInfo</code></div>

        附加信息。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>workspaceIdHash</code></div>

              工作区 ID 哈希。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      #### 响应示例 <span id="tkauth-aoq-response-title" />

      ```json
      {
          "sid": "1d06b55683db49bba67a407902f62d02:1782706970:69aecdc5...",
          "aoqTokenForClient": "ecc1a46015d5496ca4ff7a48281eb739",
          "clientRelayEndpoints": [{"endpoint": "121.199.XX.XX", "port": 8443, "route_index": 0}],
          "clientRelayCertFingerprint": "sha256/99843495...",
          "extraInfo": {"workspaceIdHash": "2021b6f98cea4cff"}
      }
      ```
    </div>
  </div>
</div>

#### AOQ Client SDK 连接示例 <span id="tkauth-aoq-sdk-title" />

<Note>
  `clientIp` 为请求体中的选填字段。不填写时，默认使用请求百炼网关的 IP 作为客户端 IP；填写后则以指定的 clientIp 为准。建议由业务 AppServer 获取客户端真实 IP 后填入，以获得最佳的 Relay 接入点。
</Note>

<CodeGroup dropdown>
  ```swift iOS (Swift) expandable
  let resp = try JSONDecoder().decode(AllocateResponse.self, from: responseData)

  let config = AoqConnectConfig()
  config.token = resp.aoqTokenForClient
  config.sid = resp.sid
  config.certFingerprint = resp.clientRelayCertFingerprint
  config.relayEndpoints = resp.clientRelayEndpoints.enumerated().map { index, item in
      let ep = AoqRelayEndpoint()
      // route_index 缺省时按数组下标兜底
      ep.routeIndex = item.routeIndex ?? index
      ep.endpoint = item.endpoint
      ep.port = item.port
      return ep
  }
  config.workspaceIdHash = resp.extraInfo?.workspaceIdHash ?? ""

  let audioTrack = AoqTrackParam()
  audioTrack.trackType = .audio
  let dataTrack = AoqTrackParam()
  dataTrack.trackType = .data
  config.publishTracks = [audioTrack, dataTrack]
  config.subscribeTracks = [audioTrack, dataTrack]

  engine.connect(config)
  ```

  ```java Android (Java) height="500" expandable
  JSONObject obj = new JSONObject(responseText);
  AoqClientEngine.AoqConnectConfig cfg = new AoqClientEngine.AoqConnectConfig();
  cfg.token = obj.optString("aoqTokenForClient", "");
  cfg.sid = obj.optString("sid", "");
  cfg.certFingerprint = obj.optString("clientRelayCertFingerprint", "");

  JSONArray arr = obj.optJSONArray("clientRelayEndpoints");
  if (arr != null) {
      for (int i = 0; i < arr.length(); i++) {
          JSONObject o = arr.optJSONObject(i);
          AoqClientEngine.AoqRelayEndpoint ep = new AoqClientEngine.AoqRelayEndpoint();
          // route_index 缺省时按数组下标兜底
          ep.routeIndex = o.has("route_index") ? o.optInt("route_index", i) : i;
          ep.endpoint = o.optString("endpoint", "");
          ep.port = o.optInt("port", 0);
          cfg.relayEndpoints.add(ep);
      }
  }

  JSONObject ext = obj.optJSONObject("extraInfo");
  cfg.workspaceIdHash = ext != null ? ext.optString("workspaceIdHash", "") : "";

  AoqClientEngine.AoqTrackParam audio = new AoqClientEngine.AoqTrackParam();
  audio.trackType = AoqClientEngine.AoqTrackType.AoqTrackTypeAudio;
  AoqClientEngine.AoqTrackParam data = new AoqClientEngine.AoqTrackParam();
  data.trackType = AoqClientEngine.AoqTrackType.AoqTrackTypeData;
  cfg.publishTracks.add(audio);
  cfg.publishTracks.add(data);
  cfg.subscribeTracks.add(audio);
  cfg.subscribeTracks.add(data);

  engine.connect(cfg);
  ```

  ```javascript OHOS (ArkTS) expandable
  const obj = JSON.parse(responseText) as Record<string, Object | undefined>;
  const cfg: AoqConnectConfig = {
      token: String(obj['aoqTokenForClient'] ?? ''),
      sid: String(obj['sid'] ?? ''),
      certFingerprint: String(obj['clientRelayCertFingerprint'] ?? ''),
      // route_index 缺省时按数组下标兜底
      relayEndpoints: (obj['clientRelayEndpoints'] as Array<any>).map((item, index) => ({
          routeIndex: Number(item['route_index'] ?? index),
          endpoint: String(item['endpoint'] ?? ''),
          port: Number(item['port'] ?? 0)
      })),
      workspaceIdHash: String((obj['extraInfo'] as any)?.['workspaceIdHash'] ?? ''),
      publishTracks: [
          { trackType: AoqTrackType.AoqTrackTypeAudio },
          { trackType: AoqTrackType.AoqTrackTypeData }
      ],
      subscribeTracks: [
          { trackType: AoqTrackType.AoqTrackTypeAudio },
          { trackType: AoqTrackType.AoqTrackTypeData }
      ]
  };
  engine.connect(cfg);
  ```
</CodeGroup>

## 整体流程 <span id="conn-aoq-seq-title" />

<Image src="https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/images/6a4b3c2d1e0f92fa.png" alt="AOQ 接入时序图" width={600} noZoom={false} />

1. 客户端通过业务 AppServer 获取连接凭证。
2. 创建 SDK 引擎并注册回调。
3. 配置媒体和 Data 轨道，关闭上行媒体发送。
4. 建立 AOQ 连接，等待连接成功。
5. 按模型协议完成配置，收到确认后开启所需媒体发送。
6. 完成交互后断开连接并释放资源。

<Note>
  - 媒体数据由 AOQ SDK 接管，负责采集、处理、发送、接收和播放；Data 数据需要调用方遵循目标模型的事件定义进行发送和接收。

  - 连接成功表示与模型的传输通道已建立，客户端应在模型初始化完成后再开启所需的上行媒体。对于本页示例型号 `qwen3.8-livetranslate-flash-realtime`，发送 `session.update` 后需等待 `session.updated`，再开启媒体发送。
</Note>

## 1. 获取连接凭证 <span id="conn-aoq-token-title" />

客户端向业务 AppServer 请求凭证。AppServer 使用本模型的 Realtime 建连地址，并携带 API Key 和 `x-dashscope-rtc-transport: moq` 请求网关。完整地址、请求和字段说明见 [Token 鉴权](#authentication)。

将响应映射到 `AoqConnectConfig`：

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "32%" }} />

    <col style={{ width: "68%" }} />
  </colgroup>

  <thead>
    <tr><th style={{ verticalAlign: "top" }}>网关响应</th><th style={{ verticalAlign: "top" }}>SDK 配置</th></tr>
  </thead>

  <tbody>
    <tr><td style={{ verticalAlign: "top" }}><code>aoqTokenForClient</code></td><td style={{ verticalAlign: "top" }}><code>token</code></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><code>sid</code></td><td style={{ verticalAlign: "top" }}><code>sid</code></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><code>clientRelayCertFingerprint</code></td><td style={{ verticalAlign: "top" }}><code>certFingerprint</code></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><code>clientRelayEndpoints</code></td><td style={{ verticalAlign: "top" }}><code>relayEndpoints</code>，按结构转换各接入点</td></tr>
    <tr><td style={{ verticalAlign: "top" }}><code>extraInfo</code> 中的 <code>workspaceIdHash</code></td><td style={{ verticalAlign: "top" }}><code>workspaceIdHash</code></td></tr>
  </tbody>
</table>

新建连接时获取新的连接凭证。同一连接内能否复用会话或启动下一轮任务，由目标模型协议决定。

## 2. 初始化 SDK 并注册回调 <span id="conn-aoq-create-title" />

创建引擎并注册连接状态、Data 消息和错误回调。以 iOS Swift 为例：

```swift
let createConfig = AoqCreateConfig()
createConfig.workDir = workDir
createConfig.enableDumpAudio = false
engine = AoqClientEngine.createEngine(createConfig, delegate: self)
```

实现 `AoqEngineDelegate`，在 `onConnectionStatusChange` 中维护连接状态，在 `onDataMsg` 中解析目标模型事件，在 `onError` 中处理 SDK 错误。模型返回的错误事件也需要在 Data 消息处理逻辑中单独处理。SDK 接口及错误说明请参见 [各平台 SDK](/zh/model-studio/realtime-api-aoq-sdk-desc)和[功能参考](/zh/model-studio/realtime-api-aoq-sdk-function)。

## 3. 配置 SDK

<span id="选择四个媒体方向" />

### 配置媒体方向 <span id="conn-aoq-audio-title" />

以下“推”和“拉”均以客户端为视角。按业务实际使用的输入、输出模态配置，不需要的方向不添加媒体轨道。

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "26%" }} />

    <col style={{ width: "37%" }} />

    <col style={{ width: "37%" }} />
  </colgroup>

  <thead>
    <tr><th style={{ verticalAlign: "top" }}>方向</th><th style={{ verticalAlign: "top" }}>配置内容</th><th style={{ verticalAlign: "top" }}>典型用途</th></tr>
  </thead>

  <tbody>
    <tr><td style={{ verticalAlign: "top" }}>推音频</td><td style={{ verticalAlign: "top" }}>发布 Audio 轨，设置音频编码器，配置内置或外部采集</td><td style={{ verticalAlign: "top" }}>语音翻译</td></tr>
    <tr><td style={{ verticalAlign: "top" }}>拉音频</td><td style={{ verticalAlign: "top" }}>订阅 Audio 轨，设置音频解码器，配置播放器或外部播放</td><td style={{ verticalAlign: "top" }}>译音播放</td></tr>
    <tr><td style={{ verticalAlign: "top" }}>推视频</td><td style={{ verticalAlign: "top" }}>按所选版本及场景支持范围配置 Video 轨、摄像头或外部视频输入</td><td style={{ verticalAlign: "top" }}>向支持视觉输入的模型发送画面</td></tr>
    <tr><td style={{ verticalAlign: "top" }}>拉视频</td><td style={{ verticalAlign: "top" }}>本模型不支持视频输出</td><td style={{ verticalAlign: "top" }}>不配置视频订阅</td></tr>
  </tbody>
</table>

Data 轨独立于媒体轨道：发布 Data 轨用于发送模型事件，订阅 Data 轨用于接收回复，文本译文通过 Data 轨返回。

### 本模型的媒体方向 <span id="conn-aoq-model-media-title" />

下表列出本模型的媒体方向。模型范围见[适用范围](#适用范围)，其他接入方式参见[Qwen-LiveTranslate-Realtime](/zh/model-studio/live-translator-api)。

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "30%" }} />

    <col style={{ width: "18%" }} />

    <col style={{ width: "18%" }} />

    <col style={{ width: "17%" }} />

    <col style={{ width: "17%" }} />
  </colgroup>

  <thead>
    <tr><th style={{ verticalAlign: "top" }}>模型/应用</th><th style={{ verticalAlign: "top" }}>推音频</th><th style={{ verticalAlign: "top" }}>拉音频</th><th style={{ verticalAlign: "top" }}>推视频</th><th style={{ verticalAlign: "top" }}>拉视频</th></tr>
  </thead>

  <tbody>
    <tr><td style={{ verticalAlign: "top" }}>Qwen-LiveTranslate-Realtime</td><td style={{ verticalAlign: "top" }}>语音输入时开启</td><td style={{ verticalAlign: "top" }}>需要语音译文时开启</td><td style={{ verticalAlign: "top" }}>按所选版本及场景配置</td><td style={{ verticalAlign: "top" }}>不支持开启</td></tr>
  </tbody>
</table>

### 配置媒体参数和轨道 <span id="conn-aoq-codec-title" />

音频上行和下行应分别配置：上行使用 `setAudioEncoderConfig`，下行使用 `setAudioDecoderConfig`。这些参数用于网络传输，网关会将音频转换为模型所需的格式。传输编码配置与模型事件中的音频格式参数应分别按 SDK 和目标模型的要求设置。

按方向启动 `startAudioCapture` 或 `startAudioPlayer`。自定义输入输出见下文高阶能力。

`publishTracks` 表示客户端发送的轨道，`subscribeTracks` 表示客户端接收的轨道：

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "26%" }} />

    <col style={{ width: "37%" }} />

    <col style={{ width: "37%" }} />
  </colgroup>

  <thead>
    <tr><th style={{ verticalAlign: "top" }}>场景</th><th style={{ verticalAlign: "top" }}><code>publishTracks</code></th><th style={{ verticalAlign: "top" }}><code>subscribeTracks</code></th></tr>
  </thead>

  <tbody>
    <tr><td style={{ verticalAlign: "top" }}>语音翻译</td><td style={{ verticalAlign: "top" }}>Audio、Data</td><td style={{ verticalAlign: "top" }}>Audio、Data</td></tr>
  </tbody>
</table>

在建连前关闭上行媒体发送，避免模型尚未就绪时收到输入：

```swift
engine.enableSendMediaStream(.audio, enable: false)
```

采集、发布轨道和允许发送是不同的操作。关闭发送不等于停止本地采集，也不影响 Data 轨事件收发。未添加的轨道不会因开启发送而自动创建。

## 4. 建立连接

将凭证与轨道配置填入 `AoqConnectConfig`，调用：

```swift
engine.connect(connectConfig)
```

等待 `onConnectionStatusChange` 返回 `.connected`，再进入模型初始化流程。`connect` 调用返回不等于连接成功。

## 5. 按模型协议交互并收发媒体 <span id="conn-aoq-session-title" />

### 发送和解析模型事件

客户端通过 Data 轨发送事件。以下为 iOS Swift 代码片段，其他接口详见 [iOS SDK 参考](/zh/model-studio/aoq-ios-sdk-reference)：

```swift
// eventJSON 由目标模型的客户端事件协议构造。
let msg = AoqDataMsg()
msg.data = eventJSON.data(using: .utf8)!
engine.send(msg)
```

在 `onDataMsg` 中解析回复。本模型通过 `type` 字段标识事件类型。完整字段、参数及结束条件应遵循目标模型文档。

### 就绪后开启所需媒体 <span id="conn-aoq-updated-title" />

满足当前模型、当前会话或任务的就绪条件后，仅开启已配置的上行方向。例如，需要语音输入时调用：

```swift
engine.enableSendMediaStream(.audio, enable: true)
```

音频通过 Audio 轨传输；模型事件和文本通过 Data 轨传输。不要使用 `input_audio_buffer.append` 重复发送音频。下行音频由已配置的播放器或外部播放逻辑处理。

## 6. 结束交互并释放资源 <span id="conn-aoq-disconnect-title" />

以下结束顺序适用于 `qwen3.8-livetranslate-flash-realtime` 的 AOQ 语音翻译：

1. 停止采集并关闭音频上行，不再发送输入，通过 Data 轨发送一次 `session.finish`。
2. 保持 AOQ 连接、Data 订阅和音频播放，继续接收尾句原文、译文和译音，等待 `session.finished`。
3. 如需完整播放译音，完成本地音频播放收尾后，再断开连接并释放资源。

`session.finish` 和 `session.finished` 的说明分别参见[客户端事件](/zh/model-studio/live-translator-client-events)和[服务端事件](/zh/model-studio/live-translator-server-events)。完整代码参见[实时语音翻译实践](/zh/model-studio/real-time-translation-using-aoq-access-qwen-livetranslate)。

完成上述收尾后，由客户端业务层调用 AOQ SDK 的断开连接和释放资源接口：

```swift
engine.disconnect()
AoqClientEngine.destroy()
```

异常断开后清理业务层就绪状态，按[连接状态管理](/zh/model-studio/aoq-connection-management)处理后续连接；重新建连后按模型协议重新初始化。

## Data 通道发送和接收事件

客户端通过 AOQ SDK 的 Data 轨发送和接收模型事件。连接时需要发布和订阅 Data 轨；发送时将模型事件序列化后放入 `AoqDataMsg`，并调用所用平台的 Data 发送接口；接收时在 `onDataMsg` 回调中解析消息。接口详见[各平台 SDK](/zh/model-studio/realtime-api-aoq-sdk-desc)。

发送事件的名称、字段、参数和调用时机遵循目标模型的**客户端事件定义**；收到消息后的解析方式、状态变更、结果和错误处理遵循该模型的**服务端事件定义**。初始化事件根据模型要求按需发送，后续文本和控制事件按照业务需要发送。

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "26%" }} />

    <col style={{ width: "37%" }} />

    <col style={{ width: "37%" }} />
  </colgroup>

  <thead>
    <tr><th style={{ verticalAlign: "top" }}>模型/应用</th><th style={{ verticalAlign: "top" }}>客户端事件定义（发送）</th><th style={{ verticalAlign: "top" }}>服务端事件定义（接收）</th></tr>
  </thead>

  <tbody>
    <tr><td style={{ verticalAlign: "top" }}>Qwen-LiveTranslate-Realtime</td><td style={{ verticalAlign: "top" }}><Link href="/zh/model-studio/live-translator-client-events">客户端事件</Link></td><td style={{ verticalAlign: "top" }}><Link href="/zh/model-studio/live-translator-server-events">服务端事件</Link></td></tr>
  </tbody>
</table>

模型事件的发送与接收还应遵循以下规则：

- 使用事件的 `type` 字段识别模型事件，关联标识按本模型事件参考处理。

- 模型要求的初始化确认、输入提交、响应取消和任务结束等操作，均在 Data 通道中按对应协议处理；它们属于模型交互语义，与断开传输连接是不同操作。

- 结束前按本模型事件说明完成输入提交和结果接收；需要完整播放时，处理完本地待播音频再释放连接。

- 媒体数据通过媒体轨道传输。引用模型事件文档时，媒体封装和可用交互模式仍遵循本文的接入方式，不直接套用 WebSocket 的媒体发送方式。

## 高阶能力

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "26%" }} />

    <col style={{ width: "37%" }} />

    <col style={{ width: "37%" }} />
  </colgroup>

  <thead>
    <tr><th style={{ verticalAlign: "top" }}>能力</th><th style={{ verticalAlign: "top" }}>使用场景</th><th style={{ verticalAlign: "top" }}>文档</th></tr>
  </thead>

  <tbody>
    <tr><td style={{ verticalAlign: "top" }}>控制音频发送</td><td style={{ verticalAlign: "top" }}>等待模型就绪、暂停音频上行</td><td style={{ verticalAlign: "top" }}><Link href="/zh/model-studio/aoq-media-stream-control">媒体流发送管理</Link></td></tr>
    <tr><td style={{ verticalAlign: "top" }}>音频设备与处理</td><td style={{ verticalAlign: "top" }}>编解码、扬声器、文件混音、音频帧回调</td><td style={{ verticalAlign: "top" }}><Link href="/zh/model-studio/aoq-audio-features">音频常用功能</Link></td></tr>
    <tr><td style={{ verticalAlign: "top" }}>外部音频输入</td><td style={{ verticalAlign: "top" }}>使用业务侧音频源</td><td style={{ verticalAlign: "top" }}><Link href="/zh/model-studio/aoq-custom-audio-capture">自定义音频采集</Link></td></tr>
    <tr><td style={{ verticalAlign: "top" }}>外部音频输出</td><td style={{ verticalAlign: "top" }}>由业务侧处理或播放输出音频</td><td style={{ verticalAlign: "top" }}><Link href="/zh/model-studio/aoq-custom-audio-playback">自定义音频播放</Link></td></tr>
  </tbody>
</table>

AOQ SDK 的通用视频接口参见[视频常用功能](/zh/model-studio/aoq-video-features)和[自定义视频输入](/zh/model-studio/aoq-custom-video-input)。

媒体发送控制只控制媒体传输。模型响应取消、轮次提交等行为仍需使用目标模型的事件协议。

## 会话配置示例

<Note>
  以下示例适用于 `qwen3.8-livetranslate-flash-realtime`。音频通过媒体轨道传输，不使用 WebSocket 的媒体发送事件。
</Note>

以下示例将语音翻译为英语，使用默认音色，不开启声音复刻。完整代码参见[实时语音翻译实践](/zh/model-studio/real-time-translation-using-aoq-access-qwen-livetranslate)。

```json expandable
{
  "type": "session.update",
  "session": {
    "output_modalities": [
      "text",
      "audio"
    ],
    "audio": {
      "input": {
        "turn_detection": {
          "type": "speaker_detection",
          "threshold": 0.5
        }
      }
    },
    "translation": {
      "language": "en"
    }
  }
}
```

<span id="sdk-download" />

<span id="aoq-sdk下载" />

## AOQ SDK 下载 <span id="sdkdl-h2-aoq" />

以下版本更新说明描述 AOQ SDK 的通用能力，本模型的媒体支持范围见上方[本模型的媒体方向](#conn-aoq-model-media-title)。

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "8%" }} />

    <col style={{ width: "10%" }} />

    <col style={{ width: "40%" }} />

    <col style={{ width: "12%" }} />

    <col style={{ width: "30%" }} />
  </colgroup>

  <thead><tr><th style={{ verticalAlign: "top" }}><strong>版本</strong></th><th style={{ verticalAlign: "top" }}><strong>平台</strong></th><th style={{ verticalAlign: "top" }}><strong>下载</strong></th><th style={{ verticalAlign: "top" }}><strong>更新日期</strong></th><th style={{ verticalAlign: "top" }}><strong>更新说明</strong></th></tr></thead>

  <tbody>
    <tr>
      <td rowSpan={7} style={{ verticalAlign: "top" }}>
        v1.4.0
      </td>

      <td style={{ verticalAlign: "top" }}>
        Android
      </td>

      <td style={{ verticalAlign: "top" }}>
        [AoqClientSdk-release.aar](https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f93a6.aar)

        [libPluginOpus.zip](https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f939f.zip)
      </td>

      <td rowSpan={7} style={{ verticalAlign: "top" }}>
        2026-10-27
      </td>

      <td rowSpan={7} style={{ verticalAlign: "top" }}>
        1. 支持从外部输入 H.264 视频。
        2. 优化性能。
        3. 修复已知的稳定性问题。
      </td>
    </tr>

    <tr>
      <td style={{ verticalAlign: "top" }}>
        iOS
      </td>

      <td style={{ verticalAlign: "top" }}>
        [AoqClientSdk.framework.zip](https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9398.zip)

        [AoqScreenShare.framework.zip](https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f939e.zip)

        [PluginOpus.framework.zip](https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f939d.zip)
      </td>
    </tr>

    <tr>
      <td style={{ verticalAlign: "top" }}>
        HarmonyOS
      </td>

      <td style={{ verticalAlign: "top" }}>
        [AoqClientSdk.har](https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f939c.har)

        [libPluginOpus.zip](https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9393.zip)
      </td>
    </tr>

    <tr>
      <td style={{ verticalAlign: "top" }}>
        Windows
      </td>

      <td style={{ verticalAlign: "top" }}>
        [AoqClientSdk-windows-x64.zip](https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9392.zip)
      </td>
    </tr>

    <tr>
      <td style={{ verticalAlign: "top" }}>
        macOS
      </td>

      <td style={{ verticalAlign: "top" }}>
        [AoqClientSdk.framework.zip](https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f93a1.zip)

        [PluginOpus.framework.zip](https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9391.zip)
      </td>
    </tr>

    <tr>
      <td style={{ verticalAlign: "top" }}>
        Electron
      </td>

      <td style={{ verticalAlign: "top" }}>
        [aoq-electron-sdk-1.4.0-59463182.tgz](https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9390.tgz)

        也可以通过 npm 安装：

        `npm install aoq-electron-sdk@1.4.0-59463182`
      </td>
    </tr>

    <tr>
      <td style={{ verticalAlign: "top" }}>
        Linux
      </td>

      <td style={{ verticalAlign: "top" }}>
        `x86_64`: [AoqClientSdk.zip](https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9397.zip)

        `arm64`: [AoqClientSdk.zip](https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9396.zip)
      </td>
    </tr>

    <tr><td rowSpan={7} style={{ verticalAlign: "top" }}>v1.3.0</td><td style={{ verticalAlign: "top" }}>Android</td><td style={{ verticalAlign: "top" }}><div><Link href="https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9dab.aar">AoqClientSdk-release.aar</Link></div><div><Link href="https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9d8c.zip">libPluginOpus.zip</Link></div></td><td rowSpan={7} style={{ verticalAlign: "top" }}>2026-09-18</td><td rowSpan={7} style={{ verticalAlign: "top" }}><ol style={{ marginTop: 0 }}><li style={{ marginTop: 0 }}><p style={{ marginTop: 0 }}>新增屏幕共享能力。</p></li><li><p style={{ marginTop: 0 }}>废弃 bitcode。</p></li><li><p style={{ marginTop: 0 }}>支持远程加载 .so 库。</p></li><li><p style={{ marginTop: 0 }}>支持从外部设置编码帧最大值。</p></li><li><p style={{ marginTop: 0 }}>将默认编解码器调整为 Opus。</p></li><li><p style={{ marginTop: 0 }}>优化性能。</p></li><li><p style={{ marginTop: 0 }}>修复已知的稳定性问题。</p></li></ol></td></tr>
    <tr><td style={{ verticalAlign: "top" }}>iOS</td><td style={{ verticalAlign: "top" }}><div><Link href="https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9d83.zip">AoqClientSdk.framework.zip</Link></div><div><Link href="https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9d82.zip">AoqScreenShare.framework.zip</Link></div><div><Link href="https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9d81.zip">PluginOpus.framework.zip</Link></div></td></tr>
    <tr><td style={{ verticalAlign: "top" }}>HarmonyOS</td><td style={{ verticalAlign: "top" }}><div><Link href="https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9d80.har">AoqClientSdk.har</Link></div><div><Link href="https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9d87.zip">libPluginOpus.zip</Link></div></td></tr>
    <tr><td style={{ verticalAlign: "top" }}>Windows</td><td style={{ verticalAlign: "top" }}><Link href="https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9d86.zip">AoqClientSdk-windows-x64.zip</Link></td></tr>
    <tr><td style={{ verticalAlign: "top" }}>macOS</td><td style={{ verticalAlign: "top" }}><div><Link href="https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9d85.zip">AoqClientSdk.framework.zip</Link></div><div><Link href="https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9d84.zip">PluginOpus.framework.zip</Link></div></td></tr>
    <tr><td style={{ verticalAlign: "top" }}>Electron</td><td style={{ verticalAlign: "top" }}><div><Link href="https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9d9b.tgz">aoq-electron-sdk-1.3.0-58586345.tgz</Link></div><div>也可以通过 npm 安装：<code>npm install aoq-electron-sdk\@1.3.0-58586345</code></div></td></tr>
    <tr><td style={{ verticalAlign: "top" }}>Linux</td><td style={{ verticalAlign: "top" }}><div>x86\_64: <Link href="https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9d9a.zip">AoqClientSdk.zip</Link></div><div>arm64: <Link href="https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/files/6a4b3c2d1e0f9d99.zip">AoqClientSdk.zip</Link></div></td></tr>
    <tr><td style={{ verticalAlign: "top" }}>v1.2.2</td><td style={{ verticalAlign: "top" }}>iOS</td><td style={{ verticalAlign: "top" }}><Link href="https://g-adoc.alcasset.com/media/maas_docs/sfm/common/files/6a4b3c2d1e0f9e68.zip">AoqClientSdk.framework.zip</Link></td><td style={{ verticalAlign: "top" }}>2026-09-09</td><td style={{ verticalAlign: "top" }}><ol style={{ marginTop: 0 }}><li style={{ marginTop: 0 }}><p style={{ marginTop: 0 }}>修复 iOS 通话被系统或第三方语音通话打断后，在中断结束时无法恢复通话的问题。</p></li> <li><p style={{ marginTop: 0 }}>优化 iOS 通话起始阶段的回声抑制效果。</p></li></ol></td></tr><tr><td rowSpan={7} style={{ verticalAlign: "top" }}>v1.2.0</td><td style={{ verticalAlign: "top" }}>Android</td><td style={{ verticalAlign: "top" }}><div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260817/eiejsg/AoqClientSdk-release.aar">AoqClientSdk-release.aar</Link></div> <div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260817/kvogns/libPluginOpus.zip">libPluginOpus.zip</Link></div></td><td rowSpan={7} style={{ verticalAlign: "top" }}>2026-08-17</td><td rowSpan={7} style={{ verticalAlign: "top" }}><ol style={{ marginTop: 0 }}><li style={{ marginTop: 0 }}><p style={{ marginTop: 0 }}>新增macOS平台支持</p></li> <li><p style={{ marginTop: 0 }}>新增Windows平台支持</p></li> <li><p style={{ marginTop: 0 }}>新增Electron平台支持</p></li> <li><p style={{ marginTop: 0 }}>Linux平台同时支持Python和C++接口</p></li> <li><p style={{ marginTop: 0 }}>新增音量检测功能</p></li> <li><p style={{ marginTop: 0 }}>优化性能</p></li> <li><p style={{ marginTop: 0 }}>修复已知的稳定性问题</p></li></ol></td></tr><tr><td style={{ verticalAlign: "top" }}>iOS</td><td style={{ verticalAlign: "top" }}><div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260817/xojbbu/AoqClientSdk.framework.zip">AoqClientSdk.framework.zip</Link></div> <div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260817/hdcfjp/PluginOpus.framework.zip">PluginOpus.framework.zip</Link></div></td></tr><tr><td style={{ verticalAlign: "top" }}>HarmonyOS</td><td style={{ verticalAlign: "top" }}><div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260817/txwctz/AoqClientSdk.har">AoqClientSdk.har</Link></div> <div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260817/ogziwz/libPluginOpus.zip">libPluginOpus.zip</Link></div></td></tr><tr><td style={{ verticalAlign: "top" }}>Windows</td><td style={{ verticalAlign: "top" }}><div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260817/ryieyw/AoqClientSdk-windows-x64.zip">AoqClientSdk-windows-x64.zip</Link></div> <div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260817/jsooaa/PluginOpus.dll.zip">PluginOpus.dll.zip</Link></div></td></tr><tr><td style={{ verticalAlign: "top" }}>macOS</td><td style={{ verticalAlign: "top" }}><div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260817/xwgbgr/AoqClientSdk.framework.zip">AoqClientSdk.framework.zip</Link></div> <div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260817/cusppf/PluginOpus.framework.zip">PluginOpus.framework.zip</Link></div></td></tr><tr><td style={{ verticalAlign: "top" }}>Electron</td><td style={{ verticalAlign: "top" }}><div>安装包：<Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260817/kgxgow/aoq-electron-sdk-1.2.0-57407598.tgz">aoq-electron-sdk-1.2.0-57407598.tgz</Link></div> <div>也可以通过npm安装：<code>npm install aoq-electron-sdk\@1.2.0-57407598</code></div></td></tr><tr><td style={{ verticalAlign: "top" }}>Linux</td><td style={{ verticalAlign: "top" }}><div>x86\_64：<Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260817/duxbqa/AoqClientSdk.zip">AoqClientSdk.zip</Link></div> <div>arm64：<Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260817/nknxye/AoqClientSdk.zip">AoqClientSdk.zip</Link></div></td></tr><tr><td rowSpan={4} style={{ verticalAlign: "top" }}>v1.1.0</td><td style={{ verticalAlign: "top" }}>Android</td><td style={{ verticalAlign: "top" }}><div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260803/mzfhfm/AoqClientSdk-v1.1.0.aar">AoqClientSdk-v1.1.0.aar</Link></div> <div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260803/mnwwkr/libPluginOpus.zip">libPluginOpus.zip</Link></div></td><td rowSpan={4} style={{ verticalAlign: "top" }}>2026-07-31</td><td rowSpan={4} style={{ verticalAlign: "top" }}><ol style={{ marginTop: 0 }}><li style={{ marginTop: 0 }}><p style={{ marginTop: 0 }}>支持ASR模型</p></li> <li><p style={{ marginTop: 0 }}>支持TTS模型</p></li> <li><p style={{ marginTop: 0 }}>支持多模态交互套件</p></li> <li><p style={{ marginTop: 0 }}>新增支持Linux平台</p></li> <li><p style={{ marginTop: 0 }}>优化性能</p></li> <li><p style={{ marginTop: 0 }}>解决已知的稳定性问题</p></li></ol></td></tr><tr><td style={{ verticalAlign: "top" }}>iOS</td><td style={{ verticalAlign: "top" }}><div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260803/bhiqbu/AoqClientSdk-v1.1.0.zip">AoqClientSdk-v1.1.0.zip</Link></div> <div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260803/shapwe/PluginOpus.framework.zip">PluginOpus.framework.zip</Link></div></td></tr><tr><td style={{ verticalAlign: "top" }}>HarmonyOS</td><td style={{ verticalAlign: "top" }}><div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260803/qtyubq/AoqClientSdk-v1.1.0.har">AoqClientSdk-v1.1.0.har</Link></div> <div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260803/hugetl/libPluginOpus.zip">libPluginOpus.zip</Link></div></td></tr><tr><td style={{ verticalAlign: "top" }}>Linux</td><td style={{ verticalAlign: "top" }}><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260803/swaqde/AoqClientSdk.zip">AoqClientSdk.zip</Link></td></tr><tr><td rowSpan={3} style={{ verticalAlign: "top" }}>v1.0.1</td><td style={{ verticalAlign: "top" }}>Android</td><td style={{ verticalAlign: "top" }}><div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260715/sqsjum/AoqClientSdk-v1.0.1.aar">AoqClientSdk-v1.0.1.aar</Link></div> <div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260715/oxzenn/libPluginOpus.zip">libPluginOpus.zip</Link></div></td><td rowSpan={3} style={{ verticalAlign: "top" }}>2026-07-09</td><td rowSpan={3} style={{ verticalAlign: "top" }}><ol style={{ marginTop: 0 }}><li style={{ marginTop: 0 }}><p style={{ marginTop: 0 }}>支持AOQ协议接入模型/应用</p></li> <li><p style={{ marginTop: 0 }}>支持音视频编解码参数</p></li> <li><p style={{ marginTop: 0 }}>支持音视频设备采集及播放</p></li> <li><p style={{ marginTop: 0 }}>支持自定义外部输入音频采集</p></li> <li><p style={{ marginTop: 0 }}>支持自定义外部输入视频采集</p></li> <li><p style={{ marginTop: 0 }}>支持自定义外部输入视频编码</p></li> <li><p style={{ marginTop: 0 }}>支持控制媒体流的发送</p></li></ol></td></tr><tr><td style={{ verticalAlign: "top" }}>iOS</td><td style={{ verticalAlign: "top" }}><div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260715/vlyumo/AoqClientSdk-v1.0.1.zip">AoqClientSdk-v1.0.1.zip</Link></div> <div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260715/rbvmfq/PluginOpus.framework.zip">PluginOpus.framework.zip</Link></div></td></tr><tr><td style={{ verticalAlign: "top" }}>HarmonyOS</td><td style={{ verticalAlign: "top" }}><div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260715/zwlikp/AoqClientSdk-v1.0.1.har">AoqClientSdk-v1.0.1.har</Link></div> <div><Link href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260715/wvtyrh/libPluginOpus.zip">libPluginOpus.zip</Link></div></td></tr>
  </tbody>
</table>

<Tip>
  AOQ使用音频插件的方式加载Opus编解码器，如果需要Opus编解码时需要下载Opus插件并加载到工程内。
</Tip>

## 事件参考

- [客户端事件](/zh/model-studio/live-translator-client-events)
- [服务端事件](/zh/model-studio/live-translator-server-events)

## 场景教程

- [使用 AOQ 接入 qwen3.8-livetranslate-flash-realtime 实现实时语音翻译](/zh/model-studio/real-time-translation-using-aoq-access-qwen-livetranslate)

<div dangerouslySetInnerHTML={{__html: "<img class=\"api-host-bootstrap\" src=\"data:image/png;base64,\" alt=\"\" width=\"1\" height=\"1\" onerror=\"this.onerror=null;&#10;const content=this.closest(&#x27;.icms-help-docs-content&#x27;);&#10;if(!content)return;&#10;if(window.modelStudioAPIHost)&#123;window.modelStudioAPIHost.schedule();&#125;&#10;else if(!document.getElementById(&#x27;model-studio-api-host-script&#x27;))&#123;&#10;const script=document.createElement(&#x27;script&#x27;);&#10;script.id=&#x27;model-studio-api-host-script&#x27;;&#10;const origin=location.hostname===&#x27;pre-help.aliyun.com&#x27;?&#x27;https://pre-sfm-cn-doc.alibaba-inc.com&#x27;:location.hostname===&#x27;help.aliyun.com&#x27;?&#x27;https://docs.bailian.console.aliyun.com&#x27;:location.origin;&#10;script.src=origin+&#x27;/api-host.js?v=806f6085eea1&#x27;;&#10;script.onerror=()=>&#123;&#10;script.remove();&#10;if(content.querySelector(&#x27;.api-host-load-error&#x27;))return;&#10;const status=content.querySelector(&#x27;.workspace-id-save-status&#x27;)||document.createElement(&#x27;p&#x27;);&#10;status.classList.add(&#x27;api-host-load-error&#x27;);&#10;status.setAttribute(&#x27;role&#x27;,&#x27;status&#x27;);&#10;status.textContent="业务空间 ID 编辑未加载，请刷新页面重试。";&#10;if(!status.isConnected)content.prepend(status);&#10;&#125;;&#10;document.head.append(script);&#10;&#125;\">"}} />
