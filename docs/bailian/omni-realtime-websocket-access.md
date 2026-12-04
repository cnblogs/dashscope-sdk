> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-Omni-Realtime WebSocket 接入

> Qwen-Omni-Realtime WebSocket 接入

<style>/\* API Host: shared base styles, synchronized into pilot MDX pages. \*/ .api-host-bootstrap \{   display: none !important; }  .workspace-id-token \{   --workspace-id-color: #5d32bd;   display: inline-flex;   gap: 2px;   vertical-align: baseline; }  .dark .workspace-id-token, \[data-theme="dark"] .workspace-id-token \{   --workspace-id-color: #c3a7ff; }  .workspace-id-pencil \{   display: inline-grid;   place-items: center;   align-self: start;   flex: none;   width: 17px;   height: 20px;   padding: 0;   border: 0;   border-radius: 3px;   background: transparent;   color: var(--workspace-id-color);   cursor: pointer; }  .workspace-id-pencil:hover \{   background: color-mix(in srgb, var(--workspace-id-color) 10%, transparent); }  .workspace-id-pencil svg \{   width: 12px;   height: 12px;   fill: none;   stroke: currentColor;   stroke-width: 1.8;   stroke-linecap: round;   stroke-linejoin: round; }  .workspace-id-editor \{   min-width: 1ch;   display: block;   max-width: 100%;   color: var(--workspace-id-color);   font-style: italic;   font-weight: 650;   cursor: text;   text-decoration: underline dotted;   text-underline-offset: .2em;   overflow-wrap: anywhere; }  .workspace-id-editor:is(:empty, :has(> br:only-child)) \{   min-width: 8ch;   min-height: 1em;   border-bottom: 1px dotted currentColor; }  .workspace-id-token\[data-save-error] .workspace-id-editor \{   text-decoration-color: #b56a00; }  .workspace-id-editor:focus \{   font-style: normal;   outline: none;   background: color-mix(in srgb, var(--workspace-id-color) 10%, transparent);   border-radius: 3px;   text-decoration-style: solid; }  .api-host-help-popover \{   position: fixed;   inset: auto;   width: max-content;   max-width: calc(100vw - 24px);   margin: 0;   padding: 8px 12px;   border: 1px solid #dfe3eb;   border-radius: 8px;   background: #fff;   color: #242933;   box-shadow: 0 6px 24px rgb(0 0 0 / .12);   font-family: inherit;   font-size: 13px;   line-height: 1.6;   white-space: normal; }  .api-host-help-popover a \{   color: inherit;   text-decoration: underline;   text-underline-offset: 3px; }  html.dark .api-host-help-popover \{   border-color: #343840;   background: #16181d;   color: #e5e7eb; }  /\* Workspace ID reference endpoints. \*/ .api-host-region-fallback\[hidden] \{   display: none !important; }  .api-host-copy-control \{   align-items: center;   justify-content: center;   flex: none;   padding: 4px;   border: 0;   background: transparent;   color: var(--rkb-api-muted);   cursor: pointer; }  .api-host-copy-control:hover \{   background: var(--api-host-canvas);   color: var(--rkb-api-accent); }  .api-host-copy-control:focus-visible \{   outline: 1px solid var(--api-host-accent);   outline-offset: 1px; }  .workspace-id-copy-glyph \{   width: 16px;   height: 16px;   fill: none;   stroke: currentColor;   stroke-width: 1.5;   stroke-linecap: round;   stroke-linejoin: round;   pointer-events: none; }  .workspace-id-copy-feedback \{   position: relative; }  .workspace-id-copy-feedback:has(> \[data-copy-state]) \{   z-index: 11; }  .workspace-id-copy-feedback:has(> \[data-copy-state]) > \[aria-hidden="true"] \{   visibility: hidden; }  .workspace-id-copy-button > .workspace-id-copy-check, .workspace-id-copy-button\[data-copy-state="copied"] > :not(.workspace-id-copy-check) \{   display: none; }  .workspace-id-copy-button\[data-copy-state="copied"] > .workspace-id-copy-check \{   display: block;   width: 16px;   height: 16px;   fill: none;   stroke: currentColor;   stroke-width: 2;   stroke-linecap: round;   stroke-linejoin: round; }  .workspace-id-copy-status \{   position: absolute;   inset-block-start: 100%;   inset-inline-end: 0;   pointer-events: none; }  .workspace-id-copy-status:empty \{   width: 1px;   height: 1px;   overflow: hidden;   clip-path: inset(50%); }  .workspace-id-copy-status:not(:empty) \{   width: max-content;   max-width: min(210px, 65vw);   padding: 3px 7px;   border: 1px solid var(--rkb-api-border);   border-radius: 5px;   background: var(--adoc-color-bg, Canvas);   color: var(--adoc-color-text-primary, CanvasText);   font-size: 12px;   font-weight: 500;   line-height: 1.5; }  .workspace-id-pilot, .workspace-id-reference \{   --api-host-accent: var(--rkb-api-accent);   --api-host-canvas: color-mix(in srgb, currentColor 8%, transparent); }  .workspace-id-reference \{   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   container: rkb-api / inline-size;   margin-block: 16px; }  .workspace-id-reference .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650; }  .dark .workspace-id-pilot, \[data-theme="dark"] .workspace-id-pilot, .dark .workspace-id-reference, \[data-theme="dark"] .workspace-id-reference \{   color-scheme: dark; }  .workspace-id-pilot .rkb-api-fields > h2:not(:first-child) \{   margin-top: 32px; }  .workspace-id-endpoint \{   margin-block-end: 20px;   border: 1px solid var(--pt-color-line-200, var(--rkb-api-border));   border-radius: var(--pt-radius-lg, 12px);   background: var(--pt-color-neutral-50, var(--adoc-color-bg, Canvas)); }  .workspace-id-endpoint-toolbar \{   display: flex;   align-items: center;   gap: 6px;   min-width: 0;   padding: 5px 10px 5px 12px; }  .workspace-id-select-control \{   display: inline-grid;   align-items: center;   min-width: 0;   color: var(--rkb-api-muted); }  .workspace-id-region-control \{   margin-inline-start: auto; }  .workspace-id-select-control > \* \{   grid-area: 1 / 1; }  .workspace-id-select-control > select \{   appearance: none;   field-sizing: content;   min-width: 0;   min-height: 30px;   padding: 0 26px 0 10px;   border: 0;   border-radius: 6px;   background: transparent;   color: inherit;   font: inherit;   font-size: 12px;   font-weight: 500;   cursor: pointer; }  .workspace-id-select-control > svg \{   width: 14px;   height: 14px;   margin-inline-end: 7px;   justify-self: end;   fill: none;   stroke: currentColor;   stroke-width: 2;   stroke-linecap: round;   stroke-linejoin: round;   pointer-events: none; }  .workspace-id-select-control:hover \{   color: var(--rkb-api-accent); }  .workspace-id-select-control > select:hover \{   background: var(--api-host-canvas); }  .workspace-id-select-control > select:focus-visible \{   outline: 1px solid var(--rkb-api-accent);   outline-offset: 1px; }  .workspace-id-select-control > select\[data-pointer-focus]:focus \{   outline: none;   box-shadow: none; }  .workspace-id-endpoint .api-host-copy-control \{   display: inline-grid;   place-items: center;   width: 30px;   height: 30px;   margin: 0;   border-radius: 6px; }  @container rkb-api (max-width: 360px) \{   .workspace-id-endpoint-toolbar \{     gap: 4px;     padding-inline: 8px;   }    .workspace-id-region-control select \{     padding-inline: 4px 22px;   }    .workspace-id-region-control > svg \{     margin-inline-end: 4px;   }    .workspace-id-endpoint .api-host-copy-control \{     width: 28px;   } }  @container rkb-api (max-width: 335px) \{   .workspace-id-endpoint-toolbar \{     display: grid;     grid-template-columns: minmax(0, 1fr) auto;   }    .workspace-id-endpoint-title \{     grid-column: 1 / -1;   }    .workspace-id-region-control \{     margin-inline-start: 0;   } }  .workspace-id-endpoint-address \{   display: flex;   align-items: baseline;   gap: 6px;   margin: 0 8px 8px;   padding: 8px;   border-radius: 8px;   background: var(--rkb-api-surface); }  .rkb-api .workspace-id-endpoint .workspace-id-endpoint-address > code \{   display: block;   min-width: 0;   flex: 1;   padding: 0;   background-color: transparent;   font-family: ui-monospace, SFMono-Regular, Consolas, monospace;   font-size: 12px;   line-height: 1.7;   white-space: normal;   overflow-wrap: anywhere; }  .workspace-id-endpoint-address .workspace-id-token \{   max-width: 100%; }  .workspace-id-pilot .rkb-api-examples > .tabs > .tabs-header > ul \{   column-gap: 12px; }  .workspace-id-pilot .rkb-api-examples > .tabbed-content-box > .tab-box > .tab-item-container \{   display: flex;   flex: 1;   max-width: none;   overflow-x: auto;   overflow-y: hidden;   scrollbar-width: thin; }  .workspace-id-pilot .rkb-api-examples > .tabbed-content-box > .tab-box .tab-item \{   flex: none;   padding-inline: 6px !important; }  .workspace-id-pilot .rkb-api-examples > .tabbed-content-box > .tab-box > .tab-box-button \{   display: none; }  .workspace-id-save-status:not(:empty) \{   color: var(--rkb-api-muted);   font-size: 13px; }  .workspace-id-pilot .workspace-id-save-status:empty \{   margin: 0; }  .workspace-id-pilot .workspace-id-request :is(.code-group, .code-block, .help-code-block) \{   min-width: 0; }  .workspace-id-pilot .workspace-id-authorization \{   padding-block: 6px 14px;   margin-block-end: 12px; }  .workspace-id-endpoint-title \{   color: var(--rkb-api-muted);   font-size: 12px;   font-weight: 500;   white-space: nowrap; }</style>

## 适用范围

本文面向 Qwen-Omni-Realtime。示例模型为 `qwen3.8-omni-flash-realtime`，`qwen3.5-omni-plus-realtime`、`qwen3.5-omni-flash-realtime` 的配置参见事件参考。历史型号 `qwen3-omni-flash-realtime-2025-09-15` 的参数参见 [Python SDK](/zh/model-studio/realtime-websocket-python-sdk-qwen-omni-realtime)。

- 使用所选地域和业务空间对应的 [API Key](/zh/model-studio/get-api-key) 与 [API Host](https://bailian.console.aliyun.com/cn-beijing/settings/workspace)（不含协议和路径）。
- 北京域名：`{WorkspaceId}.cn-beijing.maas.aliyuncs.com`。
- 长期 API Key 保存在服务端，不放入浏览器或移动端应用。

## 地址与鉴权 <span id="websocket-endpoints" style={{ scrollMarginTop: "8rem" }} /> <span id="接入地址" style={{ scrollMarginTop: "8rem" }} />

通过查询参数 `model` 指定要调用的模型。

<div className="rkb-api workspace-id-reference">
  <div className="api-host-regions">
    <div className="api-host-region-fallback">
      <div className="rkb-api-endpoint" role="group" aria-label="华北2（北京）"><span className="rkb-api-method">WebSocket</span><code><span>wss</span>://WorkspaceId.cn-beijing.maas.aliyuncs.com/api-ws/v1/realtime?model=qwen3.8-omni-flash-realtime</code></div>
    </div>
  </div>

  <p className="workspace-id-save-status" />
</div>

`qwen3.8-omni-flash-realtime` 必须使用业务空间专属域名。旧型号可继续使用原域名：北京为 `wss://dashscope.aliyuncs.com`，新加坡为 `wss://dashscope-intl.aliyuncs.com`。详情参见 [Python SDK](/zh/model-studio/realtime-websocket-python-sdk-qwen-omni-realtime)。

在 WebSocket 握手请求头中设置 `Authorization: Bearer <API_KEY>`。不要把长期 API Key 放入浏览器或移动端。

可选的 `user-agent` 请求头用于标识客户端。通用 WebSocket 接入资料还列有 `X-DashScope-WorkSpace`（业务空间 ID）和 `X-DashScope-DataInspection`（数据合规检查配置），这两个请求头按模型要求使用。

临时 API Key 的生成方式和权限说明参见[生成临时 API Key](/zh/model-studio/generate-temporary-api-key)。

以下业务空间地址以 `qwen3.5-omni-plus-realtime` 为例。

- 华北2（北京） `wss://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api-ws/v1/realtime?model=qwen3.5-omni-plus-realtime`
- 新加坡 `wss://{WorkspaceId}.ap-southeast-1.maas.aliyuncs.com/api-ws/v1/realtime?model=qwen3.5-omni-plus-realtime`

将 `{WorkspaceId}` 替换为所选地域的[业务空间 ID](/zh/model-studio/regions#h2_migrate_domain)。

## 会话配置

建立连接并收到 `session.created` 后发送 `session.update`。收到 `session.updated` 确认后再发送输入；错误通过 `error` 事件处理。

以下示例对应 `qwen3.8-omni-flash-realtime`，其他版本使用各自事件参考中的配置，不混用字段层级。

```json expandable
{
  "type": "session.update",
  "session": {
    "modalities": [
      "text",
      "audio"
    ],
    "voice": "Tina",
    "turn_detection": {
      "type": "server_vad"
    }
  }
}
```

## 输入、结果与结束

音频通过 `input_audio_buffer.append` 发送；输入格式、提交条件和图像输入限制见[客户端事件](/zh/model-studio/client-events)。处理[服务端事件](/zh/model-studio/server-events)中的结果、状态和错误，不将连接建立视为业务请求已完成。

自动轮次与 Manual 模式、Function Calling 和 MCP 的时序见[交互流程](#websocket-workflow)。接收完所需结果后关闭 WebSocket 连接。

## 交互流程 <span id="websocket-workflow" style={{ scrollMarginTop: "8rem" }} /> <span id="接入流程" style={{ scrollMarginTop: "8rem" }} />

### VAD 模式 <span id="9b49887720jcw" style={{ scrollMarginTop: "8rem" }} />

将[客户端事件](/zh/model-studio/client-events)事件的`session.turn_detection.type` 设为`"server_vad"`以启用 VAD 模式。在 VAD 模式下，服务端对传入的音频进行语音活动检测，并在检测到作出响应。此模式适用于客户端到服务器始终发送音频的情况，也是当前的默认模式。

![server\_vad](https://help-static-aliyun-doc.aliyuncs.com/assets/img/zh-CN/0520773571/p991064.svg)

- 服务端在检测到语音开始时发送`input_audio_buffer.speech_started` 事件。
- 客户端随时可以选择通过发送 `input_audio_buffer.append` 事件将音频追加到缓冲区。
- 服务端在检测到语音结束时发送`input_audio_buffer.speech_stopped`事件。
- 服务端通过发送 `input_audio_buffer.committed` 事件来提交输入音频缓冲区。
- 服务端发送 `conversation.item.created` 事件，其中包含从音频缓冲区创建的用户消息项。

#### Function Calling 流程 <span id="613b113654ayb" style={{ scrollMarginTop: "8rem" }} />

在 VAD 模式下，当服务端生成的响应需要客户端执行 Function Calling 工具时，遵循以下交互流程：

![image.svg](https://help-static-aliyun-doc.aliyuncs.com/assets/img/zh-CN/3014236771/p1067613.svg)

- 服务端在检测到语音结束并生成响应时，识别到需要调用工具。
- 服务端发送 `response.function_call_arguments.delta` 事件，包含工具调用参数的增量数据。
- 服务端发送 `response.function_call_arguments.done` 事件，表示工具调用参数传递完成。
- 客户端执行工具调用并获取结果。
- 客户端通过 `conversation.item.create` 事件发送工具调用结果。
- 客户端发送 `response.create` 事件，触发服务端基于工具调用结果生成响应。

### Manual 模式 <span id="ee09a3493fsuc" style={{ scrollMarginTop: "8rem" }} />

将[客户端事件](/zh/model-studio/client-events)事件的`session.turn_detection` 设为 null 以启用 Manual 模式。此模式下，客户端通过显式发送`input_audio_buffer.commit` 和`response.create`事件请求服务器响应。适用于按下即说场景，如聊天软件中的发送语音。

![manual](https://help-static-aliyun-doc.aliyuncs.com/assets/img/zh-CN/0520773571/p991066.svg)

- 客户端可以通过发送 `input_audio_buffer.append` 事件将音频追加到缓冲区。
- 客户端通过发送 `input_audio_buffer.commit`事件来提交输入音频缓冲区。 该提交会在对话中创建一个新的用户消息项。
- 服务器通过发送 `input_audio_buffer.committed`事件进行响应。
- 客户端发送 `response.create` 事件，触发模型生成最终响应。
- 服务器通过发送 `conversation.item.created`事件进行响应。

#### Function Calling 流程 <span id="9c958b42d8xkl" style={{ scrollMarginTop: "8rem" }} />

![image.svg](https://help-static-aliyun-doc.aliyuncs.com/assets/img/zh-CN/3014236771/p1067740.svg)

在 Manual 模式下，当服务端生成的响应需要客户端执行 Function Calling 工具时，遵循以下交互流程：

- 客户端发送 `response.create` 事件后，服务端生成响应并识别到需要调用工具。
- 服务端发送 `response.function_call_arguments.delta` 事件，包含工具调用参数的增量数据。
- 服务端发送 `response.function_call_arguments.done` 事件，表示工具调用参数传递完成。
- 客户端执行工具调用并获取结果。
- 客户端通过 `conversation.item.create` 事件发送工具调用结果。
- 客户端发送 `response.create` 事件，触发模型生成最终响应。
- 服务端基于工具调用结果生成响应，并通过 `response.audio.delta` 或 `response.text.delta` 事件返回给客户端。

## MCP 工具调用 <span id="qwen38-mcp-flow" style={{ scrollMarginTop: "8rem" }} />

以下流程适用于 Qwen3.8-Omni-Flash-Realtime，可与上述 VAD 或 Manual 模式配合使用。

Function Calling 与 MCP 可以在同一会话的 `session.tools` 中配置，不能同时启用联网搜索（`enable_search`）。百炼不额外收取 MCP 工具调用费，模型推理仍按模型价格计费。

MCP 由服务端执行工具，前述 Function Calling 流程则由客户端执行工具，两者的结果回传方式不同。

### 工具发现 <span id="websocket-flow-section-7" style={{ scrollMarginTop: "8rem" }} />

客户端通过 `session.update` 配置 MCP 服务后，由 Realtime 服务异步发现工具，交互流程如下：

<Image src="https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/images/6a4b3c2d1e0f92df.png" alt="MCP 工具发现时序图" width={558} />

本节时序图中，`opt` 表示满足条件时执行，`alt` 表示按条件选择不同分支，`par` 表示并行处理。

- `session.updated` 仅表示 MCP 配置已接受，不表示工具已经可用。
- `mcp_list_tools.in_progress` 可能早于 `session.updated` 到达。
- 客户端可以在工具发现完成前继续发送音频或 `response.create`；但只有发现完成后的 Response 才能使用对应 MCP 工具。
- 工具发现成功时，服务端先发送包含最终工具列表的 `conversation.item.created`，再发送 `mcp_list_tools.completed`。
- 工具发现失败时，服务端先发送包含 error 的 `conversation.item.created`，再发送 `mcp_list_tools.failed`。

### MCP 调用与续答 <span id="websocket-flow-section-8" style={{ scrollMarginTop: "8rem" }} />

模型选择 MCP 工具后，由 Realtime 服务执行工具调用；需要审批时，客户端先回复审批结果。交互流程如下：

<Image src="https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/images/6a4b3c2d1e0f92de.png" alt="MCP 工具调用、审批与续答时序图" width={558} />

审批拒绝或超时会直接触发 `response.mcp_call.failed`，不执行工具，也不会经过 `response.mcp_call.in_progress`。无需审批或审批通过时，典型事件顺序如下：

```text
response.output_item.added（mcp_call）
→ response.mcp_call_arguments.delta
→ response.mcp_call_arguments.done
→ 可选：conversation.item.created（mcp_approval_request）
→ 可选：conversation.item.create（mcp_approval_response）
→ response.mcp_call.in_progress
→ response.mcp_call.completed 或 response.mcp_call.failed
→ response.output_item.done（最终 mcp_call）
→ response.done（父 Response）
```

服务端会在同一父 Response 的全部 MCP item 进入终态后发送 `response.done`。其中 `response.output` 已包含最终 mcp\_call 快照：成功项为 completed 并包含 output；失败项为 failed 并包含 error。

如果需要模型基于 MCP 结果继续生成回答，客户端应在收到父 `response.done` 后发送一次不附带 MCP 结果的 `response.create`。

参见[客户端 MCP 工具配置](/zh/model-studio/client-events#session-tools-mcp)、[审批回复](/zh/model-studio/client-events#qwen38-mcp-approval-response)、[MCP 服务端事件](/zh/model-studio/server-events#qwen38-server)和[MCP 对话项](/zh/model-studio/server-events#mcp-items)。

### 使用限制 <span id="qwen38-mcp-limits" style={{ scrollMarginTop: "8rem" }} />

以下为每个会话的 MCP 默认约束：

| 项目       | 默认值  |
| -------- | ---- |
| MCP 服务数  | 8    |
| MCP 工具数  | 128  |
| 工具发现超时   | 30 秒 |
| 审批超时     | 60 秒 |
| 工具执行超时   | 30 秒 |
| 单次上游响应大小 | 2 MB |
| 累计工具结果大小 | 8 MB |
| 累计工具调用数  | 256  |

## 错误处理

握手失败时，核对域名、地域、业务空间、API Key、模型名称及模型开通状态与权限。连接建立后，根据 `error` 事件定位问题，并参见[错误码](/zh/model-studio/error-code)。保留事件 ID 便于排查，不以无响应判定协议不支持。

## 常见问题

### Qwen-Omni-Realtime 输出语音如何插入精确停顿或静音？

Qwen-Omni-Realtime 通过 WebSocket 返回的 PCM 音频没有逐词时间戳，客户端虽然可以控制停顿时长，但播放一段连续语音时仅凭音频分块无法精确停在指定文字后。若需在固定话术中插入精确静音（如"我是XX公司"与"你好吗"之间插入2秒静音），建议将话术分成两段音频分别生成：先播放第一段，插入指定时长的静音，再播放第二段。

另外，session.update 中的 `silence_duration_ms` 参数（取值 200–6000ms，默认 800ms）控制的是语音结束后触发模型响应前需保持静音的最短时间，用于防止短暂停顿时误触发模型回复，并非用于在模型输出语音中插入精确停顿。

## SDK 与参考 <span id="websocket-sdk-reference" style={{ scrollMarginTop: "8rem" }} /> <span id="sdk" style={{ scrollMarginTop: "8rem" }} />

- [Python SDK](/zh/model-studio/realtime-websocket-python-sdk-qwen-omni-realtime)
- [Java SDK](/zh/model-studio/omni-realtime-java-sdk)
- [C# SDK](/zh/model-studio/omni-realtime-csharp-sdk)

<div dangerouslySetInnerHTML={{__html: "<img class=\"api-host-bootstrap\" src=\"data:image/png;base64,\" alt=\"\" width=\"1\" height=\"1\" onerror=\"this.onerror=null;&#10;const content=this.closest(&#x27;.icms-help-docs-content&#x27;);&#10;if(!content)return;&#10;if(window.modelStudioAPIHost)&#123;window.modelStudioAPIHost.schedule();&#125;&#10;else if(!document.getElementById(&#x27;model-studio-api-host-script&#x27;))&#123;&#10;const script=document.createElement(&#x27;script&#x27;);&#10;script.id=&#x27;model-studio-api-host-script&#x27;;&#10;const origin=location.hostname===&#x27;pre-help.aliyun.com&#x27;?&#x27;https://pre-sfm-cn-doc.alibaba-inc.com&#x27;:location.hostname===&#x27;help.aliyun.com&#x27;?&#x27;https://docs.bailian.console.aliyun.com&#x27;:location.origin;&#10;script.src=origin+&#x27;/api-host.js?v=806f6085eea1&#x27;;&#10;script.onerror=()=>&#123;&#10;script.remove();&#10;if(content.querySelector(&#x27;.api-host-load-error&#x27;))return;&#10;const status=content.querySelector(&#x27;.workspace-id-save-status&#x27;)||document.createElement(&#x27;p&#x27;);&#10;status.classList.add(&#x27;api-host-load-error&#x27;);&#10;status.setAttribute(&#x27;role&#x27;,&#x27;status&#x27;);&#10;status.textContent="业务空间 ID 编辑未加载，请刷新页面重试。";&#10;if(!status.isConnected)content.prepend(status);&#10;&#125;;&#10;document.head.append(script);&#10;&#125;\">"}} />
