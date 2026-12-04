> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-Audio-Realtime 服务端事件

> Qwen-Audio-Realtime API 的服务端事件参考。所有服务端事件均包含 event_id （服务端自动生成）和 type （事件类型）公共字段。

<meta property="og:title" content="Qwen-Audio-Realtime 服务端事件" />

<style>/\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   font-size: 14px;   line-height: 1.75;   color: inherit; } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start;   scrollbar-gutter: stable;   overscroll-behavior: contain; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } .rkb-api .rkb-api-examples pre \{ max-height: none; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } .rkb-api .rkb-api-examples \[data-component-part="code-block-root"] \{   height: auto !important;   max-height: none !important; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);     max-height: calc(100vh - var(--rkb-api-top) - 24px);     max-height: calc(100dvh - var(--rkb-api-top) - 24px);     overflow: auto;   } } @media (max-height: 500px) \{   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } } @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } }</style>

<style>.rkb-api .rkb-api-children \{ margin-left: 0; padding-left: 0; border-left: 0; } @container rkb-api (max-width: 719px) \{   .rkb-api details > div \{ margin-left: 8px; margin-right: 8px; }   .rkb-api details > summary \{ padding-left: 8px; padding-right: 8px; } }</style>

<strong>用户指南</strong>：[实时语音对话（Qwen-Audio-Realtime）](https://help.aliyun.com/zh/model-studio/fun-audiochat-realtime)。如需了解事件交互时序，请参见[WebSocket 接入](/zh/model-studio/audio-realtime-websocket-access)。

<Note>
  本页为 Qwen-Audio-Realtime 的事件参考，事件定义以 WebSocket 接入为基础。AOQ、WebRTC 通过各自的数据通道收发模型事件，媒体通过媒体轨道传输。请先阅读[WebSocket 接入](/zh/model-studio/audio-realtime-websocket-access)、[WebRTC 接入](/zh/model-studio/audio-realtime-webrtc-access)或[AOQ 接入](/zh/model-studio/audio-realtime-aoq-access)。
</Note>

WebSocket SDK 用法参见 [Android SDK](/zh/model-studio/android-sdk-for-qwen-audio-realtime-service)、[iOS SDK](/zh/model-studio/ios-sdk-for-qwen-audio-realtime-service)和 [HarmonyOS SDK](/zh/model-studio/harmonyos-sdk-for-qwen-audio-realtime-service)。型号与协议选择参见[概述](/zh/model-studio/voice-conversation-api-references)。

## error <span id="fs66a1b1c1d2f" />

<strong>说明</strong>：请求错误或服务异常时返回。客户端错误（`invalid_request_error`）不中断连接；服务端错误（`server_error`）将终止连接。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `error`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>error</code><span className="rkb-api-type">object</span></div>

        错误的详细信息。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              错误类型，如 `invalid_request_error`（客户端错误）或 `server_error`（服务端错误）。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>code</code><span className="rkb-api-type">string</span></div>

              错误码。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>message</code><span className="rkb-api-type">string</span></div>

              错误信息。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>param</code><span className="rkb-api-type">string</span></div>

              与错误相关的参数。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "error",
          "error": {
              "type": "invalid_request_error",
              "code": "invalid_value",
              "message": "Cannot create response while another response is in progress.",
              "param": "response.create"
          }
      }
      ```
    </div>
  </div>
</div>

## session.created <span id="fs66b1c1d1e2g" />

<strong>说明</strong>：连接建立后服务端发送的首个事件，携带会话默认配置。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `session.created`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>session</code><span className="rkb-api-type">object</span></div>

        会话的配置信息。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

              固定为 `realtime.session`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span></div>

              使用的模型名称。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modalities</code><span className="rkb-api-type">array</span></div>

              模型输出模态设置。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span></div>

              模型生成音频的音色，为系统音色名称或声音复刻音色的 `voice_id`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>input\_audio\_transcription</code><span className="rkb-api-type">object</span></div>

              语音转录的配置。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span></div>

                    语音转录模型，如 `fun-asr`。
                  </div>
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>turn\_detection</code><span className="rkb-api-type">object</span></div>

              轮次检测（VAD）的配置。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              会话唯一标识符。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_KiKZC2zrhNsKFPZ5cTpyA",
          "type": "session.created",
          "session": {
              "object": "realtime.session",
              "model": "qwen-audio-3.1-realtime-plus",
              "modalities": ["text", "audio"],
              "voice": "longanqian_v3.1",
              "input_audio_transcription": {
                  "model": "fun-asr"
              },
              "turn_detection": {
                  "type": "server_vad",
                  "threshold": 0.5,
                  "silence_duration_ms": 800
              },
              "id": "sess_A1LbG2D63WELBSawRbpq8"
          }
      }
      ```
    </div>
  </div>
