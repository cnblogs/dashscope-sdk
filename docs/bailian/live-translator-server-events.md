> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-LiveTranslate-Realtime 服务端事件

> 本文介绍千问实时语音/音视频翻译 API 的服务端事件，包括事件类型、参数和示例。

<meta property="og:title" content="Qwen-LiveTranslate-Realtime 服务端事件" />

<style>/\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   font-size: 14px;   line-height: 1.75;   color: inherit; } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start;   scrollbar-gutter: stable;   overscroll-behavior: contain; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } .rkb-api .rkb-api-examples pre \{ max-height: none; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } .rkb-api .rkb-api-examples \[data-component-part="code-block-root"] \{   height: auto !important;   max-height: none !important; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);     max-height: calc(100vh - var(--rkb-api-top) - 24px);     max-height: calc(100dvh - var(--rkb-api-top) - 24px);     overflow: auto;   } } @media (max-height: 500px) \{   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } } @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } }</style>

<style>.rkb-api .rkb-api-children \{ margin-left: 0; padding-left: 0; border-left: 0; } @container rkb-api (max-width: 719px) \{   .rkb-api details > div \{ margin-left: 8px; margin-right: 8px; }   .rkb-api details > summary \{ padding-left: 8px; padding-right: 8px; } }</style>

> 相关文档：[实时语音/音视频翻译-千问](/zh/model-studio/qwen3-5-livetranslate-flash-realtime)。

<Note>
  本页为 Qwen-LiveTranslate-Realtime 的事件参考，事件定义以 WebSocket 接入为基础。AOQ、WebRTC 通过各自的数据通道收发模型事件，媒体通过媒体轨道传输。请先阅读[WebSocket 接入](/zh/model-studio/livetranslate-realtime-websocket-access)、[WebRTC 接入](/zh/model-studio/livetranslate-realtime-webrtc-access)或[AOQ 接入](/zh/model-studio/livetranslate-realtime-aoq-access)。
</Note>

WebSocket SDK 用法参见 [Python SDK](/zh/model-studio/realtime-websocket-python-sdk-qwen-livetranslate-realtime)和 [Java SDK](/zh/model-studio/qwen-livetranslate-java-sdk)。型号与协议选择参见[概述](/zh/model-studio/live-translator-api)。

## error <span id="9e1059c1d3tcx" />

