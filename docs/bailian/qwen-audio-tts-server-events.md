> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-Audio-TTS服务端事件

> Qwen-Audio-TTS 服务端事件参考，介绍任务启动、句子合成、任务完成和任务失败的字段及对应请求。

<meta property="og:title" content="Qwen-Audio-TTS服务端事件" />

<style>/\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-body-size: 14px;   --rkb-api-body-line-height: 1.75;   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } /\* Portal inline-code spacing is unsuitable for standalone field names. \*/ .rkb-api .rkb-api-field .rkb-api-field-head > code::before, .rkb-api .rkb-api-field .rkb-api-field-head > code::after \{   content: none; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   color: inherit; } /\* Include nested descriptions and lists; leave headings, badges and code alone. \*/ .rkb-api .rkb-api-field :is(p, \[data-as="p"], ul, ol, li) \{   font-size: var(--rkb-api-body-size);   line-height: var(--rkb-api-body-line-height); } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } /\* End each nesting rail at its last field's content, without stacking tail gaps. \*/ .rkb-api .rkb-api-children > .rkb-api-field:last-child \{ padding-bottom: 0; } .rkb-api .rkb-api-children > .rkb-api-field:last-child > .rkb-api-description:last-child > :last-child \{   margin-bottom: 0; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } /\* Budget room for two code panes plus tabs, headers and spacing. Scroll only    code content; native expandable roots retain their own height and overflow. \*/ .rkb-api .rkb-api-examples > pre, .rkb-api .rkb-api-examples .code-block-background\[data-component-part="code-block-root"]:not(.overflow-y-hidden):not(.overflow-y-auto) \{   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px));   overflow-y: auto; } :where(.icms-help-docs-content) .rkb-api-examples pre \{   height: auto !important;   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px)) !important;   overflow-y: auto; } /\* Opt-in code scrolling on Help Center only. Keep native expandable heights. \*/ .icms-help-docs-content .rkb-code-height pre \{   height: auto !important;   max-height: var(--rkb-code-height, 400px) !important;   overflow-y: auto; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);   } } /\* Keep wide example groups sticky even when content extends below the viewport. \*/ @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; --rkb-api-code-max-height: none !important; }   .icms-help-docs-content .rkb-code-height pre \{ max-height: none !important; overflow: visible; } }</style>

## 事件交互流程