</div>

## session.updated <span id="fs66b2c2d2e3g" />

<strong>说明</strong>：收到 `session.update` 请求后，若处理成功，则返回此事件，携带更新后的完整会话配置；若出错，则返回 `error` 事件。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `session.updated`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>session</code><span className="rkb-api-type">object</span></div>

        更新后的完整会话配置信息。结构与 `session.created` 中的 session 对象一致。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_FMG6kiHbILCGiqXFPA98e",
          "type": "session.updated",
          "session": {
              "id": "sess_A1LbG2D63WELBSawRbpq8",
              "object": "realtime.session",
              "model": "pre-fun-realtime-audiochat-beta-3",
              "modalities": ["text", "audio"],
              "voice": "longanqian",
              "input_audio_transcription": {
                  "model": "fun-asr"
              },
              "turn_detection": {
                  "type": "smart_turn",
                  "threshold": 0.1,
                  "silence_duration_ms": 900
              }
          }
      }
      ```
    </div>
  </div>
</div>

## input\_audio\_buffer.speech\_started <span id="fs66c1d1e1f2h" />

<strong>说明</strong>：VAD 检测到语音开始（server\_vad / smart\_turn / smart\_turn\_v2 模式）。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `input_audio_buffer.speech_started`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>audio\_start\_ms</code><span className="rkb-api-type">integer</span></div>

        语音开始的时间戳（毫秒）。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        该段语音最终提交时将创建的 item 的 ID。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "input_audio_buffer.speech_started",
          "audio_start_ms": 1200,
          "item_id": "item_xxx"
      }
      ```
    </div>
  </div>
</div>

## input\_audio\_buffer.speech\_stopped <span id="fs66c2d2e2f3h" />

<strong>说明</strong>：VAD 检测到语音结束（server\_vad / smart\_turn / smart\_turn\_v2 模式）。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `input_audio_buffer.speech_stopped`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>audio\_end\_ms</code><span className="rkb-api-type">integer</span></div>

        语音结束的时间戳（毫秒）。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        将创建的用户消息项的 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>reason</code><span className="rkb-api-type">string</span></div>

        仅 smart\_turn / smart\_turn\_v2 模式返回此字段。取值为 `turn_invalid` 时表示当前 turn 被判定为无效轮（无语义内容），不会触发推理。有效轮次时不返回此字段。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "input_audio_buffer.speech_stopped",
          "audio_end_ms": 3400,
          "item_id": "item_xxx",
          "reason": "turn_invalid"
      }
      ```
    </div>
  </div>
</div>

## input\_audio\_buffer.committed <span id="fs66c3d3e3f4h" />

<strong>说明</strong>：音频缓冲已提交为用户消息（push-to-talk 的 commit 或 VAD 自动提交）。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `input_audio_buffer.committed`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>previous\_item\_id</code><span className="rkb-api-type">string</span></div>

        前一条对话项的 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        创建的用户消息项的 ID。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "input_audio_buffer.committed",
          "previous_item_id": "item_xxx",
          "item_id": "item_xxx"
      }
      ```
    </div>
  </div>
