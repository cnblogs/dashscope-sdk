> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-LiveTranslate-Realtime WebSocket 接入

> Qwen-LiveTranslate-Realtime WebSocket 接入

<style>/\* API Host: shared base styles, synchronized into pilot MDX pages. \*/ .api-host-bootstrap \{   display: none !important; }  .workspace-id-token \{   --workspace-id-color: #5d32bd;   display: inline-flex;   gap: 2px;   vertical-align: baseline; }  .dark .workspace-id-token, \[data-theme="dark"] .workspace-id-token \{   --workspace-id-color: #c3a7ff; }  .workspace-id-pencil \{   display: inline-grid;   place-items: center;   align-self: start;   flex: none;   width: 17px;   height: 20px;   padding: 0;   border: 0;   border-radius: 3px;   background: transparent;   color: var(--workspace-id-color);   cursor: pointer; }  .workspace-id-pencil:hover \{   background: color-mix(in srgb, var(--workspace-id-color) 10%, transparent); }  .workspace-id-pencil svg \{   width: 12px;   height: 12px;   fill: none;   stroke: currentColor;   stroke-width: 1.8;   stroke-linecap: round;   stroke-linejoin: round; }  .workspace-id-editor \{   min-width: 1ch;   display: block;   max-width: 100%;   color: var(--workspace-id-color);   font-style: italic;   font-weight: 650;   cursor: text;   text-decoration: underline dotted;   text-underline-offset: .2em;   overflow-wrap: anywhere; }  .workspace-id-editor:is(:empty, :has(> br:only-child)) \{   min-width: 8ch;   min-height: 1em;   border-bottom: 1px dotted currentColor; }  .workspace-id-token\[data-save-error] .workspace-id-editor \{   text-decoration-color: #b56a00; }  .workspace-id-editor:focus \{   font-style: normal;   outline: none;   background: color-mix(in srgb, var(--workspace-id-color) 10%, transparent);   border-radius: 3px;   text-decoration-style: solid; }  .api-host-help-popover \{   position: fixed;   inset: auto;   width: max-content;   max-width: calc(100vw - 24px);   margin: 0;   padding: 8px 12px;   border: 1px solid #dfe3eb;   border-radius: 8px;   background: #fff;   color: #242933;   box-shadow: 0 6px 24px rgb(0 0 0 / .12);   font-family: inherit;   font-size: 13px;   line-height: 1.6;   white-space: normal; }  .api-host-help-popover a \{   color: inherit;   text-decoration: underline;   text-underline-offset: 3px; }  html.dark .api-host-help-popover \{   border-color: #343840;   background: #16181d;   color: #e5e7eb; }  /\* Workspace ID reference endpoints. \*/ .api-host-region-fallback\[hidden] \{   display: none !important; }  .api-host-copy-control \{   align-items: center;   justify-content: center;   flex: none;   padding: 4px;   border: 0;   background: transparent;   color: var(--rkb-api-muted);   cursor: pointer; }  .api-host-copy-control:hover \{   background: var(--api-host-canvas);   color: var(--rkb-api-accent); }  .api-host-copy-control:focus-visible \{   outline: 1px solid var(--api-host-accent);   outline-offset: 1px; }  .workspace-id-copy-glyph \{   width: 16px;   height: 16px;   fill: none;   stroke: currentColor;   stroke-width: 1.5;   stroke-linecap: round;   stroke-linejoin: round;   pointer-events: none; }  .workspace-id-copy-feedback \{   position: relative; }  .workspace-id-copy-feedback:has(> \[data-copy-state]) \{   z-index: 11; }  .workspace-id-copy-feedback:has(> \[data-copy-state]) > \[aria-hidden="true"] \{   visibility: hidden; }  .workspace-id-copy-button > .workspace-id-copy-check, .workspace-id-copy-button\[data-copy-state="copied"] > :not(.workspace-id-copy-check) \{   display: none; }  .workspace-id-copy-button\[data-copy-state="copied"] > .workspace-id-copy-check \{   display: block;   width: 16px;   height: 16px;   fill: none;   stroke: currentColor;   stroke-width: 2;   stroke-linecap: round;   stroke-linejoin: round; }  .workspace-id-copy-status \{   position: absolute;   inset-block-start: 100%;   inset-inline-end: 0;   pointer-events: none; }  .workspace-id-copy-status:empty \{   width: 1px;   height: 1px;   overflow: hidden;   clip-path: inset(50%); }  .workspace-id-copy-status:not(:empty) \{   width: max-content;   max-width: min(210px, 65vw);   padding: 3px 7px;   border: 1px solid var(--rkb-api-border);   border-radius: 5px;   background: var(--adoc-color-bg, Canvas);   color: var(--adoc-color-text-primary, CanvasText);   font-size: 12px;   font-weight: 500;   line-height: 1.5; }  .workspace-id-pilot, .workspace-id-reference \{   --api-host-accent: var(--rkb-api-accent);   --api-host-canvas: color-mix(in srgb, currentColor 8%, transparent); }  .workspace-id-reference \{   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   container: rkb-api / inline-size;   margin-block: 16px; }  .workspace-id-reference .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650; }  .dark .workspace-id-pilot, \[data-theme="dark"] .workspace-id-pilot, .dark .workspace-id-reference, \[data-theme="dark"] .workspace-id-reference \{   color-scheme: dark; }  .workspace-id-pilot .rkb-api-fields > h2:not(:first-child) \{   margin-top: 32px; }  .workspace-id-endpoint \{   margin-block-end: 20px;   border: 1px solid var(--pt-color-line-200, var(--rkb-api-border));   border-radius: var(--pt-radius-lg, 12px);   background: var(--pt-color-neutral-50, var(--adoc-color-bg, Canvas)); }  .workspace-id-endpoint-toolbar \{   display: flex;   align-items: center;   gap: 6px;   min-width: 0;   padding: 5px 10px 5px 12px; }  .workspace-id-select-control \{   display: inline-grid;   align-items: center;   min-width: 0;   color: var(--rkb-api-muted); }  .workspace-id-region-control \{   margin-inline-start: auto; }  .workspace-id-select-control > \* \{   grid-area: 1 / 1; }  .workspace-id-select-control > select \{   appearance: none;   field-sizing: content;   min-width: 0;   min-height: 30px;   padding: 0 26px 0 10px;   border: 0;   border-radius: 6px;   background: transparent;   color: inherit;   font: inherit;   font-size: 12px;   font-weight: 500;   cursor: pointer; }  .workspace-id-select-control > svg \{   width: 14px;   height: 14px;   margin-inline-end: 7px;   justify-self: end;   fill: none;   stroke: currentColor;   stroke-width: 2;   stroke-linecap: round;   stroke-linejoin: round;   pointer-events: none; }  .workspace-id-select-control:hover \{   color: var(--rkb-api-accent); }  .workspace-id-select-control > select:hover \{   background: var(--api-host-canvas); }  .workspace-id-select-control > select:focus-visible \{   outline: 1px solid var(--rkb-api-accent);   outline-offset: 1px; }  .workspace-id-select-control > select\[data-pointer-focus]:focus \{   outline: none;   box-shadow: none; }  .workspace-id-endpoint .api-host-copy-control \{   display: inline-grid;   place-items: center;   width: 30px;   height: 30px;   margin: 0;   border-radius: 6px; }  @container rkb-api (max-width: 360px) \{   .workspace-id-endpoint-toolbar \{     gap: 4px;     padding-inline: 8px;   }    .workspace-id-region-control select \{     padding-inline: 4px 22px;   }    .workspace-id-region-control > svg \{     margin-inline-end: 4px;   }    .workspace-id-endpoint .api-host-copy-control \{     width: 28px;   } }  @container rkb-api (max-width: 335px) \{   .workspace-id-endpoint-toolbar \{     display: grid;     grid-template-columns: minmax(0, 1fr) auto;   }    .workspace-id-endpoint-title \{     grid-column: 1 / -1;   }    .workspace-id-region-control \{     margin-inline-start: 0;   } }  .workspace-id-endpoint-address \{   display: flex;   align-items: baseline;   gap: 6px;   margin: 0 8px 8px;   padding: 8px;   border-radius: 8px;   background: var(--rkb-api-surface); }  .rkb-api .workspace-id-endpoint .workspace-id-endpoint-address > code \{   display: block;   min-width: 0;   flex: 1;   padding: 0;   background-color: transparent;   font-family: ui-monospace, SFMono-Regular, Consolas, monospace;   font-size: 12px;   line-height: 1.7;   white-space: normal;   overflow-wrap: anywhere; }  .workspace-id-endpoint-address .workspace-id-token \{   max-width: 100%; }  .workspace-id-pilot .rkb-api-examples > .tabs > .tabs-header > ul \{   column-gap: 12px; }  .workspace-id-pilot .rkb-api-examples > .tabbed-content-box > .tab-box > .tab-item-container \{   display: flex;   flex: 1;   max-width: none;   overflow-x: auto;   overflow-y: hidden;   scrollbar-width: thin; }  .workspace-id-pilot .rkb-api-examples > .tabbed-content-box > .tab-box .tab-item \{   flex: none;   padding-inline: 6px !important; }  .workspace-id-pilot .rkb-api-examples > .tabbed-content-box > .tab-box > .tab-box-button \{   display: none; }  .workspace-id-save-status:not(:empty) \{   color: var(--rkb-api-muted);   font-size: 13px; }  .workspace-id-pilot .workspace-id-save-status:empty \{   margin: 0; }  .workspace-id-pilot .workspace-id-request :is(.code-group, .code-block, .help-code-block) \{   min-width: 0; }  .workspace-id-pilot .workspace-id-authorization \{   padding-block: 6px 14px;   margin-block-end: 12px; }  .workspace-id-endpoint-title \{   color: var(--rkb-api-muted);   font-size: 12px;   font-weight: 500;   white-space: nowrap; }</style>

## 适用范围

本文面向 Qwen-LiveTranslate-Realtime，示例模型为 `qwen3.8-livetranslate-flash-realtime`。系列指南还列有 `qwen3.5-livetranslate-flash-realtime` 和快照版 `qwen3.5-livetranslate-flash-realtime-2026-05-19`。3.8 与 3.5 的配置和事件字段不同，按所选型号查阅事件参考。

- 使用所选地域和业务空间对应的 [API Key](/zh/model-studio/get-api-key) 与 [API Host](https://bailian.console.aliyun.com/cn-beijing/settings/workspace)（不含协议和路径）。
- 北京域名：`{WorkspaceId}.cn-beijing.maas.aliyuncs.com`；新加坡域名：`{WorkspaceId}.ap-southeast-1.maas.aliyuncs.com`。
- 长期 API Key 保存在服务端，不放入浏览器或移动端应用。

## 地址与鉴权

通过查询参数 `model` 指定要调用的模型。

<div className="rkb-api workspace-id-reference">
  <div className="api-host-regions">
    <div className="api-host-region-fallback">
      <div className="rkb-api-endpoint" role="group" aria-label="华北2（北京）"><span className="rkb-api-method">WebSocket</span><code><span>wss</span>://WorkspaceId.cn-beijing.maas.aliyuncs.com/api-ws/v1/realtime?model=qwen3.8-livetranslate-flash-realtime</code></div>
      <div className="rkb-api-endpoint" role="group" aria-label="新加坡"><span className="rkb-api-method">WebSocket</span><code><span>wss</span>://WorkspaceId.ap-southeast-1.maas.aliyuncs.com/api-ws/v1/realtime?model=qwen3.8-livetranslate-flash-realtime</code></div>
    </div>
  </div>

  <p className="workspace-id-save-status" />
</div>

其他域名的说明请参见 [Python SDK](/zh/model-studio/realtime-websocket-python-sdk-qwen-livetranslate-realtime#model-qwen-livetranslate-realtime-lt001prereqh2)。

在 WebSocket 握手请求头中设置 `Authorization: Bearer <API_KEY>`。不要把长期 API Key 放入浏览器或移动端。

可选的 `user-agent` 请求头用于标识客户端。通用 WebSocket 接入资料还列有 `X-DashScope-WorkSpace`（业务空间 ID）和 `X-DashScope-DataInspection`（数据合规检查配置），这两个请求头按模型要求使用。

临时 API Key 的生成方式和权限说明参见[生成临时 API Key](/zh/model-studio/generate-temporary-api-key)。

## 会话配置

建立连接并收到 `session.created` 后发送 `session.update`。收到 `session.updated` 确认后再发送输入；错误通过 `error` 事件处理。

以下示例使用 `qwen3.8-livetranslate-flash-realtime`，开启音频和图片输入。仅发送音频时，可省略 `input_modalities` 或设为 `["audio"]`。

示例还开启实时声音复刻。`frequency: once` 在会话开始时提取一次输入音色，供后续翻译复用，适合单人场景。详情参见[声音复刻](/zh/model-studio/qwen3-5-livetranslate-flash-realtime#8q75hr4eu55j0)。

```json expandable
{
  "type": "session.update",
  "session": {
    "input_modalities": [
      "audio",
      "video"
    ],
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
      },
      "output": {
        "voice": "default"
      }
    },
    "enable_voice_clone": true,
    "voice_clone_options": {
      "frequency": "once"
    },
    "translation": {
      "language": "en",
      "corpus": {
        "phrases": {
          "人工智能": "Artificial Intelligence",
          "机器学习": "Machine Learning"
        }
      }
    }
  }
}
```

使用 `qwen3.5-livetranslate-flash-realtime` 时，按[客户端事件中的 3.5 示例](/zh/model-studio/live-translator-client-events#af43722339yva)构造请求。配置和事件与 3.8 有以下差异：

- 输出模态使用 `session` 中的 `modalities`，可选值和默认值与 3.8 的 `output_modalities` 相同。
- 使用顶层 `session.voice` 设置音色。
- 可通过 `session` 的 `input_audio_transcription` 对象中的 `language` 指定源语种；省略时自动识别。
- 原文识别增量使用 `conversation.item.input_audio_transcription.text`；3.8 使用 `conversation.item.input_audio_transcription.delta`。
- 仅输出文本时，3.5 通过 `response.text.text` 返回译文增量，3.8 使用 `response.text.delta`。输出文本和音频时，3.5 通过 `response.audio_transcript.text` 返回译文增量，3.8 使用 `response.audio_transcript.delta`。

完整字段、默认值和事件参见[客户端事件](/zh/model-studio/live-translator-client-events)、[服务端事件](/zh/model-studio/live-translator-server-events)和[实时语音翻译指南](/zh/model-studio/qwen3-5-livetranslate-flash-realtime)。

## 输入、结果与结束

音频通过 `input_audio_buffer.append` 发送；输入格式、提交条件和图像输入限制见[客户端事件](/zh/model-studio/live-translator-client-events)。处理[服务端事件](/zh/model-studio/live-translator-server-events)中的结果、状态和错误，不将连接建立视为业务请求已完成。

使用 `qwen3.8-livetranslate-flash-realtime` 时，按 PCM 24 kHz 播放译音。

实时翻译使用本模型的翻译配置和事件，不套用 Omni 的 `response.create` 对话流程。输入结束后发送 `session.finish`，保持连接并继续接收剩余结果，收到 `session.finished` 后再关闭 WebSocket 连接。需要完整播放译音时，先完成本地播放收尾。具体事件字段见[客户端事件](/zh/model-studio/live-translator-client-events)和[服务端事件](/zh/model-studio/live-translator-server-events)。

## 错误处理

握手失败时，核对域名、地域、业务空间、API Key、模型名称及模型开通状态与权限。连接建立后，根据 `error` 事件定位问题，并参见[错误码](/zh/model-studio/error-code)。保留事件 ID 便于排查，不以无响应判定协议不支持。

## SDK 与参考

- [Python SDK](/zh/model-studio/realtime-websocket-python-sdk-qwen-livetranslate-realtime)
- [Java SDK](/zh/model-studio/qwen-livetranslate-java-sdk)

## 可用的 SDK

- [Python SDK](/zh/model-studio/realtime-websocket-python-sdk-qwen-livetranslate-realtime)
- [Java SDK](/zh/model-studio/qwen-livetranslate-java-sdk)
- [C# SDK](/zh/model-studio/qwen-livetranslate-csharp-sdk)

<div dangerouslySetInnerHTML={{__html: "<img class=\"api-host-bootstrap\" src=\"data:image/png;base64,\" alt=\"\" width=\"1\" height=\"1\" onerror=\"this.onerror=null;&#10;const content=this.closest(&#x27;.icms-help-docs-content&#x27;);&#10;if(!content)return;&#10;if(window.modelStudioAPIHost)&#123;window.modelStudioAPIHost.schedule();&#125;&#10;else if(!document.getElementById(&#x27;model-studio-api-host-script&#x27;))&#123;&#10;const script=document.createElement(&#x27;script&#x27;);&#10;script.id=&#x27;model-studio-api-host-script&#x27;;&#10;const origin=location.hostname===&#x27;pre-help.aliyun.com&#x27;?&#x27;https://pre-sfm-cn-doc.alibaba-inc.com&#x27;:location.hostname===&#x27;help.aliyun.com&#x27;?&#x27;https://docs.bailian.console.aliyun.com&#x27;:location.origin;&#10;script.src=origin+&#x27;/api-host.js?v=806f6085eea1&#x27;;&#10;script.onerror=()=>&#123;&#10;script.remove();&#10;if(content.querySelector(&#x27;.api-host-load-error&#x27;))return;&#10;const status=content.querySelector(&#x27;.workspace-id-save-status&#x27;)||document.createElement(&#x27;p&#x27;);&#10;status.classList.add(&#x27;api-host-load-error&#x27;);&#10;status.setAttribute(&#x27;role&#x27;,&#x27;status&#x27;);&#10;status.textContent="业务空间 ID 编辑未加载，请刷新页面重试。";&#10;if(!status.isConnected)content.prepend(status);&#10;&#125;;&#10;document.head.append(script);&#10;&#125;\">"}} />