服务端返回的错误信息。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`error`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>error</code><span className="rkb-api-type">object</span></div>

        错误的详细信息。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              错误类型。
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

              与错误相关的参数，如`session.modalities`。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "event_id": "event_RoUu4T8yExPMI37GKwaOC",
        "type": "error",
        "error": {
          "type": "invalid_request_error",
          "code": "invalid_value",
          "message": "Invalid modalities: ['audio']. Supported combinations are: ['text'] and ['audio', 'text'].",
          "param": "session.modalities"
        }
      }
      ```
    </div>
  </div>
</div>

## session.created <span id="39689ed6e90ag" />

客户端连接后，服务端返回的第一个事件，包含本次连接的默认配置信息。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`session.created`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>session</code><span className="rkb-api-type">object</span></div>

        会话的配置。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              会话的唯一标识符。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

              固定为`realtime.session`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span></div>

              使用的模型。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>input\_modalities</code><span className="rkb-api-type">array</span></div>

              适用于 `qwen3.8-livetranslate-flash-realtime`。输入模态，例如 `["audio"]`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output\_modalities</code><span className="rkb-api-type">array</span></div>

              适用于 `qwen3.8-livetranslate-flash-realtime`。输出模态：`["text"]` 或 `["text", "audio"]`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>audio</code><span className="rkb-api-type">object</span></div>

              适用于 `qwen3.8-livetranslate-flash-realtime`。音频输入与输出配置。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>input</code><span className="rkb-api-type">object</span></div>

                    <div className="rkb-api-children">
                      <Accordion title="属性">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>format</code><span className="rkb-api-type">object</span></div>

                          输入格式。`type` 默认值为 `pcm`，`sample_rate` 默认值为 `16000`（Hz）。
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>turn\_detection</code><span className="rkb-api-type">object</span></div>

                          断句配置。默认 `type` 为 `speaker_detection`，`threshold` 为 `0.5`，`silence_duration_ms` 为 `1000`。
                        </div>
                      </Accordion>
                    </div>
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">object</span></div>

                    <div className="rkb-api-children">
                      <Accordion title="属性">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>format</code><span className="rkb-api-type">object</span></div>

                          会话的默认输出格式。`type` 为 `pcm`，`sample_rate` 为 `24000`（Hz）。
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span></div>

                          输出音色，默认值为 `Tina`。
                        </div>
                      </Accordion>
                    </div>
                  </div>
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modalities</code><span className="rkb-api-type">array</span></div>

              适用于 `qwen3.5-livetranslate-flash-realtime` 等模型。

              模型输出模态设置。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span></div>

              适用于 `qwen3.5-livetranslate-flash-realtime` 等模型。

              模型生成音频的音色。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>input\_audio\_format</code><span className="rkb-api-type">string</span></div>

              适用于 `qwen3.5-livetranslate-flash-realtime` 等模型。

              输入音频的格式，默认为`pcm`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>sample\_rate</code><span className="rkb-api-type">integer</span></div>

              适用于 `qwen3.5-livetranslate-flash-realtime` 等模型。

              输入音频的采样率，单位为Hz。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output\_audio\_format</code><span className="rkb-api-type">string</span></div>

              适用于 `qwen3.5-livetranslate-flash-realtime` 等模型。

              输出音频的格式，默认为`pcm`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>turn\_detection</code><span className="rkb-api-type">object</span></div>

              适用于 `qwen3.5-livetranslate-flash-realtime` 等模型。

              VAD（语音活动检测）配置。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>translation</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

              翻译配置。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>language</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

                    设置的翻译目标语种。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>corpus</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

                    热词配置，用于提升特定词汇的翻译准确性。

                    <div className="rkb-api-children">
                      <Accordion title="属性">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>phrases</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

                          热词映射表。key 为源语言词汇，value 为目标语言对应翻译，参见[支持的语种](/zh/model-studio/qwen3-5-livetranslate-flash-realtime#4ffd192226f0s) 。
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
        <Tab title="qwen3.8-livetranslate-flash-realtime">
          适用于 `qwen3.8-livetranslate-flash-realtime`。

          ```json
          {
            "event_id": "event_example",
            "type": "session.created",
            "session": {
              "id": "sess_example",
              "object": "realtime.session",
              "model": "qwen3.8-livetranslate-flash-realtime",
              "input_modalities": [
                "audio"
              ],
              "output_modalities": [
                "text",
                "audio"
              ],
              "audio": {
                "input": {
                  "format": {
                    "type": "pcm",
                    "sample_rate": 16000
                  },
                  "turn_detection": {
                    "type": "speaker_detection",
                    "threshold": 0.5,
                    "silence_duration_ms": 1000
                  }
                },
                "output": {
                  "format": {
                    "type": "pcm",
                    "sample_rate": 24000
                  },
                  "voice": "Tina"
                }
              },
              "translation": {
                "language": "en"
              }
            }
          }
          ```
        </Tab>

        <Tab title="qwen3.5-livetranslate-flash-realtime">
          `qwen3.5-livetranslate-flash-realtime` 示例：

          ```json expandable
          {
              "event_id": "event_QxBGpjBDmDDQQWDtrqBKB",
              "type": "session.created",
              "session": {
                  "id": "sess_OozZ1vtbPt2muDflHODIH",
                  "object": "realtime.session",
                  "model": "qwen3.5-livetranslate-flash-realtime",
                  "modalities": [
                      "text",
                      "audio"
                  ],
                  "voice": "Cherry",
                  "input_audio_format": "pcm",
                  "sample_rate": 16000,
                  "output_audio_format": "pcm",
                  "turn_detection": {
                      "type": "server_vad",
                      "threshold": 0.2,
                      "silence_duration_ms": 1000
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
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## session.updated <span id="424ef2e774q9p" />

收到用户的 `session.update` 请求后，若处理成功，则返回此事件；若出错，则返回 `error` 事件。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`session.updated`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>session</code><span className="rkb-api-type">object</span></div>

        会话的配置。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              会话的唯一标识符。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

              固定为`realtime.session`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span></div>

              使用的模型。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>input\_modalities</code><span className="rkb-api-type">array</span></div>

              适用于 `qwen3.8-livetranslate-flash-realtime`。输入模态，例如 `["audio"]`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output\_modalities</code><span className="rkb-api-type">array</span></div>

              适用于 `qwen3.8-livetranslate-flash-realtime`。输出模态：`["text"]` 或 `["text", "audio"]`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>audio</code><span className="rkb-api-type">object</span></div>

              适用于 `qwen3.8-livetranslate-flash-realtime`。音频输入与输出配置。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>input</code><span className="rkb-api-type">object</span></div>

                    <div className="rkb-api-children">
                      <Accordion title="属性">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>format</code><span className="rkb-api-type">object</span></div>

                          输入格式。`type` 默认值为 `pcm`，`sample_rate` 默认值为 `16000`（Hz）。
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>turn\_detection</code><span className="rkb-api-type">object</span></div>

                          断句配置。默认 `type` 为 `speaker_detection`，`threshold` 为 `0.5`，`silence_duration_ms` 为 `1000`。
                        </div>
                      </Accordion>
                    </div>
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">object</span></div>

                    <div className="rkb-api-children">
                      <Accordion title="属性">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>format</code><span className="rkb-api-type">object</span></div>

                          会话的输出格式配置。收到 [response.audio.delta](#a25cc50a15car) 后，按 PCM 24 kHz 播放译音。
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span></div>

                          输出音色，默认值为 `Tina`。
                        </div>
                      </Accordion>
                    </div>
                  </div>
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modalities</code><span className="rkb-api-type">array</span></div>

              适用于 `qwen3.5-livetranslate-flash-realtime` 等模型。

              模型输出模态设置。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span></div>

              适用于 `qwen3.5-livetranslate-flash-realtime` 等模型。

              模型生成音频的音色。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>sample\_rate</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">（可选）</span></div>

              适用于 `qwen3.5-livetranslate-flash-realtime` 等模型。

              输入音频的采样率。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>input\_audio\_format</code><span className="rkb-api-type">string</span></div>

              适用于 `qwen3.5-livetranslate-flash-realtime` 等模型。

              输入音频的格式，固定为`pcm`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output\_audio\_format</code><span className="rkb-api-type">string</span></div>

              适用于 `qwen3.5-livetranslate-flash-realtime` 等模型。

              输出音频的格式，固定为`pcm`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>input\_audio\_transcription</code><span className="rkb-api-type">object</span></div>

              适用于 `qwen3.5-livetranslate-flash-realtime` 等模型。

              输入音频转录配置。仅在会话配置了`input_audio_transcription.model`参数时返回。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span></div>

                    语音识别模型。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>language</code><span className="rkb-api-type">string</span></div>

                    设置的语音识别语种。
                  </div>
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>turn\_detection</code><span className="rkb-api-type">object</span></div>

              适用于 `qwen3.5-livetranslate-flash-realtime` 等模型。

              VAD（语音活动检测）配置。Manual 模式下（客户端在`session.update`中将该参数设为`null`）不返回此字段。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                    VAD 类型，固定为`server_vad`。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>threshold</code><span className="rkb-api-type">float</span></div>

                    VAD 检测灵敏度。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>prefix\_padding\_ms</code><span className="rkb-api-type">integer</span></div>

                    语音开始前保留的音频时长（毫秒），避免丢失语音起始部分。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>silence\_duration\_ms</code><span className="rkb-api-type">integer</span></div>

                    语音结束后需保持静音的最短时长（毫秒），超过该时长即判定语音结束。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>create\_response</code><span className="rkb-api-type">boolean</span></div>

                    VAD 检测到语音结束后，是否自动触发翻译响应。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>interrupt\_response</code><span className="rkb-api-type">boolean</span></div>

                    VAD 检测到新一轮语音开始时，是否打断当前正在生成的翻译响应。
                  </div>
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>translation</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

              翻译配置。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>language</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">（可选）</span></div>

                    设置的翻译目标语种。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>corpus</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

                    热词配置，用于提升特定词汇的翻译准确性。

                    <div className="rkb-api-children">
                      <Accordion title="属性">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>phrases</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">（可选）</span></div>

                          热词映射表。key 为源语言词汇，value 为目标语言对应翻译。
                        </div>
                      </Accordion>
                    </div>
                  </div>
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enable\_voice\_clone</code><span className="rkb-api-type">boolean</span></div>

              是否启用声音复刻。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice\_clone\_options</code><span className="rkb-api-type">object</span></div>

              声音复刻控制参数，仅在`enable_voice_clone`为`true`时返回。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>frequency</code><span className="rkb-api-type">string</span></div>

                    音色复刻频率。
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
        <Tab title="qwen3.8-livetranslate-flash-realtime">
          适用于 `qwen3.8-livetranslate-flash-realtime`。

          ```json
          {
            "event_id": "event_example",
            "type": "session.updated",
            "session": {
              "id": "sess_example",
              "object": "realtime.session",
              "model": "qwen3.8-livetranslate-flash-realtime",
              "input_modalities": [
                "audio"
              ],
              "output_modalities": [
                "text",
                "audio"
              ],
              "audio": {
                "input": {
                  "format": {
                    "type": "pcm",
                    "sample_rate": 16000
                  },
                  "turn_detection": {
                    "type": "speaker_detection",
                    "threshold": 0.5,
                    "silence_duration_ms": 1000
                  }
                },
                "output": {
                  "format": {
                    "type": "pcm",
                    "sample_rate": 24000
                  },
                  "voice": "Tina"
                }
              },
              "translation": {
                "language": "en"
              }
            }
          }
          ```
        </Tab>

        <Tab title="qwen3.5-livetranslate-flash-realtime">
          `qwen3.5-livetranslate-flash-realtime` 示例：

          ```json expandable
          {
              "event_id": "event_QxBGpjBDmDDQQWDtrqBKB",
              "type": "session.updated",
              "session": {
                  "id": "sess_OozZ1vtbPt2muDflHODIH",
                  "object": "realtime.session",
                  "model": "qwen3.5-livetranslate-flash-realtime",
                  "modalities": [
                      "text",
                      "audio"
                  ],
                  "voice": "Ethan",
                  "sample_rate": 16000,
                  "input_audio_format": "pcm",
                  "output_audio_format": "pcm",
                  "input_audio_transcription": {
                      "model": "qwen3-asr-flash-realtime",
                      "language": "zh"
                  },
                  "turn_detection": {
                      "type": "server_vad",
                      "threshold": 0.2,
                      "prefix_padding_ms": 300,
                      "silence_duration_ms": 1000,
                      "create_response": true,
                      "interrupt_response": true
                  },
                  "translation": {
                     "language": "en",
                     "corpus": {
                         "phrases": {
                             "人工智能": "Artificial Intelligence",
                             "机器学习": "Machine Learning"
                         }
                     }
                  },
                  "enable_voice_clone": true,
                  "voice_clone_options": {
                      "frequency": "once"
                  }
              }
          }
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## session.finished <span id="5369266402pgb" />

会话结束事件，表示当前会话中，所有音频翻译已完成。

该事件在客户端发送 [session.finish](/zh/model-studio/live-translator-client-events#f8075550b26jf) 后返回。客户端收到该事件后，如需播放剩余译音，应先完成本地播放，再主动断开连接。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`session.finished`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "session.finished"
      }
      ```
    </div>
  </div>
</div>

## response.created <span id="38033afc582r1" />

当服务端生成新的模型响应时，会返回此事件。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`response.created`。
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
              <div className="rkb-api-field-head"><code>conversation\_id</code><span className="rkb-api-type">string</span></div>

              当前会话的唯一标识符。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

              对象类型，此事件下固定为`realtime.response`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

              响应状态，取值范围：

              - `completed`（已完成）
              - `failed`（失败）
              - `in_progress`（进行中）
              - `incomplete`（不完整）
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modalities</code><span className="rkb-api-type">array</span></div>

              响应的模态。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span></div>

              模型生成音频的音色。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output\_audio\_format</code><span className="rkb-api-type">string</span></div>

              输出音频的格式。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">string</span></div>

              此事件下目前为空。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_L8hHVI5jYis6BzAjnPWJh",
          "type": "response.created",
          "response": {
              "id": "resp_P79OOMs8LnrXVpiIHUCKR",
              "object": "realtime.response",
              "conversation_id": "conv_UFClXtYkRkFXrs48y8pmK",
              "status": "in_progress",
              "modalities": [
                  "text",
                  "audio"
              ],
              "voice": "Cherry",
              "output_audio_format": "pcm16",
              "output": []
          }
      }
      ```
    </div>
  </div>
</div>

## response.done <span id="f2333c777d9s4" />

响应生成完成后，服务端会返回此事件。事件中的 `response` 对象包含除原始音频数据外的全部输出项。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`response.done`。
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
              <div className="rkb-api-field-head"><code>conversation\_id</code><span className="rkb-api-type">string</span></div>

              当前会话的唯一标识符。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

              对象类型，此事件下固定为`realtime.response`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

              响应的状态。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modalities</code><span className="rkb-api-type">array</span></div>

              响应的模态。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span></div>

              模型生成音频的音色。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output\_audio\_format</code><span className="rkb-api-type">string</span></div>

              输出音频的格式。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">object</span></div>

              响应的输出。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

                    响应输出的唯一标识符。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                    输出项的类型，当前固定为`message`。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

                    输出项的对象类型，当前固定为`realtime.item`。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

                    输出项的状态。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span></div>

                    输出项的角色。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array</span></div>

                    输出项的内容。

                    <div className="rkb-api-children">
                      <Accordion title="属性">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                          输出内容的类型。输出为纯文本时，为`text`；输出包含音频时，为`audio`。
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

                          输出的文本内容。
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>transcript</code><span className="rkb-api-type">string</span></div>

                          音频转录为文字后的内容。
                        </div>
                      </Accordion>
                    </div>
                  </div>
                </Accordion>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object</span></div>

              会话截至当前响应的累计 Token 用量。每次 `response.done` 都会返回当前累计值。统计整个会话时，取最后一次的 `usage`，无需将各次结果相加。

              <div className="rkb-api-children">
                <Accordion title="属性">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>total\_tokens</code><span className="rkb-api-type">integer</span></div>

                    输入与输出 Token 总数，即 `input_tokens` 与 `output_tokens` 之和。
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

                    输入 Token 的分类统计。

                    <div className="rkb-api-children">
                      <Accordion title="属性">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>text\_tokens</code><span className="rkb-api-type">integer</span></div>

                          模型固定系统提示词中的文本 Token 数，不计费。
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>audio\_tokens</code><span className="rkb-api-type">integer</span></div>

                          输入音频 Token 数。
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>video\_tokens</code><span className="rkb-api-type">integer</span></div>

                          输入图片 Token 数，按图片输入计费。
                        </div>
                      </Accordion>
                    </div>
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>output\_tokens\_details</code><span className="rkb-api-type">object</span></div>

                    输出 Token 的分类统计。

                    <div className="rkb-api-children">
                      <Accordion title="属性">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>text\_tokens</code><span className="rkb-api-type">integer</span></div>

                          输出文本 Token 数。
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>audio\_tokens</code><span className="rkb-api-type">integer</span></div>

                          输出音频 Token 数。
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
      ```json expandable
      {
        "event_id": "event_CNea8oXNipVanSg2VIzkO",
        "type": "response.done",
        "response": {
          "id": "resp_TfhYTqej692vsGA2jNEtH",
          "object": "realtime.response",
          "conversation_id": "conv_ZtyLfKVm8XqLwYRlsuDih",
          "status": "completed",
          "modalities": [
            "text",
            "audio"
          ],
          "voice": "Cherry",
          "output_audio_format": "pcm16",
          "output": [
            {
              "id": "item_MKtkMwN9RtcyE9eJShyWy",
              "object": "realtime.item",
              "type": "message",
              "status": "completed",
              "role": "assistant",
              "content": [
                {
                  "type": "audio",
                  "transcript": "Hello? "
                }
              ]
            }
          ],
          "usage": {
            "total_tokens": 56,
            "input_tokens": 47,
            "output_tokens": 9,
            "input_tokens_details": {
              "text_tokens": 20,
              "audio_tokens": 27
            },
            "output_tokens_details": {
              "text_tokens": 2,
              "audio_tokens": 7
            }
          }
        }
      }
      ```
    </div>
  </div>
</div>

## response.text.delta <span id="text-delta" />

适用于 `qwen3.8-livetranslate-flash-realtime`。 仅输出文本时，返回译文的新增文本片段。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        `response.text.delta`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        响应 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        消息 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        输出项索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        内容片段索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>delta</code><span className="rkb-api-type">string</span></div>

        本次新增的文本片段。按接收顺序累加，不覆盖已收到的文本。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "event_id": "event_example",
        "type": "response.text.delta",
        "response_id": "resp_example",
        "item_id": "item_example",
        "output_index": 0,
        "content_index": 0,
        "delta": "Hello"
      }
      ```
    </div>
  </div>
</div>

## response.text.text <span id="0c54be63e0c3w" />

适用于 `qwen3.5-livetranslate-flash-realtime` 等模型。 使用 `qwen3.8-livetranslate-flash-realtime` 时，请处理 [response.text.delta](#text-delta) 事件。

当输出模态仅包含文本，且模型增量生成新的文本时，服务端将返回此事件。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`response.text.text`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

        返回的增量文本。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        回复的ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        消息项ID，可以关联同一个消息项。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>stash</code><span className="rkb-api-type">string</span></div>

        初步生成的临时文本，与当前 `text` 拼接后构成临时生成结果；系统会通过 `response.text.text` 事件持续更新 `text` 和 `stash`，直至收到[response.text.done](/zh/model-studio/live-translator-server-events#d675635a94jfb)事件，此时可通过 `text` 字段获取完整的最终文本。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_B1lIeyOXR7qJMEExbqtTG",
          "type": "response.text.text",
          "response_id": "resp_B1lIdtjF4Noqpn5NOjznj",
          "item_id": "item_B1lIdJsAJlJiFs8ztWpJt",
          "output_index": 0,
          "content_index": 0,
          "text": "How are",
          "stash": " you today?"
      }
      ```
    </div>
  </div>
</div>

## response.text.done <span id="d675635a94jfb" />

当输出模态仅包含文本，且模型生成的文本结束时，服务端返回此事件。

> 当响应中断、不完整或取消时，服务端也会返回此事件。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`response.text.done`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        响应的唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        消息项的唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

        模型输出的完整文本。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_B1lIeE2Nac33zn5V7h2mm",
          "type": "response.text.done",
          "response_id": "resp_B1lIdtjF4Noqpn5NOjznj",
          "item_id": "item_B1lIdJsAJlJiFs8ztWpJt",
          "output_index": 0,
          "content_index": 0,
          "text": "How can I assist you today?"
      }
      ```
    </div>
  </div>
</div>

## response.audio.delta <span id="a25cc50a15car" />

WebSocket 接入时，当输出模态包含音频，且模型增量生成新的音频数据时，服务端返回此事件。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`response.audio.delta`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        响应的唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        消息项唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>delta</code><span className="rkb-api-type">string</span></div>

        模型增量输出的音频数据，使用Base64编码。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_B1osWMZBtrEQbiIwW0qHQ",
          "type": "response.audio.delta",
          "response_id": "resp_P79OOMs8LnrXVpiIHUCKR",
          "item_id": "item_OFaPGtzfWCPyGzxnuEX9i",
          "output_index": 0,
          "content_index": 0,
          "delta": "UklGRnoGAABXQVZFZm10IBAAAAAB..."
      }
      ```
    </div>
  </div>
</div>

## response.audio.done <span id="9e8eb59c67qnt" />

当输出模态包含音频，且模型生成音频结束时，服务端返回此事件。

> 当响应中断、不完整或取消时，服务端也会返回此事件。

> 该事件不返回完整音频数据。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`response.audio.done`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        响应的唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        消息项唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_B1osWMWoDRYyITDyNYcBu",
          "type": "response.audio.done",
          "response_id": "resp_P79OOMs8LnrXVpiIHUCKR",
          "item_id": "item_OFaPGtzfWCPyGzxnuEX9i",
          "output_index": 0,
          "content_index": 0
      }
      ```
    </div>
  </div>
</div>

## input\_audio\_buffer.speech\_started <span id="vad001speechstartedh2" />

当服务端 VAD（语音活动检测）检测到用户开始说话时，返回此事件。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`input_audio_buffer.speech_started`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>audio\_start\_ms</code><span className="rkb-api-type">integer</span></div>

        检测到语音开始的时间点（毫秒），相对于音频流开始的偏移量。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        关联的消息项唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>speaker\_id</code><span className="rkb-api-type">integer</span></div>

        适用于 `qwen3.8-livetranslate-flash-realtime`。启用 `speaker_detection` 时返回的说话人标识。可通过本事件的 `item_id` 关联语音识别结果，并通过翻译消息项的 `previous_item_id` 关联译文。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "input_audio_buffer.speech_started",
          "audio_start_ms": 568,
          "item_id": "item_xxx"
      }
      ```
    </div>
  </div>
</div>

## input\_audio\_buffer.speech\_stopped <span id="vad002speechstoppedh2" />

当服务端 VAD 检测到用户停止说话时，返回此事件，标志本轮语音输入结束。由于翻译响应基于流式语音同步生成，实际的翻译响应可能已经在语音输入过程中开始，无需等待此事件。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`input_audio_buffer.speech_stopped`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>audio\_end\_ms</code><span className="rkb-api-type">integer</span></div>

        检测到语音结束的时间点（毫秒），相对于音频流开始的偏移量。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        关联的消息项唯一标识符。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "input_audio_buffer.speech_stopped",
          "audio_end_ms": 3900,
          "item_id": "item_xxx"
      }
      ```
    </div>
  </div>
</div>

## input\_audio\_buffer.committed <span id="ltcommitted001h2" />

Manual 模式（`turn_detection`为`null`）下，客户端发送`input_audio_buffer.commit`事件后，服务端返回此事件进行确认，并自动开始生成翻译响应。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`input_audio_buffer.committed`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "input_audio_buffer.committed"
      }
      ```
    </div>
  </div>
</div>

## input\_audio\_buffer.cleared <span id="ltcleared001h2" />

客户端发送`input_audio_buffer.clear`事件后，服务端返回此事件进行确认，表示已清空缓冲区中尚未提交的音频数据。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`input_audio_buffer.cleared`。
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

## conversation.item.created <span id="ltitemcreated001h2" />

当对话中创建新的消息项时，服务端返回此事件。以下场景会触发此事件：

- 服务端开始生成翻译响应时，创建对应的 assistant 消息项（此时`content`为空数组，内容随流式响应逐步填充）。
- Manual 模式下，客户端发送`input_audio_buffer.commit`事件后，服务端会额外创建一个对应用户输入音频的消息项（`content`中包含`{"type": "input_audio"}`）。

对于同一个 VAD 片段，服务端会分别创建语音识别结果和翻译结果消息项。语音识别结果消息项的 `item.id` 与翻译结果事件的 `previous_item_id` 相同。客户端可据此关联原文和译文，并同时展示。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`conversation.item.created`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>previous\_item\_id</code><span className="rkb-api-type">string</span></div>

        前一消息项的唯一标识符。对于翻译结果事件，该值与同一 VAD 片段的语音识别结果消息项 `item.id` 相同。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item</code><span className="rkb-api-type">object</span></div>

        消息项信息。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              消息项的唯一标识符。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              固定为`message`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

              固定为`realtime.item`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

              消息项的状态。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span></div>

              消息的角色，取值为`assistant`或`user`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array</span></div>

              消息的内容。响应刚创建时为空数组，随流式响应逐步填充；Manual 模式下 commit 产生的用户消息项中包含`{"type": "input_audio"}`。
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
          "previous_item_id": "item_asr_xxx",
          "item": {
              "id": "item_translation_xxx",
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

## conversation.item.input\_audio\_transcription.delta <span id="transcription-delta" />

适用于 `qwen3.8-livetranslate-flash-realtime`。 返回输入语音的原文识别增量。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        `conversation.item.input_audio_transcription.delta`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        消息 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        内容片段索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>delta</code><span className="rkb-api-type">string</span></div>

        本次新增的文本片段。按接收顺序累加，不覆盖已收到的文本。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "event_id": "event_example",
        "type": "conversation.item.input_audio_transcription.delta",
        "item_id": "item_example",
        "content_index": 0,
        "delta": "Hello"
      }
      ```
    </div>
  </div>
</div>

## conversation.item.input\_audio\_transcription.text <span id="asr002texth2" />

适用于 `qwen3.5-livetranslate-flash-realtime` 等模型。 使用 `qwen3.8-livetranslate-flash-realtime` 时，请处理 [conversation.item.input\_audio\_transcription.delta](#transcription-delta) 事件。

当配置了`input_audio_transcription.model`参数时，服务端会流式返回输入音频的语音识别结果（源语言原文）。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`conversation.item.input_audio_transcription.text`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        消息项唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

        已确认的识别文本。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>stash</code><span className="rkb-api-type">string</span></div>

        待确认的识别文本（可能会被后续事件修正）。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>language</code><span className="rkb-api-type">string</span></div>

        检测到的源语种。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>emotion</code><span className="rkb-api-type">string</span></div>

        被识别音频的情感。支持的情感如下：

        - `surprised`：惊讶
        - `neutral`：平静
        - `happy`：愉快
        - `sad`：悲伤
        - `disgusted`：厌恶
        - `angry`：愤怒
        - `fearful`：恐惧
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "conversation.item.input_audio_transcription.text",
          "item_id": "item_xxx",
          "content_index": 0,
          "text": "",
          "stash": "今天天气真好",
          "language": "zh",
          "emotion": "neutral"
      }
      ```
    </div>
  </div>
</div>

## conversation.item.input\_audio\_transcription.completed <span id="asr003comph2" />

当配置了`input_audio_transcription.model`参数时，语音识别完成后服务端会返回此事件，包含最终的完整识别结果。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`conversation.item.input_audio_transcription.completed`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        消息项唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>transcript</code><span className="rkb-api-type">string</span></div>

        完整的语音识别结果（源语言原文）。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>language</code><span className="rkb-api-type">string</span></div>

        检测到的源语种。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>emotion</code><span className="rkb-api-type">string</span></div>

        被识别音频的情感。支持的情感如下：

        - `surprised`：惊讶
        - `neutral`：平静
        - `happy`：愉快
        - `sad`：悲伤
        - `disgusted`：厌恶
        - `angry`：愤怒
        - `fearful`：恐惧
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_xxx",
          "type": "conversation.item.input_audio_transcription.completed",
          "item_id": "item_xxx",
          "content_index": 0,
          "transcript": "今天天气真好，我们一起去公园散步吧。",
          "language": "zh",
          "emotion": ""
      }
      ```
    </div>
  </div>
</div>

## conversation.item.input\_audio\_transcription.failed <span id="ltasrfailed001h2" />

当输入了音频但识别失败时，服务端发送该事件。与其他`error`事件分开处理，便于客户端识别相关的具体项目。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`conversation.item.input_audio_transcription.failed`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        关联的对话项 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        包含音频的内容部分的索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>error</code><span className="rkb-api-type">object</span></div>

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>code</code><span className="rkb-api-type">string</span></div>

              错误代码。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>message</code><span className="rkb-api-type">string</span></div>

              错误消息。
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
              "code": "xxx",
              "message": "xxx",
              "param": "xxx"
          }
      }
      ```
    </div>
  </div>
</div>

## response.audio\_transcript.delta <span id="audio-transcript-delta" />

适用于 `qwen3.8-livetranslate-flash-realtime`。输出文本和音频时，返回译文的新增文本片段。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        `response.audio_transcript.delta`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        响应 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        消息 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        输出项索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        内容片段索引。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>delta</code><span className="rkb-api-type">string</span></div>

        本次新增的文本片段。按接收顺序累加，不覆盖已收到的文本。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "event_id": "event_example",
        "type": "response.audio_transcript.delta",
        "response_id": "resp_example",
        "item_id": "item_example",
        "output_index": 0,
        "content_index": 0,
        "delta": "Hello"
      }
      ```
    </div>
  </div>
