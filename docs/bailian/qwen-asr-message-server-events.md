> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-Audio-ASR-Message服务端事件

> Qwen-Audio-ASR-Message 服务端事件参考，介绍任务启动、识别结果、任务完成和任务失败的字段及对应请求。

<meta property="og:title" content="Qwen-Audio-ASR-Message服务端事件" />

<style>/\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-body-size: 14px;   --rkb-api-body-line-height: 1.75;   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } /\* Portal inline-code spacing is unsuitable for standalone field names. \*/ .rkb-api .rkb-api-field .rkb-api-field-head > code::before, .rkb-api .rkb-api-field .rkb-api-field-head > code::after \{   content: none; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   color: inherit; } /\* Include nested descriptions and lists; leave headings, badges and code alone. \*/ .rkb-api .rkb-api-field :is(p, \[data-as="p"], ul, ol, li) \{   font-size: var(--rkb-api-body-size);   line-height: var(--rkb-api-body-line-height); } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } /\* End each nesting rail at its last field's content, without stacking tail gaps. \*/ .rkb-api .rkb-api-children > .rkb-api-field:last-child \{ padding-bottom: 0; } .rkb-api .rkb-api-children > .rkb-api-field:last-child > .rkb-api-description:last-child > :last-child \{   margin-bottom: 0; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } /\* Budget room for two code panes plus tabs, headers and spacing. Scroll only    code content; native expandable roots retain their own height and overflow. \*/ .rkb-api .rkb-api-examples > pre, .rkb-api .rkb-api-examples .code-block-background\[data-component-part="code-block-root"]:not(.overflow-y-hidden):not(.overflow-y-auto) \{   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px));   overflow-y: auto; } :where(.icms-help-docs-content) .rkb-api-examples pre \{   height: auto !important;   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px)) !important;   overflow-y: auto; } /\* Opt-in code scrolling on Help Center only. Keep native expandable heights. \*/ .icms-help-docs-content .rkb-code-height pre \{   height: auto !important;   max-height: var(--rkb-code-height, 400px) !important;   overflow-y: auto; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);   } } /\* Keep wide example groups sticky even when content extends below the viewport. \*/ @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; --rkb-api-code-max-height: none !important; }   .icms-help-docs-content .rkb-code-height pre \{ max-height: none !important; overflow: visible; } }</style>

## 事件交互流程