</div>

## input\_audio\_buffer.cleared <span id="fs66c4d4e4f5h" />

<strong>说明</strong>：音频缓冲已清空（仅 push-to-talk 模式）。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `input_audio_buffer.cleared`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "input_audio_buffer.cleared"
      }
      ```
    </div>
  </div>
</div>

## conversation.item.created <span id="fs66d1e1f1g2i" />

<strong>说明</strong>：新的对话项创建成功。用户音频提交、客户端手动创建或助手响应开始时触发。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `conversation.item.created`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>previous\_item\_id</code><span className="rkb-api-type">string</span></div>

        前一条对话项的 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item</code><span className="rkb-api-type">object</span></div>

        创建的对话项。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              对话项的唯一标识符。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

              固定为 `realtime.item`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              对话项类型：`message`（普通消息）或 `function_call`（函数调用）。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

              对话项状态，如 `in_progress`、`completed`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span></div>

              消息角色，如 `user`、`assistant`。仅 `message` 类型包含。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array</span></div>

              消息内容列表。仅 `message` 类型包含。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "conversation.item.created",
          "previous_item_id": "item_xxx",
          "item": {
              "id": "item_xxx",
              "object": "realtime.item",
              "type": "message",
              "status": "in_progress",
              "role": "assistant",
              "content": []
          }
      }
      ```
    </div>
  </div>
</div>

## conversation.item.deleted <span id="fs66d2e2f2g3i" />

<strong>说明</strong>：对话项已删除。客户端发送 `conversation.item.delete` 后返回此确认事件。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `conversation.item.deleted`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        已删除的对话项 ID。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "conversation.item.deleted",
          "item_id": "item_xxx"
      }
      ```
    </div>
  </div>
</div>

## conversation.item.retrieved <span id="fs66d3e3f3g4i" />

<strong>说明</strong>：查询对话项成功返回。客户端发送 `conversation.item.retrieve` 后返回此事件。音频类型 content 仅包含转写文本，不返回原始音频数据。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `conversation.item.retrieved`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item</code><span className="rkb-api-type">object</span></div>

        查询到的对话项完整信息。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              对话项的唯一标识符。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

              固定为 `realtime.item`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              对话项类型：`message`（普通消息）或 `function_call`（函数调用）。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span></div>

              消息角色，如 `user`、`assistant`。仅 `message` 类型包含。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array</span></div>

              消息内容列表。音频类型 content 仅包含转写文本，不返回原始音频数据。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "conversation.item.retrieved",
          "item": {
              "id": "item_xxx",
              "object": "realtime.item",
              "type": "message",
              "role": "user",
              "content": [
                  {
                      "type": "input_audio",
                      "transcript": "你好"
                  }
              ]
          }
      }
      ```
    </div>
  </div>
</div>

## conversation.item.input\_audio\_transcription.delta <span id="fs66e1f1g1h2j" />

<strong>说明</strong>：ASR 转写增量结果，在语音识别过程中流式返回。该事件不返回情绪（`emotion`）字段。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `conversation.item.input_audio_transcription.delta`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        关联的对话项 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        内容部分的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

        已确定的转写文本。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>stash</code><span className="rkb-api-type">string</span></div>

        尚未确定的暂存文本。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "conversation.item.input_audio_transcription.delta",
          "item_id": "item_xxx",
          "content_index": 0,
          "text": "你好",
          "stash": "世界"
      }
      ```
    </div>
  </div>
</div>

## conversation.item.input\_audio\_transcription.completed <span id="fs66e2f2g2h3j" />

<strong>说明</strong>：ASR 转写最终结果。转写文本会写入对应 item 的 `transcript` 字段。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `conversation.item.input_audio_transcription.completed`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        关联的对话项 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        内容部分的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>transcript</code><span className="rkb-api-type">string</span></div>

        完整的转写文本。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "conversation.item.input_audio_transcription.completed",
          "item_id": "item_xxx",
          "content_index": 0,
          "transcript": "你好世界"
      }
      ```
    </div>
  </div>
