> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-Audio-ASR-Streaming服务端事件

> Qwen-Audio-ASR-Streaming 服务端事件参考，介绍任务启动、识别结果、任务完成和任务失败的字段及对应请求。

<meta property="og:title" content="Qwen-Audio-ASR-Streaming服务端事件" />

## 事件交互流程

1. 发送 [run-task](/zh/model-studio/qwen-audio-asr-streaming-client-events#run-task)，收到 [task-started](/zh/model-studio/qwen-audio-asr-streaming-server-events#task-started) 后开始发送音频。
2. 持续发送音频，同时接收 [result-generated](/zh/model-studio/qwen-audio-asr-streaming-server-events#result-generated)。
3. 音频发送完毕后发送 [finish-task](/zh/model-studio/qwen-audio-asr-streaming-client-events#finish-task)，继续接收结果，直到收到 [task-finished](/zh/model-studio/qwen-audio-asr-streaming-server-events#task-finished)；任务失败时返回 [task-failed](/zh/model-studio/qwen-audio-asr-streaming-server-events#task-failed)。

音频数据不通过 `run-task` 发送：WebSocket 使用二进制帧，AOQ 使用 Audio Track。连接、鉴权和音频传输方式请参见 [WebSocket API](/zh/model-studio/qwen-audio-asr-streaming-websocket-api) 或 [AOQ 接入](/zh/model-studio/qwen-audio-asr-streaming-aoq-access)。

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
          "task_id": "3756efcf-8388-41c8-832a-9a70bf046f55",
          "streaming": "duplex"
        },
        "payload": {
          "task_group": "audio",
          "task": "asr",
          "function": "recognition",
          "model": "qwen-audio-3.1-asr-flash-streaming",
          "parameters": {
            "format": "pcm",
            "sample_rate": 16000
          },
          "input": {}
        }
      }
      ```

      ```json title="返回：task-started"
      {
        "header": {
          "task_id": "3756efcf-8388-41c8-832a-9a70bf046f55",
          "task_uuid": "69dc7ec7af9a40118edc548ac3f3d2b4",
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

返回识别结果，包括句子开始、中间结果、句子最终结果和心跳。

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

            <div className="rkb-api-description">
              <Note>
                识别正文读取 `payload.output.sentence.text`。`payload.output.text` 由字词文本和标点拼接，可能与正文不同；`payload.output.output` 为兼容结构，无需重复处理。
              </Note>
            </div>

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
                    <div className="rkb-api-field-head"><code>end\_time</code><span className="rkb-api-type">integer | null</span></div>

                    <div className="rkb-api-description">
                      句子结束时间（ms）。 中间结果或心跳中可能为 `null`。
                    </div>
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

                    <div className="rkb-api-description">
                      识别文本。
                    </div>
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>sentence\_begin</code><span className="rkb-api-type">boolean</span></div>

                    <div className="rkb-api-description">
                      用于标识句子开始。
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

                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>fixed</code><span className="rkb-api-type">boolean</span></div>

                        <div className="rkb-api-description">
                          当前字词是否已稳定。`true` 表示已稳定，`false` 表示后续仍可能调整。该字段不能代替句子结束标记 `sentence_end`。
                        </div>
                      </div>
                    </div>
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>stash</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

                    <div className="rkb-api-description">
                      暂存的下一句识别结果，在当前句结束时提前返回下一句已识别的内容。可用于实时预览，但不要将 `stash.text` 直接追加到最终正文。

                      收到对应 `sentence_id` 的新结果时，覆盖暂存预览；收到空的暂存内容时，清除对应预览。不需要提前展示下一句时，可忽略此字段。

                      没有下一句内容时，也可能返回空的暂存结果：`text` 为 `""`，`words` 为 `[]`，`begin_time` 和 `current_time` 均为当前识别位置。
                    </div>

                    <div className="rkb-api-children">
                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>sentence\_id</code><span className="rkb-api-type">integer</span></div>

                        <div className="rkb-api-description">
                          暂存内容所属的句子编号，通常为当前句子编号加 1。
                        </div>
                      </div>

                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

                        <div className="rkb-api-description">
                          下一句已识别的临时文本。
                        </div>
                      </div>

                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>begin\_time</code><span className="rkb-api-type">integer</span></div>

                        <div className="rkb-api-description">
                          暂存内容的开始时间，相对于音频起点，单位为毫秒。
                        </div>
                      </div>

                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>current\_time</code><span className="rkb-api-type">integer</span></div>

                        <div className="rkb-api-description">
                          暂存内容当前识别到的位置，单位为毫秒。
                        </div>
                      </div>

                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>words</code><span className="rkb-api-type">array\[object]</span></div>

                        <div className="rkb-api-description">
                          暂存内容对应的字词信息。未返回字词信息时为空数组。
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

                <div className="rkb-api-description">
                  请求追踪 ID，用于日志查询和问题排查，建议保留。
                </div>
              </div>
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object</span></div>

            <div className="rkb-api-description">
              <span id="usage-fields" />

              `usage` 为当前任务的累计用量，部分中间结果可能不包含该字段。不要将各事件中的 `usage` 相加。

              - qwen-audio-3.0-asr-flash-streaming：按音频时长计费，对应 `duration`。
              - qwen-audio-3.1-asr-flash-streaming：按 Token 计费，对应 `input_tokens`、`output_tokens` 和 `total_tokens`。

              <Note>
                优先读取 `payload.usage`，不要与 `payload.output.usage` 重复计量。
              </Note>
            </div>

            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>duration</code><span className="rkb-api-type">integer</span></div>

                <div className="rkb-api-description">
                  累计音频时长（秒）。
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
                  累计 Token 总数，为输入和输出 Token 数之和。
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
          收到 `task-started` 后，发送音频。以下示例为服务端随后返回的一条 `result-generated` 事件；音频通过二进制帧（WebSocket）或 Audio Track（AOQ）发送。

          ```json title="请求：run-task"
          {
            "header": {
              "action": "run-task",
              "task_id": "3756efcf-8388-41c8-832a-9a70bf046f55",
              "streaming": "duplex"
            },
            "payload": {
              "task_group": "audio",
              "task": "asr",
              "function": "recognition",
              "model": "qwen-audio-3.1-asr-flash-streaming",
              "parameters": {
                "format": "pcm",
                "sample_rate": 16000
              },
              "input": {}
            }
          }
          ```

          ```json title="返回：result-generated"
          {
            "header": {
              "task_id": "3756efcf-8388-41c8-832a-9a70bf046f55",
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
                  "channel_id": 0,
                  "sentence_end": false,
                  "sentence_begin": true,
                  "words": []
                },
                "text": "",
                "request_id": "3756efcf-8388-41c8-832a-9a70bf046f55",
                "output": {
                  "sentence": {
                    "sentence_id": 1,
                    "begin_time": 0,
                    "end_time": null,
                    "text": "",
                    "channel_id": 0,
                    "sentence_end": false,
                    "sentence_begin": true,
                    "words": []
                  },
                  "text": "",
                  "request_id": "3756efcf-8388-41c8-832a-9a70bf046f55"
                }
              }
            }
          }
          ```
        </Tab>

        <Tab title="中间结果">
          收到 `task-started` 后，发送音频。以下示例为服务端随后返回的一条 `result-generated` 事件；音频通过二进制帧（WebSocket）或 Audio Track（AOQ）发送。

          ```json title="请求：run-task"
          {
            "header": {
              "action": "run-task",
              "task_id": "3756efcf-8388-41c8-832a-9a70bf046f55",
              "streaming": "duplex"
            },
            "payload": {
              "task_group": "audio",
              "task": "asr",
              "function": "recognition",
              "model": "qwen-audio-3.1-asr-flash-streaming",
              "parameters": {
                "format": "pcm",
                "sample_rate": 16000
              },
              "input": {}
            }
          }
          ```

          ```json title="返回：result-generated"
          {
            "header": {
              "task_id": "3756efcf-8388-41c8-832a-9a70bf046f55",
              "event": "result-generated",
              "attributes": {}
            },
            "payload": {
              "output": {
                "sentence": {
                  "sentence_id": 1,
                  "begin_time": 0,
                  "end_time": null,
                  "text": "情感",
                  "channel_id": 0,
                  "sentence_end": false,
                  "words": [
                    {
                      "begin_time": 0,
                      "end_time": 320,
                      "text": "情感",
                      "punctuation": "",
                      "fixed": false,
                      "speaker_id": null
                    }
                  ]
                },
                "text": "情感",
                "request_id": "3756efcf-8388-41c8-832a-9a70bf046f55",
                "output": {
                  "sentence": {
                    "sentence_id": 1,
                    "begin_time": 0,
                    "end_time": null,
                    "text": "情感",
                    "channel_id": 0,
                    "sentence_end": false,
                    "words": [
                      {
                        "begin_time": 0,
                        "end_time": 320,
                        "text": "情感",
                        "punctuation": "",
                        "fixed": false,
                        "speaker_id": null
                      }
                    ]
                  },
                  "text": "情感",
                  "request_id": "3756efcf-8388-41c8-832a-9a70bf046f55"
                }
              }
            }
          }
          ```
        </Tab>

        <Tab title="句子最终结果">
          收到 `task-started` 后，发送音频。以下示例为服务端随后返回的一条 `result-generated` 事件；音频通过二进制帧（WebSocket）或 Audio Track（AOQ）发送。

          ```json title="请求：run-task"
          {
            "header": {
              "action": "run-task",
              "task_id": "3756efcf-8388-41c8-832a-9a70bf046f55",
              "streaming": "duplex"
            },
            "payload": {
              "task_group": "audio",
              "task": "asr",
              "function": "recognition",
              "model": "qwen-audio-3.1-asr-flash-streaming",
              "parameters": {
                "format": "pcm",
                "sample_rate": 16000
              },
              "input": {}
            }
          }
          ```

          ```json title="返回：result-generated"
          {
            "header": {
              "task_id": "3756efcf-8388-41c8-832a-9a70bf046f55",
              "event": "result-generated",
              "attributes": {}
            },
            "payload": {
              "output": {
                "sentence": {
                  "sentence_id": 1,
                  "begin_time": 160,
                  "end_time": 6360,
                  "text": "请把漆原项目的报告发给罗科，下周我们要上线悬枢系统。",
                  "channel_id": 0,
                  "sentence_end": true,
                  "words": [
                    {
                      "begin_time": 160,
                      "end_time": 600,
                      "text": "请把",
                      "punctuation": "",
                      "fixed": true,
                      "speaker_id": null
                    },
                    {
                      "begin_time": 600,
                      "end_time": 840,
                      "text": "漆",
                      "punctuation": "",
                      "fixed": true,
                      "speaker_id": null
                    },
                    {
                      "begin_time": 840,
                      "end_time": 1160,
                      "text": "原",
                      "punctuation": "",
                      "fixed": true,
                      "speaker_id": null
                    },
                    {
                      "begin_time": 1160,
                      "end_time": 1680,
                      "text": "项目的",
                      "punctuation": "",
                      "fixed": true,
                      "speaker_id": null
                    },
                    {
                      "begin_time": 1680,
                      "end_time": 2160,
                      "text": "报告",
                      "punctuation": "",
                      "fixed": true,
                      "speaker_id": null
                    },
                    {
                      "begin_time": 2160,
                      "end_time": 2600,
                      "text": "发给",
                      "punctuation": "",
                      "fixed": true,
                      "speaker_id": null
                    },
                    {
                      "begin_time": 2600,
                      "end_time": 2840,
                      "text": "罗",
                      "punctuation": "",
                      "fixed": true,
                      "speaker_id": null
                    },
                    {
                      "begin_time": 2840,
                      "end_time": 3480,
                      "text": "科",
                      "punctuation": "，",
                      "fixed": true,
                      "speaker_id": null
                    },
                    {
                      "begin_time": 3480,
                      "end_time": 4000,
                      "text": "下周",
                      "punctuation": "",
                      "fixed": true,
                      "speaker_id": null
                    },
                    {
                      "begin_time": 4000,
                      "end_time": 4520,
                      "text": "我们要",
                      "punctuation": "",
                      "fixed": true,
                      "speaker_id": null
                    },
                    {
                      "begin_time": 4520,
                      "end_time": 5160,
                      "text": "上线",
                      "punctuation": "",
                      "fixed": true,
                      "speaker_id": null
                    },
                    {
                      "begin_time": 5160,
                      "end_time": 5440,
                      "text": "悬",
                      "punctuation": "",
                      "fixed": true,
                      "speaker_id": null
                    },
                    {
                      "begin_time": 5440,
                      "end_time": 5680,
                      "text": "枢",
                      "punctuation": "",
                      "fixed": true,
                      "speaker_id": null
                    },
                    {
                      "begin_time": 5680,
                      "end_time": 5900,
                      "text": "系",
                      "punctuation": "",
                      "fixed": true,
                      "speaker_id": null
                    },
                    {
                      "begin_time": 5900,
                      "end_time": 6360,
                      "text": "统",
                      "punctuation": "。",
                      "fixed": true,
                      "speaker_id": null
                    }
                  ],
                  "stash": {
                    "sentence_id": 2,
                    "text": "",
                    "begin_time": 6360,
                    "current_time": 6360,
                    "words": []
                  }
                },
                "text": "请把漆原项目的报告发给罗科，下周我们要上线悬枢系统。",
                "request_id": "3756efcf-8388-41c8-832a-9a70bf046f55",
                "output": {
                  "sentence": {
                    "sentence_id": 1,
                    "begin_time": 160,
                    "end_time": 6360,
                    "text": "请把漆原项目的报告发给罗科，下周我们要上线悬枢系统。",
                    "channel_id": 0,
                    "sentence_end": true,
                    "words": [
                      {
                        "begin_time": 160,
                        "end_time": 600,
                        "text": "请把",
                        "punctuation": "",
                        "fixed": true,
                        "speaker_id": null
                      },
                      {
                        "begin_time": 600,
                        "end_time": 840,
                        "text": "漆",
                        "punctuation": "",
                        "fixed": true,
                        "speaker_id": null
                      },
                      {
                        "begin_time": 840,
                        "end_time": 1160,
                        "text": "原",
                        "punctuation": "",
                        "fixed": true,
                        "speaker_id": null
                      },
                      {
                        "begin_time": 1160,
                        "end_time": 1680,
                        "text": "项目的",
                        "punctuation": "",
                        "fixed": true,
                        "speaker_id": null
                      },
                      {
                        "begin_time": 1680,
                        "end_time": 2160,
                        "text": "报告",
                        "punctuation": "",
                        "fixed": true,
                        "speaker_id": null
                      },
                      {
                        "begin_time": 2160,
                        "end_time": 2600,
                        "text": "发给",
                        "punctuation": "",
                        "fixed": true,
                        "speaker_id": null
                      },
                      {
                        "begin_time": 2600,
                        "end_time": 2840,
                        "text": "罗",
                        "punctuation": "",
                        "fixed": true,
                        "speaker_id": null
                      },
                      {
                        "begin_time": 2840,
                        "end_time": 3480,
                        "text": "科",
                        "punctuation": "，",
                        "fixed": true,
                        "speaker_id": null
                      },
                      {
                        "begin_time": 3480,
                        "end_time": 4000,
                        "text": "下周",
                        "punctuation": "",
                        "fixed": true,
                        "speaker_id": null
                      },
                      {
                        "begin_time": 4000,
                        "end_time": 4520,
                        "text": "我们要",
                        "punctuation": "",
                        "fixed": true,
                        "speaker_id": null
                      },
                      {
                        "begin_time": 4520,
                        "end_time": 5160,
                        "text": "上线",
                        "punctuation": "",
                        "fixed": true,
                        "speaker_id": null
                      },
                      {
                        "begin_time": 5160,
                        "end_time": 5440,
                        "text": "悬",
                        "punctuation": "",
                        "fixed": true,
                        "speaker_id": null
                      },
                      {
                        "begin_time": 5440,
                        "end_time": 5680,
                        "text": "枢",
                        "punctuation": "",
                        "fixed": true,
                        "speaker_id": null
                      },
                      {
                        "begin_time": 5680,
                        "end_time": 5900,
                        "text": "系",
                        "punctuation": "",
                        "fixed": true,
                        "speaker_id": null
                      },
                      {
                        "begin_time": 5900,
                        "end_time": 6360,
                        "text": "统",
                        "punctuation": "。",
                        "fixed": true,
                        "speaker_id": null
                      }
                    ],
                    "stash": {
                      "sentence_id": 2,
                      "text": "",
                      "begin_time": 6360,
                      "current_time": 6360,
                      "words": []
                    }
                  },
                  "text": "请把漆原项目的报告发给罗科，下周我们要上线悬枢系统。",
                  "request_id": "3756efcf-8388-41c8-832a-9a70bf046f55"
                },
                "usage": {
                  "duration": 6,
                  "input_tokens": 80,
                  "output_tokens": 16,
                  "total_tokens": 96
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

        <Tab title="心跳">
          在 `run-task` 中设置 `heartbeat=true`，持续发送静音音频。以下示例展示服务端返回的心跳事件。

          ```json title="请求：run-task"
          {
            "header": {
              "action": "run-task",
              "task_id": "eac269a3-a31d-417a-979d-51066926d8a6",
              "streaming": "duplex"
            },
            "payload": {
              "task_group": "audio",
              "task": "asr",
              "function": "recognition",
              "model": "qwen-audio-3.1-asr-flash-streaming",
              "parameters": {
                "format": "pcm",
                "sample_rate": 16000,
                "heartbeat": true
              },
              "input": {}
            }
          }
          ```

          ```json title="返回：result-generated"
          {
            "header": {
              "task_id": "eac269a3-a31d-417a-979d-51066926d8a6",
              "event": "result-generated",
              "attributes": {}
            },
            "payload": {
              "output": {
                "sentence": {
                  "sentence_id": 0,
                  "begin_time": 0,
                  "end_time": null,
                  "text": "",
                  "channel_id": 0,
                  "speaker_id": null,
                  "sentence_end": false,
                  "heartbeat": true,
                  "words": []
                },
                "text": "",
                "request_id": "eac269a3-a31d-417a-979d-51066926d8a6",
                "output": {
                  "sentence": {
                    "sentence_id": 0,
                    "begin_time": 0,
                    "end_time": null,
                    "text": "",
                    "channel_id": 0,
                    "speaker_id": null,
                    "sentence_end": false,
                    "heartbeat": true,
                    "words": []
                  },
                  "text": "",
                  "request_id": "eac269a3-a31d-417a-979d-51066926d8a6"
                }
              },
              "usage": {
                "duration": 2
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

任务处理完成。收到该事件后，本次任务的识别结果已返回完毕。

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

        <div className="rkb-api-children">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object</span></div>

            <div className="rkb-api-description">
              任务结束时的累计用量。字段含义与 <Link href="#usage-fields"><code>result-generated.usage</code></Link>相同。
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
          "task_id": "3756efcf-8388-41c8-832a-9a70bf046f55",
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
          "task_id": "3756efcf-8388-41c8-832a-9a70bf046f55",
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
          "task_id": "9272a5a2-8df4-4f2d-af0e-e544c17f3e42",
          "streaming": "duplex"
        },
        "payload": {
          "task_group": "audio",
          "task": "asr",
          "function": "recognition",
          "model": "qwen-audio-3.1-asr-flash-streaming",
          "parameters": {
            "format": "invalid-format",
            "sample_rate": 16000
          },
          "input": {}
        }
      }
      ```

      ```json title="返回：task-failed"
      {
        "header": {
          "task_id": "9272a5a2-8df4-4f2d-af0e-e544c17f3e42",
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