1. 发送 [run-task](/zh/model-studio/qwen-asr-message-client-events#run-task)，收到 [task-started](/zh/model-studio/qwen-asr-message-server-events#task-started) 后开始发送音频。
2. 持续发送音频，同时接收 [result-generated](/zh/model-studio/qwen-asr-message-server-events#result-generated)。
3. 任务运行期间，可通过 [continue-task](/zh/model-studio/qwen-asr-message-client-events#continue-task) 更新对话上下文；音频仍通过音频通道发送。
4. 音频发送完毕后发送 [finish-task](/zh/model-studio/qwen-asr-message-client-events#finish-task)，继续接收结果，直到收到 [task-finished](/zh/model-studio/qwen-asr-message-server-events#task-finished)；任务失败时返回 [task-failed](/zh/model-studio/qwen-asr-message-server-events#task-failed)。

音频数据不通过 `run-task` 发送：WebSocket 使用二进制帧，AOQ 使用 Audio Track。连接、鉴权和音频传输方式请参见 [WebSocket API](/zh/model-studio/qwen-asr-message-websocket-api) 或 [AOQ 接入](/zh/model-studio/qwen-asr-message-aoq-access)。

## task-started <span id="eac316aeacafj" />

任务启动成功，是客户端开始发送音频的信号。

<Tip>
  **收到 `task-started` 后才能发送音频。** `run-task` 仅用于启动和配置任务，不携带音频数据。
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
              客户端生成的任务 ID（UUID 格式）。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>event</code><span className="rkb-api-type">string</span></div>

            <div className="rkb-api-description">
              事件类型，固定为 `task-started`。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>attributes</code><span className="rkb-api-type">object</span></div>

            <div className="rkb-api-description">
              附加属性（通常为空）。
            </div>
          </div>
        </div>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>payload</code><span className="rkb-api-type">object</span></div>

        <div className="rkb-api-description">
          固定为`{}`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json title="请求：run-task"
      {
        "header": {
          "action": "run-task",
          "task_id": "1a8804af-8782-4710-8771-1b4f885286bc",
          "streaming": "duplex"
        },
        "payload": {
          "input": {},
          "task_group": "audio",
          "task": "asr",
          "function": "recognition",
          "model": "qwen-audio-3.1-asr-flash-message",
          "parameters": {
            "format": "pcm",
            "sample_rate": 16000
          }
        }
      }
      ```

      ```json title="返回：task-started"
      {
        "header": {
          "task_id": "1a8804af-8782-4710-8771-1b4f885286bc",
          "task_uuid": "b48b0ed59585410bb582e0cb0b1f2a46",
          "event": "task-started",
          "attributes": {}
        },
        "payload": {}
      }
      ```
    </div>
  </div>
</div>

## result-generated <span id="9cb9c5831c7cs" />

返回识别结果，包括句子开始、中间结果、句子最终结果和心跳。中间结果默认关闭，设置 `intermediate_result_enabled=true` 后开启。

<Tip>
  **`sentence_end=true` 仅表示当前句子结束，不表示任务结束。** 心跳结果（`heartbeat=true`）可跳过；任务是否结束以 `task-finished` 为准。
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
              客户端生成的任务 ID（UUID 格式）。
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

            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>sentence</code><span className="rkb-api-type">object</span></div>

                <div className="rkb-api-children">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>sentence\_id</code><span className="rkb-api-type">integer</span></div>

                    <div className="rkb-api-description">
                      句子的序号标识。正常识别结果中，`sentence_id` 从 1 开始递增。当 `heartbeat` 为 `true` 时（即心跳包），`sentence_id` 固定为 0。
                    </div>
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>begin\_time</code><span className="rkb-api-type">integer</span></div>

                    <div className="rkb-api-description">
                      句子开始时间（ms）。
                    </div>
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>end\_time</code><span className="rkb-api-type">integer</span></div>

                    <div className="rkb-api-description">
                      句子结束时间（ms）。

                      中间结果或心跳中可能为 `null`。
                    </div>
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

                    <div className="rkb-api-description">
                      识别文本。

                      <Note>
                        中间文本可能随识别过程更新，应按 `sentence_id` 更新同一句的展示内容，不要直接拼接中间文本。
                      </Note>
                    </div>
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>sentence\_begin</code><span className="rkb-api-type">boolean</span></div>

                    <div className="rkb-api-description">
                      为 `true` 时表示句子开始，此时 `text` 可能为空。
                    </div>
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>sentence\_end</code><span className="rkb-api-type">boolean</span></div>

                    <div className="rkb-api-description">
                      是否句子结束（`true`=最终结果，`false`=中间结果）。
                    </div>
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>heartbeat</code><span className="rkb-api-type">boolean</span></div>

                    <div className="rkb-api-description">
                      若为 `true`，可跳过该结果（心跳包）。
                    </div>
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>words</code><span className="rkb-api-type">array\[object]</span></div>

                    <div className="rkb-api-description">
                      字时间戳信息。
                    </div>

                    <div className="rkb-api-children">
                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>begin\_time</code><span className="rkb-api-type">integer</span></div>

                        <div className="rkb-api-description">
                          字开始时间（ms）。
                        </div>
                      </div>

                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>end\_time</code><span className="rkb-api-type">integer</span></div>

                        <div className="rkb-api-description">
                          字结束时间（ms）。
                        </div>
                      </div>

                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

                        <div className="rkb-api-description">
                          识别文本。
                        </div>
                      </div>

                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>punctuation</code><span className="rkb-api-type">string</span></div>

                        <div className="rkb-api-description">
                          标点符号。
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object</span></div>

            <div className="rkb-api-description">
              当前任务截至本事件的累计用量。

              <Note>
                `usage` 表示当前任务的累计用量，**不要将各事件中的 `usage` 相加**。任务完成后，以 `task-finished` 中的最终累计用量为准。
              </Note>
            </div>

            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>duration</code><span className="rkb-api-type">integer</span></div>

                <div className="rkb-api-description">
                  累计音频时长（秒），为兼容保留。
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>input\_tokens</code><span className="rkb-api-type">integer</span></div>

                <div className="rkb-api-description">
                  累计输入 Token 数。
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>output\_tokens</code><span className="rkb-api-type">integer</span></div>

                <div className="rkb-api-description">
                  累计输出 Token 数。
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>total\_tokens</code><span className="rkb-api-type">integer</span></div>

                <div className="rkb-api-description">
                  累计 Token 总数，为 `input_tokens` 与 `output_tokens` 之和。
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      <Tabs>
        <Tab title="句子开始">
          ```json title="请求：run-task"
          {
            "header": {
              "action": "run-task",
              "task_id": "1a8804af-8782-4710-8771-1b4f885286bc",
              "streaming": "duplex"
            },
            "payload": {
              "input": {},
              "task_group": "audio",
              "task": "asr",
              "function": "recognition",
              "model": "qwen-audio-3.1-asr-flash-message",
              "parameters": {
                "format": "pcm",
                "sample_rate": 16000
              }
            }
          }
          ```

          ```json title="返回：result-generated"
          {
            "header": {
              "task_id": "1a8804af-8782-4710-8771-1b4f885286bc",
              "event": "result-generated",
              "attributes": {}
            },
            "payload": {
              "output": {
                "sentence": {
                  "sentence_id": 1,
                  "begin_time": 0,
                  "end_time": null,
                  "text": "",
                  "sentence_end": false,
                  "sentence_begin": true,
                  "words": []
                }
              }
            }
          }
          ```
        </Tab>

        <Tab title="中间结果">
          ```json title="请求：run-task"
          {
            "header": {
              "action": "run-task",
              "task_id": "c16bd888-70e0-42db-9dc3-b96864e9624e",
              "streaming": "duplex"
            },
            "payload": {
              "input": {},
              "task_group": "audio",
              "task": "asr",
              "function": "recognition",
              "model": "qwen-audio-3.1-asr-flash-message",
              "parameters": {
                "format": "pcm",
                "sample_rate": 16000,
                "intermediate_result_enabled": true
              }
            }
          }
          ```

          ```json title="返回：result-generated"
          {
            "header": {
              "task_id": "c16bd888-70e0-42db-9dc3-b96864e9624e",
              "event": "result-generated",
              "attributes": {}
            },
            "payload": {
              "output": {
                "sentence": {
                  "sentence_id": 1,
                  "begin_time": 0,
                  "end_time": null,
                  "text": "七",
                  "sentence_end": false,
                  "words": [
                    {
                      "begin_time": 0,
                      "end_time": 0,
                      "text": "七",
                      "punctuation": "",
                      "fixed": false
                    }
                  ]
                }
              }
            }
          }
          ```
        </Tab>

        <Tab title="句子最终结果">
          ```json title="请求：run-task"
          {
            "header": {
              "action": "run-task",
              "task_id": "1a8804af-8782-4710-8771-1b4f885286bc",
              "streaming": "duplex"
            },
            "payload": {
              "input": {},
              "task_group": "audio",
              "task": "asr",
              "function": "recognition",
              "model": "qwen-audio-3.1-asr-flash-message",
              "parameters": {
                "format": "pcm",
                "sample_rate": 16000
              }
            }
          }
          ```

          ```json title="返回：result-generated"
          {
            "header": {
              "task_id": "1a8804af-8782-4710-8771-1b4f885286bc",
              "event": "result-generated",
              "attributes": {}
            },
            "payload": {
              "output": {
                "sentence": {
                  "sentence_id": 1,
                  "begin_time": 160,
                  "end_time": 6390,
                  "text": "请把漆园项目的报告发给罗科，下周我们要上线玄枢系统。",
                  "sentence_end": true,
                  "words": [
                    {
                      "begin_time": 160,
                      "end_time": 600,
                      "text": "请把",
                      "punctuation": "",
                      "fixed": false
                    },
                    {
                      "begin_time": 600,
                      "end_time": 840,
                      "text": "漆",
                      "punctuation": "",
                      "fixed": false
                    },
                    {
                      "begin_time": 840,
                      "end_time": 1160,
                      "text": "园",
                      "punctuation": "",
                      "fixed": false
                    },
                    {
                      "begin_time": 1160,
                      "end_time": 1680,
                      "text": "项目的",
                      "punctuation": "",
                      "fixed": false
                    },
                    {
                      "begin_time": 1680,
                      "end_time": 2160,
                      "text": "报告",
                      "punctuation": "",
                      "fixed": false
                    },
                    {
                      "begin_time": 2160,
                      "end_time": 2600,
                      "text": "发给",
                      "punctuation": "",
                      "fixed": false
                    },
                    {
                      "begin_time": 2600,
                      "end_time": 2840,
                      "text": "罗",
                      "punctuation": "",
                      "fixed": false
                    },
                    {
                      "begin_time": 2840,
                      "end_time": 3480,
                      "text": "科",
                      "punctuation": "，",
                      "fixed": false
                    },
                    {
                      "begin_time": 3480,
                      "end_time": 4000,
                      "text": "下周",
                      "punctuation": "",
                      "fixed": false
                    },
                    {
                      "begin_time": 4000,
                      "end_time": 4520,
                      "text": "我们要",
                      "punctuation": "",
                      "fixed": false
                    },
                    {
                      "begin_time": 4520,
                      "end_time": 5160,
                      "text": "上线",
                      "punctuation": "",
                      "fixed": false
                    },
                    {
                      "begin_time": 5160,
                      "end_time": 5400,
                      "text": "玄",
                      "punctuation": "",
                      "fixed": false
                    },
                    {
                      "begin_time": 5400,
                      "end_time": 5680,
                      "text": "枢",
                      "punctuation": "",
                      "fixed": false
                    },
                    {
                      "begin_time": 5680,
                      "end_time": 5900,
                      "text": "系",
                      "punctuation": "",
                      "fixed": false
                    },
                    {
                      "begin_time": 5900,
                      "end_time": 6390,
                      "text": "统",
                      "punctuation": "。",
                      "fixed": false
                    }
                  ],
                  "stash": {
                    "sentence_id": 2,
                    "text": "",
                    "begin_time": 6390,
                    "current_time": 6390,
                    "words": []
                  }
                }
              },
              "usage": {
                "duration": 6,
                "input_tokens": 80,
                "output_tokens": 16,
                "total_tokens": 96
              }
            }
          }
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## task-finished <span id="b8aefe8e0c5fr" />

任务处理完成，全部识别结果已返回。客户端可关闭连接，或复用连接开启新任务。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>header</code><span className="rkb-api-type">object</span></div>

        <div className="rkb-api-children">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span></div>

            <div className="rkb-api-description">
              客户端生成的任务 ID（UUID 格式）。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>event</code><span className="rkb-api-type">string</span></div>

            <div className="rkb-api-description">
              事件类型，固定为 `task-finished`。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>attributes</code><span className="rkb-api-type">object</span></div>

            <div className="rkb-api-description">
              附加属性（通常为空）。
            </div>
          </div>
        </div>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>payload</code><span className="rkb-api-type">object</span></div>

        <div className="rkb-api-description">
          包含 `output`（空对象）和 `usage`（本任务最终累计用量）。`usage` 字段定义与 [result-generated](#9cb9c5831c7cs) 一致。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json title="请求：finish-task"
      {
        "header": {
          "action": "finish-task",
          "task_id": "1a8804af-8782-4710-8771-1b4f885286bc",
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
          "task_id": "1a8804af-8782-4710-8771-1b4f885286bc",
          "event": "task-finished",
          "attributes": {}
        },
        "payload": {
          "output": {},
          "usage": {
            "duration": 6,
            "input_tokens": 80,
            "output_tokens": 16,
            "total_tokens": 96
          }
        }
      }
      ```
    </div>
  </div>
</div>

## task-failed <span id="3fb17b3b199fy" />

任务失败。通过 `error_code` 和 `error_message` 获取错误原因。WebSocket 连接在任务失败后会被关闭，无法复用。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>header</code><span className="rkb-api-type">object</span></div>

        <div className="rkb-api-children">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span></div>

            <div className="rkb-api-description">
              客户端生成的任务 ID（UUID 格式）。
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
              错误类型描述。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>error\_message</code><span className="rkb-api-type">string</span></div>

            <div className="rkb-api-description">
              具体错误原因。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>attributes</code><span className="rkb-api-type">object</span></div>

            <div className="rkb-api-description">
              附加属性（通常为空）。
            </div>
          </div>
        </div>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>payload</code><span className="rkb-api-type">object</span></div>

        <div className="rkb-api-description">
          固定为`{}`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      以下请求使用不支持的音频格式，用于展示 `task-failed`。错误码和错误信息随失败原因而变化。

      ```json title="请求：run-task"
      {
        "header": {
          "action": "run-task",
          "task_id": "5927b897-6890-45cd-9b85-bc58bdaaadfb",
          "streaming": "duplex"
        },
        "payload": {
          "input": {},
          "task_group": "audio",
          "task": "asr",
          "function": "recognition",
          "model": "qwen-audio-3.1-asr-flash-message",
          "parameters": {
            "format": "invalid-format",
            "sample_rate": 16000
          }
        }
      }
      ```

      ```json title="返回：task-failed"
      {
        "header": {
          "task_id": "5927b897-6890-45cd-9b85-bc58bdaaadfb",
          "event": "task-failed",
          "error_code": "UNSUPPORTED_FORMAT",
          "error_message": "UNSUPPORTED_FORMAT"
        },
        "payload": {}
      }
      ```
    </div>
  </div>
</div>