</div>

## conversation.item.input\_audio\_transcription.failed <span id="fs66e3f3g3h4j" />

<strong>说明</strong>：ASR 转写失败。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `conversation.item.input_audio_transcription.failed`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        关联的对话项 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        内容部分的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>error</code><span className="rkb-api-type">object</span></div>

        错误的详细信息。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              错误类型，如 `transcription_error`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>code</code><span className="rkb-api-type">string</span></div>

              错误码，如 `transcription_failed`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>message</code><span className="rkb-api-type">string</span></div>

              错误信息。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "conversation.item.input_audio_transcription.failed",
          "item_id": "item_xxx",
          "content_index": 0,
          "error": {
              "type": "transcription_error",
              "code": "transcription_failed",
              "message": "ASR transcription failed"
          }
      }
      ```
    </div>
  </div>
</div>

## conversation.item.ambient\_audio\_transcription.delta <span id="fs66e4f4g4h5j" />

<strong>说明</strong>：<strong>仅 smart\_turn / smart\_turn\_v2 模式。</strong>环境音频转写增量结果。当 VAD 检测到语音活动但语义判定为非有效轮次（如噪声、“嗯”、“啊”等无语义内容）时，将 ASR 识别结果以 ambient 事件透传给客户端。该事件不会关联到对话上下文中的任何 item，`item_id` 为独立生成的临时 ID。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `conversation.item.ambient_audio_transcription.delta`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        独立生成的临时 ID，不关联到对话上下文中的任何 item。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        内容部分的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

        已确定的转写文本。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>stash</code><span className="rkb-api-type">string</span></div>

        尚未确定的暂存文本。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "conversation.item.ambient_audio_transcription.delta",
          "item_id": "item_xxx",
          "content_index": 0,
          "text": "嗯",
          "stash": ""
      }
      ```
    </div>
  </div>
</div>

## conversation.item.ambient\_audio\_transcription.completed <span id="fs66e5f5g5h6j" />

<strong>说明</strong>：<strong>仅 smart\_turn / smart\_turn\_v2 模式。</strong>环境音频转写最终结果。与 delta 事件配对，表示一段环境音频的转写结束。该转写结果不会写入对话上下文。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `conversation.item.ambient_audio_transcription.completed`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        独立生成的临时 ID，不关联到对话上下文。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        内容部分的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>transcript</code><span className="rkb-api-type">string</span></div>

        完整的转写文本。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "conversation.item.ambient_audio_transcription.completed",
          "item_id": "item_xxx",
          "content_index": 0,
          "transcript": "嗯",
      }
      ```
    </div>
  </div>
</div>

## response.created <span id="fs66f1g1h1i2k" />

<strong>说明</strong>：一轮模型推理开始。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `response.created`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response</code><span className="rkb-api-type">object</span></div>

        响应对象。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              响应的唯一标识符。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

              固定为 `realtime.response`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

              响应状态，如 `in_progress`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modalities</code><span className="rkb-api-type">array</span></div>

              模型输出模态设置。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span></div>

              模型生成音频的音色，为系统音色名称或声音复刻音色的 `voice_id`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">array</span></div>

              响应的输出项列表，初始为空数组。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "response.created",
          "response": {
              "id": "resp_xxx",
              "object": "realtime.response",
              "status": "in_progress",
              "modalities": ["text", "audio"],
              "voice": "longanqian",
              "output": []
          }
      }
      ```
    </div>
  </div>
</div>

## response.output\_item.added <span id="fs66f2g2h2i3k" />