</div>

## response.audio\_transcript.text <span id="35396453cfood" />

适用于 `qwen3.5-livetranslate-flash-realtime` 等模型。 使用 `qwen3.8-livetranslate-flash-realtime` 时，请处理 [response.audio\_transcript.delta](#audio-transcript-delta) 事件。

当输出模态包含音频时，服务端可能返回此事件，用于展示实时翻译内容。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`response.audio_transcript.text`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        响应的唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        消息项唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

        已确认无误的翻译文本片段。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>stash</code><span className="rkb-api-type">string</span></div>

        初步翻译的临时文本，与当前 `text` 拼接后构成临时翻译结果；系统会通过 `response.audio_transcript.text` 事件持续更新 `text` 和 `stash`，直至收到[response.audio\_transcript.done](/zh/model-studio/live-translator-server-events#f4d1698567bsm)事件，此时可通过 `transcript` 字段获取完整的最终翻译文本。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "event_id": "event_xxx",
        "type": "response.audio_transcript.text",
        "response_id": "resp_xxx",
        "item_id": "item_xxx",
        "output_index": 0,
        "content_index": 0,
        "text": "Hello,",
        "stash": " who are you?"
      }
      ```
    </div>
  </div>
</div>

## response.audio\_transcript.done <span id="f4d1698567bsm" />

当输出模态包含音频，且模型生成文本结束时，服务端返回此事件。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`response.audio_transcript.done`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        响应的唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        消息项唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>transcript</code><span className="rkb-api-type">string</span></div>

        完整文本。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_VN4Q4GJugLcc1S23viW8E",
          "type": "response.audio_transcript.done",
          "response_id": "resp_P79OOMs8LnrXVpiIHUCKR",
          "item_id": "item_JvJauNH2CTXb1D9WV6pD4",
          "output_index": 0,
          "content_index": 0,
          "transcript": "How can I assist you today?"
      }
      ```
    </div>
  </div>
</div>

## response.output\_item.added <span id="dae2260d40qtu" />

在响应生成过程中创建新输出项时，服务端返回此事件。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`response.output_item.added`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        响应的唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item</code><span className="rkb-api-type">object</span></div>

        输出项信息。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              输出项的唯一标识符。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              固定为 `message`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

              始终为 `realtime.item` 。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

              输出项的状态。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span></div>

              消息的角色。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">string</span></div>

              消息的内容。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_B4O5yPt3Gjnjy5eYH3plG",
          "type": "response.output_item.added",
          "response_id": "resp_P79OOMs8LnrXVpiIHUCKR",
          "output_index": 0,
          "item": {
              "id": "item_OFaPGtzfWCPyGzxnuEX9i",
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

## response.output\_item.done <span id="f580421f45w3h" />

当新的项输出完成时，服务端返回此事件。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`response.output_item.done`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        响应的唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item</code><span className="rkb-api-type">object</span></div>

        输出项信息。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              输出项的唯一标识符。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

              始终为 `realtime.item` 。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              固定为 `message`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

              输出项的状态。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span></div>

              发送消息的角色。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">string</span></div>

              消息的内容。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_XkiwbYTBC9Wcdwy6uYJ2G",
          "type": "response.output_item.done",
          "response_id": "resp_P79OOMs8LnrXVpiIHUCKR",
          "output_index": 0,
          "item": {
              "id": "item_JvJauNH2CTXb1D9WV6pD4",
              "object": "realtime.item",
              "type": "message",
              "status": "completed",
              "role": "assistant",
              "content": [
                  {
                      "type": "audio",
                      "text": "你好，我是阿里云研发的大规模语言模型，我叫千问。有什么我可以帮助你的吗？"
                  }
              ]
          }
      }
      ```
    </div>
  </div>
</div>

## response.content\_part.added <span id="de7fa0b877j25" />

当新的内容部分输出时，服务端返回此事件。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`response.content_part.added`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        响应的唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        消息项唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>part</code><span className="rkb-api-type">object</span></div>

        输出项信息。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              内容部分的类型。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

              内容部分的文本。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_J2UixwYKZsXg7c9YXZetL",
          "type": "response.content_part.added",
          "response_id": "resp_P79OOMs8LnrXVpiIHUCKR",
          "item_id": "item_OFaPGtzfWCPyGzxnuEX9i",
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

## response.content\_part.done <span id="011ad54242wft" />

当新的内容部分输出完成时，服务端返回此事件。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

        本次事件唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

        事件类型，固定为`response.content_part.done`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span></div>

        响应的唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

        消息项唯一标识符。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>content\_index</code><span className="rkb-api-type">integer</span></div>

        目前固定为 0。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>part</code><span className="rkb-api-type">object</span></div>

        输出项信息。

        <div className="rkb-api-children">
          <Accordion title="属性">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              内容部分的类型。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

              内容部分的文本。
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
          "event_id": "event_VN4Q4GJugLcc1S23viW8E",
          "type": "response.content_part.done",
          "response_id": "resp_P79OOMs8LnrXVpiIHUCKR",
          "item_id": "item_JvJauNH2CTXb1D9WV6pD4",
          "output_index": 0,
          "content_index": 0,
          "part": {
              "type": "audio",
              "text": "你好，我是阿里云研发的大规模语言模型，我叫千问。有什么我可以帮助你的吗？"
          }
      }
      ```
    </div>
  </div>
</div>
