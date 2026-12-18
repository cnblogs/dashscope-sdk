> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# CosyVoice服务端事件

> CosyVoice 服务端事件参考，介绍任务启动、句子合成、任务完成和任务失败的字段及对应请求。

<meta property="og:title" content="CosyVoice服务端事件" />

## 事件交互流程

1. 发送 [run-task](/zh/model-studio/cosyvoice-client-events#run-task) 启动并配置任务，等待 [task-started](/zh/model-studio/cosyvoice-server-events#task-started)。
2. 收到 `task-started` 后，通过 [continue-task](/zh/model-studio/cosyvoice-client-events#continue-task) 发送文本，同时接收 [result-generated](/zh/model-studio/cosyvoice-server-events#result-generated) 和合成音频。
3. 文本全部发送完毕后，发送 [finish-task](/zh/model-studio/cosyvoice-client-events#finish-task)，继续接收剩余结果和音频，直到收到 [task-finished](/zh/model-studio/cosyvoice-server-events#task-finished)；任务失败时返回 [task-failed](/zh/model-studio/cosyvoice-server-events#task-failed)。

`result-generated` 返回句子元信息，音频数据通过独立通道传输：WebSocket 使用二进制帧，AOQ 使用 Audio Track。连接、鉴权和音频传输方式请参见 [WebSocket API](/zh/model-studio/cosyvoice-websocket-api) 或 [AOQ 接入](/zh/model-studio/cosyvoice-aoq-access)。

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
          "task_id": "24a2157d-7eb1-4e8e-958f-5af8acfa8929",
          "streaming": "duplex"
        },
        "payload": {
          "input": {},
          "task_group": "audio",
          "task": "tts",
          "function": "SpeechSynthesizer",
          "model": "cosyvoice-v3-plus",
          "parameters": {
            "text_type": "PlainText",
            "voice": "longanyang",
            "format": "mp3",
            "sample_rate": 22050
          }
        }
      }
      ```

      ```json title="返回：task-started"
      {
        "header": {
          "task_id": "24a2157d-7eb1-4e8e-958f-5af8acfa8929",
          "task_uuid": "477a77e06a26427eb9745a4f1b1366dc",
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
                  - `sentence-end`：句子结束，返回文本内容和累计字符数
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
              计费信息，在 `sentence-end` 事件中返回。

              <Note>
                `usage` 表示当前任务的累计用量，**不要将各事件中的 `usage` 相加**。任务完成后，以 `task-finished` 中的最终累计用量为准。
              </Note>
            </div>

            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>characters</code><span className="rkb-api-type">integer</span></div>

                <div className="rkb-api-description">
                  截止当前累计的计费字符数。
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
              "task_id": "23ff08d9-5c49-4ce8-88b8-d3c6b60591ea",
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
              "task_id": "23ff08d9-5c49-4ce8-88b8-d3c6b60591ea",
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
                      "begin_time": 0,
                      "end_time": 200
                    },
                    {
                      "text": "好",
                      "begin_index": 1,
                      "end_index": 2,
                      "begin_time": 400,
                      "end_time": 520
                    },
                    {
                      "text": "，",
                      "begin_index": 2,
                      "end_index": 3,
                      "begin_time": 520,
                      "end_time": 640
                    },
                    {
                      "text": "欢",
                      "begin_index": 3,
                      "end_index": 4,
                      "begin_time": 640,
                      "end_time": 680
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
              "task_id": "23ff08d9-5c49-4ce8-88b8-d3c6b60591ea",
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
              "task_id": "23ff08d9-5c49-4ce8-88b8-d3c6b60591ea",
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
                      "begin_time": 0,
                      "end_time": 200
                    },
                    {
                      "text": "好",
                      "begin_index": 1,
                      "end_index": 2,
                      "begin_time": 400,
                      "end_time": 520
                    },
                    {
                      "text": "，",
                      "begin_index": 2,
                      "end_index": 3,
                      "begin_time": 520,
                      "end_time": 640
                    },
                    {
                      "text": "欢",
                      "begin_index": 3,
                      "end_index": 4,
                      "begin_time": 640,
                      "end_time": 680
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
              "task_id": "23ff08d9-5c49-4ce8-88b8-d3c6b60591ea",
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
              "task_id": "23ff08d9-5c49-4ce8-88b8-d3c6b60591ea",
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
                      "begin_time": 0,
                      "end_time": 200
                    },
                    {
                      "text": "好",
                      "begin_index": 1,
                      "end_index": 2,
                      "begin_time": 400,
                      "end_time": 520
                    },
                    {
                      "text": "，",
                      "begin_index": 2,
                      "end_index": 3,
                      "begin_time": 520,
                      "end_time": 640
                    },
                    {
                      "text": "欢",
                      "begin_index": 3,
                      "end_index": 4,
                      "begin_time": 640,
                      "end_time": 920
                    },
                    {
                      "text": "迎",
                      "begin_index": 4,
                      "end_index": 5,
                      "begin_time": 920,
                      "end_time": 1080
                    },
                    {
                      "text": "使",
                      "begin_index": 5,
                      "end_index": 6,
                      "begin_time": 1120,
                      "end_time": 1280
                    },
                    {
                      "text": "用",
                      "begin_index": 6,
                      "end_index": 7,
                      "begin_time": 1280,
                      "end_time": 1400
                    },
                    {
                      "text": "语",
                      "begin_index": 7,
                      "end_index": 8,
                      "begin_time": 1440,
                      "end_time": 1680
                    },
                    {
                      "text": "音",
                      "begin_index": 8,
                      "end_index": 9,
                      "begin_time": 1720,
                      "end_time": 1920
                    },
                    {
                      "text": "合",
                      "begin_index": 9,
                      "end_index": 10,
                      "begin_time": 1920,
                      "end_time": 2080
                    },
                    {
                      "text": "成",
                      "begin_index": 10,
                      "end_index": 11,
                      "begin_time": 2120,
                      "end_time": 2280
                    },
                    {
                      "text": "。",
                      "begin_index": 11,
                      "end_index": 12,
                      "begin_time": 2280,
                      "end_time": 2800
                    }
                  ]
                },
                "type": "sentence-end",
                "original_text": "你好，欢迎使用语音合成。",
                "normalized_text": "你好，欢迎使用语音合成。"
              },
              "usage": {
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

            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>characters</code><span className="rkb-api-type">integer</span></div>

                <div className="rkb-api-description">
                  截止当前累计的计费字符数。
                </div>
              </div>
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
          "task_id": "24a2157d-7eb1-4e8e-958f-5af8acfa8929",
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
          "task_id": "24a2157d-7eb1-4e8e-958f-5af8acfa8929",
          "event": "task-finished",
          "attributes": {
            "x-dashscope-inner-response-type": "ws"
          }
        },
        "payload": {
          "output": {},
          "usage": {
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
          "task_id": "27928f57-cf3b-4f3d-a245-aef64895a3c9",
          "streaming": "duplex"
        },
        "payload": {
          "input": {},
          "task_group": "audio",
          "task": "tts",
          "function": "SpeechSynthesizer",
          "model": "cosyvoice-v3-plus",
          "parameters": {
            "text_type": "PlainText",
            "voice": "longanyang",
            "format": "invalid-format",
            "sample_rate": 22050
          }
        }
      }
      ```

      ```json title="返回：task-failed"
      {
        "header": {
          "task_id": "27928f57-cf3b-4f3d-a245-aef64895a3c9",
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