<strong>说明</strong>：响应中新增一个输出项。普通回复的输出项类型为 `message`；Function Calling 的输出项类型为 `function_call`。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `response.output_item.added`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        关联的响应 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        输出项在响应中的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item</code><span className="rkb-api-type">object</span></div>

        新增的输出项。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              输出项的唯一标识符。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

              固定为 `realtime.item`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              输出项类型：`message`（普通消息）或 `function_call`（函数调用）。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

              输出项状态，如 `in_progress`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span></div>

              消息角色，固定为 `assistant`。仅 `message` 类型包含。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array</span></div>

              消息内容列表。仅 `message` 类型包含。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      <Tabs>
        <Tab title="普通消息事件">
          ```json
          {
              "event_id": "event_xxx",
              "type": "response.output_item.added",
              "response_id": "resp_xxx",
              "output_index": 0,
              "item": {
                  "id": "item_xxx",
                  "object": "realtime.item",
                  "type": "message",
                  "status": "in_progress",
                  "role": "assistant",
                  "content": []
              }
          }
          ```
        </Tab>

        <Tab title="Function Call item 片段">
          Function Call 输出项示例：

          当输出项为函数调用时，`response.output_item.added` / `conversation.item.created` / `response.output_item.done` 中的 `item` 结构如下：

          ```json
          {
              "id": "item_xxx",
              "object": "realtime.item",
              "type": "function_call",
              "status": "completed",
              "call_id": "call_xxx",
              "name": "get_weather",
              "arguments": "{\"city\":\"杭州\"}"
          }
          ```
        </Tab>
      </Tabs>

      <Note>
        一轮响应可包含多个 `function_call`，也可能同时包含普通 `message` 输出和 `function_call` 输出。Function Call 部分不会送入 TTS 播报。
      </Note>
    </div>
  </div>
</div>

## response.content\_part.added <span id="fs66f3g3h3i4k" />

<strong>说明</strong>：输出项中新增一个内容部分。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `response.content_part.added`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        关联的响应 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        关联的输出项 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        输出项在响应中的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        内容部分在输出项中的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>part</code><span className="rkb-api-type">object</span></div>

        新增的内容部分。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              内容类型，如 `audio`、`text`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

              文本内容，初始为空字符串。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "response.content_part.added",
          "response_id": "resp_xxx",
          "item_id": "item_xxx",
          "output_index": 0,
          "content_index": 0,
          "part": {
              "type": "audio",
              "text": ""
          }
      }
      ```
    </div>
  </div>
</div>

## response.text.delta <span id="fs66g1h1i1j2l" />

<strong>说明</strong>：纯文本模式下的文本增量事件，流式返回文本片段。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `response.text.delta`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        关联的响应 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        关联的输出项 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        输出项在响应中的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        内容部分在输出项中的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>delta</code><span className="rkb-api-type">string</span></div>

        文本增量片段。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "response.text.delta",
          "response_id": "resp_xxx",
          "item_id": "item_xxx",
          "output_index": 0,
          "content_index": 0,
          "delta": "你好"
      }
      ```
    </div>
  </div>
</div>

## response.text.done <span id="fs66sp02a1b2d" />

<strong>说明</strong>：纯文本模式下的文本输出完成事件。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `response.text.done`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        关联的响应 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        关联的输出项 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        输出项在响应中的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        内容部分在输出项中的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

        完整的文本输出。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "response.text.done",
          "response_id": "resp_xxx",
          "item_id": "item_xxx",
          "output_index": 0,
          "content_index": 0,
          "text": "你好，有什么可以帮助你的吗？"
      }
      ```
    </div>
  </div>
</div>

## response.audio\_transcript.delta <span id="fs66g2h2i2j3l" />

<strong>说明</strong>：音频模式下的文字字幕增量事件，流式返回字幕片段。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `response.audio_transcript.delta`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        关联的响应 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        关联的输出项 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        输出项在响应中的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        内容部分在输出项中的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>delta</code><span className="rkb-api-type">string</span></div>

        字幕增量片段。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "response.audio_transcript.delta",
          "response_id": "resp_xxx",
          "item_id": "item_xxx",
          "output_index": 0,
          "content_index": 0,
          "delta": "你好"
      }
      ```
    </div>
  </div>