1. 发送 [run-task](/zh/model-studio/qwen-audio-tts-client-events#run-task) 启动并配置任务，等待 [task-started](/zh/model-studio/qwen-audio-tts-server-events#task-started)。
2. 收到 `task-started` 后，通过 [continue-task](/zh/model-studio/qwen-audio-tts-client-events#continue-task) 发送文本，同时接收 [result-generated](/zh/model-studio/qwen-audio-tts-server-events#result-generated) 和合成音频。
3. 文本全部发送完毕后，发送 [finish-task](/zh/model-studio/qwen-audio-tts-client-events#finish-task)，继续接收剩余结果和音频，直到收到 [task-finished](/zh/model-studio/qwen-audio-tts-server-events#task-finished)；任务失败时返回 [task-failed](/zh/model-studio/qwen-audio-tts-server-events#task-failed)。

`result-generated` 返回句子元信息，音频数据通过独立通道传输：WebSocket 使用二进制帧，AOQ 使用 Audio Track。连接、鉴权和音频传输方式请参见 [WebSocket API](/zh/model-studio/qwen-audio-tts-websocket-api) 或 [AOQ 接入](/zh/model-studio/qwen-audio-tts-aoq-access)。

## task-started <span id="h3e7k9n3q5" />

任务启动成功，是客户端开始发送待合成文本的信号。

<Tip>
  **收到 `task-started` 后才能发送 `continue-task`。** `run-task` 只用于启动和配置任务，待合成文本通过 `continue-task` 发送。
</Tip>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>header</code><span className="rkb-api-type">object</span></div>

        <div className="rkb-api-children">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span></div>

            <div className="rkb-api-description">
              客户端生成的任务 ID。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>event</code><span className="rkb-api-type">string</span></div>

            <div className="rkb-api-description">
              事件类型，固定为 `task-started`。
            </div>
          </div>
        </div>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>payload</code><span className="rkb-api-type">object</span></div>

        <div className="rkb-api-description">
          无内容，为空对象。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json title="请求：run-task"
      {
        "header": {
          "action": "run-task",
          "task_id": "a39861ca-2fd0-4d6e-a75c-79aa66a5c2d6",
          "streaming": "duplex"
        },
        "payload": {
          "input": {},
          "task_group": "audio",
          "task": "tts",
          "function": "SpeechSynthesizer",
          "model": "qwen-audio-3.1-tts-flash",
          "parameters": {
            "text_type": "PlainText",
            "voice": "longanhuan_v3.1",
            "format": "mp3",
            "sample_rate": 22050
          }
        }
      }
      ```

      ```json title="返回：task-started"
      {
        "header": {
          "task_id": "a39861ca-2fd0-4d6e-a75c-79aa66a5c2d6",
          "task_uuid": "cc20c8fbbe9a4553be4e2efb2c37a913",
          "event": "task-started",
          "attributes": {}
        },
        "payload": {}
      }
      ```
    </div>
  </div>
</div>

## result-generated <span id="h4r9t7v9x3" />

返回句子元信息，包括句子开始、音频数据块标记和句子结束。

<Tip>
  **`sentence-end` 只表示当前句子合成结束，不表示整个任务结束。** 任务结束以 `task-finished` 为准。音频通过 WebSocket 二进制帧或 AOQ Audio Track 返回。
</Tip>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>header</code><span className="rkb-api-type">object</span></div>

        <div className="rkb-api-children">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span></div>

            <div className="rkb-api-description">
              客户端生成的任务 ID。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>event</code><span className="rkb-api-type">string</span></div>

            <div className="rkb-api-description">
              事件类型，固定为 `result-generated`。
            </div>
          </div>
        </div>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>payload</code><span className="rkb-api-type">object</span></div>

        <div className="rkb-api-children">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">object</span></div>

            <div className="rkb-api-description">
              输出信息。
            </div>

            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>sentence</code><span className="rkb-api-type">object</span></div>

                <div className="rkb-api-children">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>index</code><span className="rkb-api-type">integer</span></div>

                    <div className="rkb-api-description">
                      句子编号，从 0 开始。
                    </div>
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>words</code><span className="rkb-api-type">array</span></div>

                    <div className="rkb-api-description">
                      字级别时间戳信息数组。
                    </div>

                    <div className="rkb-api-children">
                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

                        <div className="rkb-api-description">
                          字的文本内容。
                        </div>
                      </div>

                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>begin\_index</code><span className="rkb-api-type">integer</span></div>

                        <div className="rkb-api-description">
                          字在句子中的开始位置索引，从 0 开始。
                        </div>
                      </div>

                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>end\_index</code><span className="rkb-api-type">integer</span></div>

                        <div className="rkb-api-description">
                          字在句子中的结束位置索引，从 1 开始。
                        </div>
                      </div>

                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>begin\_time</code><span className="rkb-api-type">integer</span></div>

                        <div className="rkb-api-description">
                          字对应音频的开始时间戳，单位：毫秒。
                        </div>
                      </div>

                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>end\_time</code><span className="rkb-api-type">integer</span></div>

                        <div className="rkb-api-description">
                          字对应音频的结束时间戳，单位：毫秒。
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                <div className="rkb-api-description">
                  子事件类型，取值：

                  - `sentence-begin`：句子开始，返回待合成的文本内容
                  - `sentence-synthesis`：标识音频数据块，每个事件后立即通过 WebSocket binary 通道传输一个音频数据帧
                  - `sentence-end`：句子结束，返回文本内容和用量信息（`usage`）
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>original\_text</code><span className="rkb-api-type">string</span></div>

                <div className="rkb-api-description">
                  分句后的句子文本内容。
                </div>
              </div>
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object</span></div>

            <div className="rkb-api-description">
              <span id="usage-fields" />

              计费用量，在 `sentence-end` 事件中返回。

              <Note>
                - `usage` 表示当前任务的累计用量，**不要将各事件中的 `usage` 相加**。任务完成后，以 `task-finished` 中的最终累计用量为准。
                - qwen-audio-3.1-tts-flash：按输入和输出 Token 计费，用量分别对应 `input_tokens` 和 `output_tokens`，合计见 `total_tokens`。
                - qwen-audio-3.1-tts-plus：按字符计费（`characters`），同时返回上述 Token 统计字段。
                - qwen-audio-3.0-tts-plus、qwen-audio-3.0-tts-flash：按字符计费（`characters`）。
              </Note>
            </div>

            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>input\_tokens</code><span className="rkb-api-type">integer</span></div>

                <div className="rkb-api-description">
                  本次请求的输入 Token 数。
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>output\_tokens</code><span className="rkb-api-type">integer</span></div>

                <div className="rkb-api-description">
                  本次请求的输出 Token 数。
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>total\_tokens</code><span className="rkb-api-type">integer</span></div>

                <div className="rkb-api-description">
                  输入和输出 Token 数之和。
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>characters</code><span className="rkb-api-type">integer</span></div>

                <div className="rkb-api-description">
                  累计计费字符数。
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      以下示例在启动任务时已设置 `word_timestamp_enabled=true`。

      <Tabs>
        <Tab title="sentence-begin">
          ```json title="请求：continue-task"
          {
            "header": {
              "action": "continue-task",
              "task_id": "c67b3308-1737-4bfe-8292-6961cfa67bbe",
              "streaming": "duplex"
            },
            "payload": {
              "input": {
                "text": "你好，欢迎使用语音合成。"
              }
            }
          }
          ```

          ```json title="返回：result-generated"
          {
            "header": {
              "task_id": "c67b3308-1737-4bfe-8292-6961cfa67bbe",
              "event": "result-generated",
              "attributes": {
                "x-dashscope-inner-response-type": "ws"
              }
            },
            "payload": {
              "output": {
                "sentence": {
                  "index": 0,
                  "words": [
                    {
                      "text": "你",
                      "begin_index": 0,
                      "end_index": 1,
                      "begin_time": 80,
                      "end_time": 240
                    },
                    {
                      "text": "好",
                      "begin_index": 1,
                      "end_index": 2,
                      "begin_time": 240,
                      "end_time": 320
                    },
                    {
                      "text": "，",
                      "begin_index": 2,
                      "end_index": 3,
                      "begin_time": 320,
                      "end_time": 640
                    },
                    {
                      "text": "欢",
                      "begin_index": 3,
                      "end_index": 4,
                      "begin_time": 720,
                      "end_time": 960
                    },
                    {
                      "text": "迎",
                      "begin_index": 4,
                      "end_index": 5,
                      "begin_time": 960,
                      "end_time": 1120
                    },
                    {
                      "text": "使",
                      "begin_index": 5,
                      "end_index": 6,
                      "begin_time": 1120,
                      "end_time": 1200
                    },
                    {
                      "text": "用",
                      "begin_index": 6,
                      "end_index": 7,
                      "begin_time": 1200,
                      "end_time": 1360
                    },
                    {
                      "text": "语",
                      "begin_index": 7,
                      "end_index": 8,
                      "begin_time": 1360,
                      "end_time": 1520
                    },
                    {
                      "text": "音",
                      "begin_index": 8,
                      "end_index": 9,
                      "begin_time": 1520,
                      "end_time": 1680
                    }
                  ]
                },
                "type": "sentence-begin",
                "original_text": "你好，欢迎使用语音合成。",
                "normalized_text": "你好，欢迎使用语音合成。"
              }
            }
          }
          ```
        </Tab>

        <Tab title="sentence-synthesis">
          ```json title="请求：continue-task"
          {
            "header": {
              "action": "continue-task",
              "task_id": "c67b3308-1737-4bfe-8292-6961cfa67bbe",
              "streaming": "duplex"
            },
            "payload": {
              "input": {
                "text": "你好，欢迎使用语音合成。"
              }
            }
          }
          ```

          ```json title="返回：result-generated"
          {
            "header": {
              "task_id": "c67b3308-1737-4bfe-8292-6961cfa67bbe",
              "event": "result-generated",
              "attributes": {
                "x-dashscope-inner-response-type": "ws"
              }
            },
            "payload": {
              "output": {
                "sentence": {
                  "index": 0,
                  "words": [
                    {
                      "text": "你",
                      "begin_index": 0,
                      "end_index": 1,
                      "begin_time": 80,
                      "end_time": 240
                    },
                    {
                      "text": "好",
                      "begin_index": 1,
                      "end_index": 2,
                      "begin_time": 240,
                      "end_time": 320
                    },
                    {
                      "text": "，",
                      "begin_index": 2,
                      "end_index": 3,
                      "begin_time": 320,
                      "end_time": 640
                    },
                    {
                      "text": "欢",
                      "begin_index": 3,
                      "end_index": 4,
                      "begin_time": 720,
                      "end_time": 960
                    },
                    {
                      "text": "迎",
                      "begin_index": 4,
                      "end_index": 5,
                      "begin_time": 960,
                      "end_time": 1120
                    },
                    {
                      "text": "使",
                      "begin_index": 5,
                      "end_index": 6,
                      "begin_time": 1120,
                      "end_time": 1200
                    },
                    {
                      "text": "用",
                      "begin_index": 6,
                      "end_index": 7,
                      "begin_time": 1200,
                      "end_time": 1360
                    },
                    {
                      "text": "语",
                      "begin_index": 7,
                      "end_index": 8,
                      "begin_time": 1360,
                      "end_time": 1520
                    },
                    {
                      "text": "音",
                      "begin_index": 8,
                      "end_index": 9,
                      "begin_time": 1520,
                      "end_time": 1680
                    }
                  ]
                },
                "type": "sentence-synthesis"
              }
            }
          }
          ```
        </Tab>

        <Tab title="sentence-end">
          ```json title="请求：continue-task"
          {
            "header": {
              "action": "continue-task",
              "task_id": "c67b3308-1737-4bfe-8292-6961cfa67bbe",
              "streaming": "duplex"
            },
            "payload": {
              "input": {
                "text": "你好，欢迎使用语音合成。"
              }
            }
          }
          ```

          ```json title="返回：result-generated"
          {
            "header": {
              "task_id": "c67b3308-1737-4bfe-8292-6961cfa67bbe",
              "event": "result-generated",
              "attributes": {
                "x-dashscope-inner-response-type": "ws"
              }
            },
            "payload": {
              "output": {
                "sentence": {
                  "index": 0,
                  "words": [
                    {
                      "text": "你",
                      "begin_index": 0,
                      "end_index": 1,
                      "begin_time": 80,
                      "end_time": 240
                    },
                    {
                      "text": "好",
                      "begin_index": 1,
                      "end_index": 2,
                      "begin_time": 240,
                      "end_time": 320
                    },
                    {
                      "text": "，",
                      "begin_index": 2,
                      "end_index": 3,
                      "begin_time": 320,
                      "end_time": 640
                    },
                    {
                      "text": "欢",
                      "begin_index": 3,
                      "end_index": 4,
                      "begin_time": 720,
                      "end_time": 960
                    },
                    {
                      "text": "迎",
                      "begin_index": 4,
                      "end_index": 5,
                      "begin_time": 960,
                      "end_time": 1120
                    },
                    {
                      "text": "使",
                      "begin_index": 5,
                      "end_index": 6,
                      "begin_time": 1120,
                      "end_time": 1200
                    },
                    {
                      "text": "用",
                      "begin_index": 6,
                      "end_index": 7,
                      "begin_time": 1200,
                      "end_time": 1360
                    },
                    {
                      "text": "语",
                      "begin_index": 7,
                      "end_index": 8,
                      "begin_time": 1360,
                      "end_time": 1520
                    },
                    {
                      "text": "音",
                      "begin_index": 8,
                      "end_index": 9,
                      "begin_time": 1520,
                      "end_time": 1680
                    },
                    {
                      "text": "合",
                      "begin_index": 9,
                      "end_index": 10,
                      "begin_time": 1680,
                      "end_time": 1920
                    },
                    {
                      "text": "成。",
                      "begin_index": 10,
                      "end_index": 11,
                      "begin_time": 1920,
                      "end_time": 2080
                    }
                  ]
                },
                "type": "sentence-end",
                "original_text": "你好，欢迎使用语音合成。",
                "normalized_text": "你好，欢迎使用语音合成。"
              },
              "usage": {
                "input_tokens": 12,
                "output_tokens": 29,
                "total_tokens": 41,
                "characters": 22
              }
            }
          }
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## task-finished <span id="h8d9f5h7j9" />

服务端返回 `task-finished` 事件，标志任务已结束。客户端可以关闭 WebSocket 连接或复用连接开启新任务。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>header</code><span className="rkb-api-type">object</span></div>

        <div className="rkb-api-children">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span></div>

            <div className="rkb-api-description">
              客户端生成的任务 ID。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>event</code><span className="rkb-api-type">string</span></div>

            <div className="rkb-api-description">
              事件类型，固定为 `task-finished`。
            </div>
          </div>
        </div>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>payload</code><span className="rkb-api-type">object</span></div>

        <div className="rkb-api-children">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object</span></div>

            <div className="rkb-api-description">
              字段含义与 <Link href="#usage-fields">`result-generated` 的 usage</Link> 相同。
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json title="请求：finish-task"
      {
        "header": {
          "action": "finish-task",
          "task_id": "a39861ca-2fd0-4d6e-a75c-79aa66a5c2d6",
          "streaming": "duplex"
        },
        "payload": {
          "input": {}
        }
      }
      ```

      ```json title="返回：task-finished"
      {
        "header": {
          "task_id": "a39861ca-2fd0-4d6e-a75c-79aa66a5c2d6",
          "event": "task-finished",
          "attributes": {
            "x-dashscope-inner-response-type": "ws"
          }
        },
        "payload": {
          "output": {},
          "usage": {
            "input_tokens": 12,
            "output_tokens": 29,
            "total_tokens": 41,
            "characters": 22
          }
        }
      }
      ```
    </div>
  </div>
</div>

## task-failed <span id="h4h9j5m7p9" />

当任务失败时，服务端返回 `task-failed` 事件。客户端需要关闭 WebSocket 连接并处理错误。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>header</code><span className="rkb-api-type">object</span></div>

        <div className="rkb-api-children">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span></div>

            <div className="rkb-api-description">
              客户端生成的任务 ID。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>event</code><span className="rkb-api-type">string</span></div>

            <div className="rkb-api-description">
              事件类型，固定为 `task-failed`。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>error\_code</code><span className="rkb-api-type">string</span></div>

            <div className="rkb-api-description">
              错误码。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>error\_message</code><span className="rkb-api-type">string</span></div>

            <div className="rkb-api-description">
              具体错误信息。
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      以下示例使用不支持的音频格式；任务启动后发送文本，服务端随后返回错误。错误码和错误信息随失败原因而变化。

      ```json title="请求：run-task"
      {
        "header": {
          "action": "run-task",
          "task_id": "7b091c3c-4b35-4c54-9b22-250749ce1b74",
          "streaming": "duplex"
        },
        "payload": {
          "input": {},
          "task_group": "audio",
          "task": "tts",
          "function": "SpeechSynthesizer",
          "model": "qwen-audio-3.1-tts-flash",
          "parameters": {
            "text_type": "PlainText",
            "voice": "longanhuan_v3.1",
            "format": "invalid-format",
            "sample_rate": 22050
          }
        }
      }
      ```

      ```json title="返回：task-failed"
      {
        "header": {
          "task_id": "7b091c3c-4b35-4c54-9b22-250749ce1b74",
          "event": "task-failed",
          "error_code": "InvalidParameter",
          "error_message": "Request format is invalid!"
        },
        "payload": {}
      }
      ```
    </div>
  </div>
</div>