</div>

## response.audio\_transcript.done <span id="fs66sp04a1b2d" />

<strong>说明</strong>：音频模式下的字幕输出完成事件。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `response.audio_transcript.done`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        关联的响应 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        关联的输出项 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        输出项在响应中的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        内容部分在输出项中的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>transcript</code><span className="rkb-api-type">string</span></div>

        完整的字幕文本。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "response.audio_transcript.done",
          "response_id": "resp_xxx",
          "item_id": "item_xxx",
          "output_index": 0,
          "content_index": 0,
          "transcript": "你好，有什么可以帮助你的吗？"
      }
      ```
    </div>
  </div>
</div>

## response.audio.delta <span id="fs66g3h3i3j4l" />

<strong>说明</strong>：WebSocket 接入时，音频模式下的音频数据增量事件。`delta` 字段为 Base64 编码的 PCM 音频数据。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `response.audio.delta`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        关联的响应 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        关联的输出项 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        输出项在响应中的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        内容部分在输出项中的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>delta</code><span className="rkb-api-type">string</span></div>

        Base64 编码的 PCM 音频数据片段。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "response.audio.delta",
          "response_id": "resp_xxx",
          "item_id": "item_xxx",
          "output_index": 0,
          "content_index": 0,
          "delta": "<base64 编码的音频数据>"
      }
      ```
    </div>
  </div>
</div>

## response.audio.done <span id="fs66sp06a1b2d" />

<strong>说明</strong>：音频模式下的音频输出完成事件，不包含音频数据。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `response.audio.done`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        关联的响应 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        关联的输出项 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        输出项在响应中的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        内容部分在输出项中的索引。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "response.audio.done",
          "response_id": "resp_xxx",
          "item_id": "item_xxx",
          "output_index": 0,
          "content_index": 0
      }
      ```
    </div>
  </div>
</div>

## response.content\_part.done <span id="fs66h1i1j1k2m" />

<strong>说明</strong>：输出项中的内容部分输出完成。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `response.content_part.done`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        关联的响应 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        关联的输出项 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        输出项在响应中的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        内容部分在输出项中的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>part</code><span className="rkb-api-type">object</span></div>

        完成的内容部分。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              内容类型，如 `audio`、`text`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

              文本内容或音频字幕文本。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "response.content_part.done",
          "response_id": "resp_xxx",
          "item_id": "item_xxx",
          "output_index": 0,
          "content_index": 0,
          "part": {
              "type": "audio",
              "text": "你好，有什么可以帮助你的吗？"
          }
      }
      ```
    </div>
  </div>
</div>

## response.output\_item.done <span id="fs66h2i2j2k3m" />

<strong>说明</strong>：响应中的输出项输出完成。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `response.output_item.done`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        关联的响应 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        输出项在响应中的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item</code><span className="rkb-api-type">object</span></div>

        完成的输出项完整信息。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              输出项的唯一标识符。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

              固定为 `realtime.item`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              输出项类型：`message`（普通消息）或 `function_call`（函数调用）。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

              输出项状态，如 `completed`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span></div>

              消息角色，固定为 `assistant`。仅 `message` 类型包含。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array</span></div>

              消息内容列表。仅 `message` 类型包含。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "response.output_item.done",
          "response_id": "resp_xxx",
          "output_index": 0,
          "item": {
              "id": "item_xxx",
              "object": "realtime.item",
              "type": "message",
              "status": "completed",
              "role": "assistant",
              "content": [
                  {
                      "type": "text",
                      "text": "你好，有什么可以帮助你的吗？"
                  }
              ]
          }
      }
      ```
    </div>
  </div>
</div>

## response.function\_call\_arguments.delta <span id="fs66i1j1k1l2n" />

<strong>说明</strong>：Function Calling 参数增量。模型决定调用工具时，服务端会先发送 `response.output_item.added`（`item.type=function_call`）和对应的 `conversation.item.created`，随后通过本事件流式输出参数片段。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `response.function_call_arguments.delta`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        关联的响应 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        关联的输出项 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        输出项在响应中的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>call\_id</code><span className="rkb-api-type">string</span></div>

        函数调用的唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>delta</code><span className="rkb-api-type">string</span></div>

        函数调用参数的增量片段（JSON 字符串片段）。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "response.function_call_arguments.delta",
          "response_id": "resp_xxx",
          "item_id": "item_xxx",
          "output_index": 0,
          "call_id": "call_xxx",
          "delta": "{\"city"
      }
      ```
    </div>
  </div>
</div>

## response.function\_call\_arguments.done <span id="fs66i2j2k2l3n" />

<strong>说明</strong>：Function Calling 参数输出完成。收到该事件后，客户端应执行对应工具，并通过 `conversation.item.create` 写入 `function_call_output`，随后发送 `response.create` 触发二轮推理。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `response.function_call_arguments.done`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        关联的响应 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        关联的输出项 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        输出项在响应中的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>call\_id</code><span className="rkb-api-type">string</span></div>

        函数调用的唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

        调用的函数名称。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>arguments</code><span className="rkb-api-type">string</span></div>

        完整的函数调用参数（JSON 字符串）。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "response.function_call_arguments.done",
          "response_id": "resp_xxx",
          "item_id": "item_xxx",
          "output_index": 0,
          "call_id": "call_xxx",
          "name": "get_weather",
          "arguments": "{\"city\":\"杭州\"}"
      }
      ```
    </div>
  </div>
</div>

## response.done <span id="fs66j1k1l1m2o" />

<strong>说明</strong>：一轮推理完成。`status` 表示结束原因。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `response.done`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response</code><span className="rkb-api-type">object</span></div>

        完整的响应对象。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              响应的唯一标识符。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

              固定为 `realtime.response`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

              响应的结束状态。可选值：

              - `completed`：正常完成。
              - `cancelled`：被打断取消。`status_details.reason` 为 `turn_detected`（VAD 打断）或 `client_cancelled`（客户端取消）。
              - `failed`：LLM 或 TTS 错误。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>status\_details</code><span className="rkb-api-type">object</span></div>

              状态详情，仅在 `cancelled` 或 `failed` 时存在。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                    状态类型，如 `cancelled`。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>reason</code><span className="rkb-api-type">string</span></div>

                    取消原因：`turn_detected`（VAD 打断）或 `client_cancelled`（客户端取消）。
                  </div>
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modalities</code><span className="rkb-api-type">array</span></div>

              模型输出模态设置。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span></div>

              模型生成音频的音色，为系统音色名称或声音复刻音色的 `voice_id`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">array</span></div>

              响应的输出项列表，包含完整的 item 对象。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object</span></div>

              本次响应的 Token 消耗信息。仅在 `status` 为 `completed` 时返回。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>total\_tokens</code><span className="rkb-api-type">integer</span></div>

                    本次响应消耗的总 Token 数。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>input\_tokens</code><span className="rkb-api-type">integer</span></div>

                    输入 Token 数。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>output\_tokens</code><span className="rkb-api-type">integer</span></div>

                    输出 Token 数。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>input\_tokens\_details</code><span className="rkb-api-type">object</span></div>

                    输入 Token 的分项详情，包含 `text_tokens`（文本 Token 数）和 `audio_tokens`（音频 Token 数，仅在使用音频模态时存在）。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>output\_tokens\_details</code><span className="rkb-api-type">object</span></div>

                    输出 Token 的分项详情，包含 `text_tokens`（文本 Token 数）和 `audio_tokens`（音频 Token 数，仅在使用音频模态时存在）。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>plugins</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

                    插件使用计量信息。启用联网搜索（`enable_search`）时返回。

                    <div className="rkb-api-children">
                      <Accordion title="属性">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>search</code><span className="rkb-api-type">object</span></div>

                          联网搜索计量信息。

                          <div className="rkb-api-children">
                            <Accordion title="属性">
                              <div className="rkb-api-field">
                                <div className="rkb-api-field-head"><code>count</code><span className="rkb-api-type">integer</span></div>

                                搜索次数。
                              </div>

                              <div className="rkb-api-field">
                                <div className="rkb-api-field-head"><code>strategy</code><span className="rkb-api-type">string</span></div>

                                搜索策略。
                              </div>
                            </Accordion>
                          </div>
                        </div>
                      </Accordion>
                    </div>
                  </div>
                </Accordion>
              </div>
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      <Tabs>
        <Tab title="正常完成">
          ```json expandable
          {
              "event_id": "event_xxx",
              "type": "response.done",
              "response": {
                  "id": "resp_xxx",
                  "object": "realtime.response",
                  "status": "completed",
                  "modalities": ["text", "audio"],
                  "voice": "longanqian",
                  "output": [
                      {
                          "id": "item_xxx",
                          "object": "realtime.item",
                          "type": "message",
                          "status": "completed",
                          "role": "assistant",
                          "content": [
                              {
                                  "type": "audio",
                                  "transcript": "你好，有什么可以帮助你的吗？"
                              }
                          ]
                      }
                  ],
                  "usage": {
                      "total_tokens": 377,
                      "input_tokens": 336,
                      "output_tokens": 41,
                      "input_tokens_details": {
                          "text_tokens": 228,
                          "audio_tokens": 108
                      },
                      "output_tokens_details": {
                          "text_tokens": 9,
                          "audio_tokens": 32
                      }
                  }
              }
          }
          ```
        </Tab>

        <Tab title="被打断取消">
          ```json
          {
              "event_id": "event_xxx",
              "type": "response.done",
              "response": {
                  "id": "resp_xxx",
                  "status": "cancelled",
                  "status_details": {
                      "type": "cancelled",
                      "reason": "turn_detected"
                  }
              }
          }
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## voiceprint\_audio\_list.in\_progress <span id="fs66vp1a1b2d" />

<strong>说明</strong>：声纹注册流程异步进行中。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `voiceprint_audio_list.in_progress`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        声纹注册任务的唯一标识符。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_PaEcN7CCrlhE8q4MM2yND",
          "type": "voiceprint_audio_list.in_progress",
          "item_id": "vp_Y12cA986j1KZ9O9YmAXOA"
      }
      ```
    </div>
  </div>
</div>

## voiceprint\_audio\_list.completed <span id="fs66vp2a1b2d" />

<strong>说明</strong>：声纹注册流程已完成。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `voiceprint_audio_list.completed`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        声纹注册任务的唯一标识符。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_PaEcN7CCrlhE8q4MM2yND",
          "type": "voiceprint_audio_list.completed",
          "item_id": "vp_Y12cA986j1KZ9O9YmAXOA"
      }
      ```
    </div>
  </div>
</div>

## voiceprint\_audio\_list.failed <span id="fs66vp3a1b2d" />

<strong>说明</strong>：声纹注册失败，不阻塞正常对话调用。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为 `voiceprint_audio_list.failed`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        声纹注册任务的唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>reason</code><span className="rkb-api-type">string</span></div>

        失败原因描述。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_PaEcN7CCrlhE8q4MM2yND",
          "type": "voiceprint_audio_list.failed",
          "item_id": "vp_Y12cA986j1KZ9O9YmAXOA",
          "reason": ""
      }
      ```
    </div>
  </div>
</div>
