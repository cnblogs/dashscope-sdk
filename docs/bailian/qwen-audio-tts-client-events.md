> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-Audio-TTS客户端事件

> Qwen-Audio-TTS 客户端事件参考，介绍 run-task、continue-task、finish-task 的字段、发送顺序及对应服务端事件。

<meta property="og:title" content="Qwen-Audio-TTS客户端事件" />

## 事件交互流程

1. 发送 [run-task](/zh/model-studio/qwen-audio-tts-client-events#run-task) 启动并配置任务，等待 [task-started](/zh/model-studio/qwen-audio-tts-server-events#task-started)。
2. 收到 `task-started` 后，通过 [continue-task](/zh/model-studio/qwen-audio-tts-client-events#continue-task) 发送文本，同时接收 [result-generated](/zh/model-studio/qwen-audio-tts-server-events#result-generated) 和合成音频。
3. 文本全部发送完毕后，发送 [finish-task](/zh/model-studio/qwen-audio-tts-client-events#finish-task)，继续接收剩余结果和音频，直到收到 [task-finished](/zh/model-studio/qwen-audio-tts-server-events#task-finished)；任务失败时返回 [task-failed](/zh/model-studio/qwen-audio-tts-server-events#task-failed)。

`result-generated` 返回句子元信息，音频数据通过独立通道传输：WebSocket 使用二进制帧，AOQ 使用 Audio Track。连接、鉴权和音频传输方式请参见 [WebSocket API](/zh/model-studio/qwen-audio-tts-websocket-api) 或 [AOQ 接入](/zh/model-studio/qwen-audio-tts-aoq-access)。

## run-task <span id="h3runtask" />

建立连接后，客户端立即发送 `run-task` 事件，启动语音合成任务并设置模型、音色、采样率等参数。

<Tip>
  **收到 `task-started` 后才能发送 `continue-task`。** `run-task` 只用于启动和配置任务，待合成文本通过 `continue-task` 发送。
</Tip>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>header</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

        <div className="rkb-api-children">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>action</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            <div className="rkb-api-description">
              指令类型，固定为 `run-task`。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            <div className="rkb-api-description">
              客户端生成的任务 ID（UUID 格式），用于关联后续事件。和后续 `continue-task`、`finish-task` 中的 `task_id` 保持一致。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>streaming</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            <div className="rkb-api-description">
              固定为 `duplex`
            </div>
          </div>
        </div>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>payload</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

        <div className="rkb-api-children">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>task\_group</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            <div className="rkb-api-description">
              任务组，固定为 `audio`。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>task</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            <div className="rkb-api-description">
              任务类型，固定为 `tts`。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>function</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            <div className="rkb-api-description">
              功能类型，固定为 `SpeechSynthesizer`。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            <div className="rkb-api-description">
              模型名称。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>parameters</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

            <div className="rkb-api-description">
              语音合成参数。
            </div>

            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>text\_type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                <div className="rkb-api-description">
                  固定为 `PlainText`。
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                <div className="rkb-api-description">
                  语音合成所使用的音色。

                  - <strong>系统音色</strong>：参见[Qwen-Audio-TTS音色列表](/zh/model-studio/qwen-audio-tts-voice-list)
                  - <strong>复刻音色</strong>：通过音色复刻功能定制
                  - <strong>音色设计音色</strong>：通过音色设计功能定制
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>format</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

                <div className="rkb-api-description">
                  音频编码格式。

                  取值范围：

                  - `pcm`
                  - `wav`
                  - `mp3`（默认）
                  - `opus`
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>sample\_rate</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

                <div className="rkb-api-description">
                  音频采样率（Hz）。

                  取值范围：8000, 16000, 22050（默认）, 24000, 44100, 48000。
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>volume</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

                <div className="rkb-api-description">
                  音量。

                  默认值：50。

                  取值范围：\[0, 100]。
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>rate</code><span className="rkb-api-type">float</span><span className="rkb-api-optional">可选</span></div>

                <div className="rkb-api-description">
                  语速。

                  默认值：1.0。

                  取值范围：\[0.5, 2.0]。
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>pitch</code><span className="rkb-api-type">float</span><span className="rkb-api-optional">可选</span></div>

                <div className="rkb-api-description">
                  音调。

                  默认值：1.0。

                  取值范围：\[0.5, 2.0]。
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>bit\_rate</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

                <div className="rkb-api-description">
                  音频码率（kbps）。音频格式为`mp3`或`opus`时，支持通过`bit_rate`参数调整码率。

                  默认值：32。

                  取值范围：\[6, 510]。
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>enable\_ssml</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

                <div className="rkb-api-description">
                  是否开启 SSML 功能。

                  默认值：`false`。

                  <Note>
                    设为 `true` 后，仅允许发送一次 `continue-task` 指令。
                  </Note>

                  SSML 的使用限制（支持的模型、音色和接口），请参见[使用限制](/zh/model-studio/ssml-latex-user-guide#sl01_constraint_h3)。
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>word\_timestamp\_enabled</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

                <div className="rkb-api-description">
                  是否开启字级别时间戳。

                  默认值：`false`。

                  <Note>
                    仅在流式输出模式下可用。支持复刻音色；支持的系统音色请参见[Qwen-Audio-TTS音色列表](/zh/model-studio/qwen-audio-tts-voice-list)。
                  </Note>
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>seed</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

                <div className="rkb-api-description">
                  生成时使用的随机数种子，用于控制合成结果的随机性。在模型版本、文本、音色及其他参数均相同的前提下，使用相同的 `seed` 有助于获得相近的合成结果，但不保证结果完全一致。由于模型推理具有非确定性，合成音频的时长可能存在差异。

                  默认值0。

                  取值范围：\[0, 65535]。
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>language\_hints</code><span className="rkb-api-type">array\[string]</span><span className="rkb-api-optional">可选</span></div>

                <div className="rkb-api-description">
                  <Note>
                    使用 qwen-audio-3.1-tts-flash 的多语种与方言音色时，可通过此参数指定语种或方言。具体用法请参见[多语种与方言音色的设置方法](/zh/model-studio/qwen-audio-tts-voice-list#qwen-tts31-language-hints)。
                  </Note>

                  指定语音合成的目标语言，提升合成效果。

                  当数字、缩写、符号等朗读方式或者小语种合成效果不符合预期时使用，例如：

                  - 数字朗读方式不符合预期，“hello, this is 110”读成“hello, this is one one zero”而非“hello, this is 幺幺零”
                  - 符号朗读不准确，“@”读成“艾特”而非“at”
                  - 小语种合成效果差，合成不自然

                  <Accordion title="取值范围">
                    * `zh`：中文
                    * `en`：英语
                    * `fr`：法语
                    * `de`：德语
                    * `ja`：日语
                    * `ko`：韩语
                    * `ru`：俄语
                    * `pt`：葡萄牙语
                    * `th`：泰语
                    * `id`：印尼语
                    * `vi`：越南语
                    * `es`：西班牙语
                    * `it`：意大利语
                    * `ms`：马来西亚语
                    * `fil`：菲律宾语
                    * `ar`：阿拉伯语
                    * `other`：其他语种（适用于 qwen-audio-3.1-tts-flash）

                      保加利亚语、荷兰语、匈牙利语、罗马尼亚语、丹麦语、克罗地亚语、希腊语、捷克语、挪威语、瑞典语、印地语、斯洛伐克语、芬兰语、乌尔都语、塞尔维亚语、墨西哥西班牙语、立陶宛语、拉脱维亚语、土耳其语、波斯语、希伯来语、蒙古语、斯洛文尼亚语、阿塞拜疆语、波兰语、加泰罗尼亚语、高棉语、巴西葡萄牙语、老挝语、格鲁吉亚语、南非荷兰语、尼泊尔语、白俄罗斯语、马拉雅拉姆语、卢森堡语、阿尔巴尼亚语、泰米尔语、僧伽罗语、泰卢固语、爱沙尼亚语、宿务语、波斯尼亚语、缅甸语、亚美尼亚语、拉丁语、冰岛语、马耳他语、斯瓦希里语、哈萨克语、塞舌尔克里奥尔语、乌克兰语。
                  </Accordion>

                  <Note>
                    - 此参数为数组，但当前版本仅处理第一个元素，因此建议只传入一个值。
                    - 此参数用于指定语音合成的目标语言，该设置与音色复刻时的样本音频的语种无关。如需设置复刻任务的源语言，请参见<Link href="/zh/model-studio/voice-clone-design-http-api#h2-create">音色复刻API参考</Link>。
                  </Note>
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>instruction</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

                <div className="rkb-api-description">
                  设置指令，用于控制方言、情感或角色等合成效果。具体使用说明请参见[指令控制](/zh/model-studio/realtime-tts-user-guide#12884a10929p9)。
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>enable\_aigc\_tag</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

                <div className="rkb-api-description">
                  是否在生成的音频中添加AIGC隐性标识。设置为`true`时，会将隐性标识嵌入到支持格式（`wav`/`mp3`/`opus`）的音频中。

                  默认值：`false`。
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>aigc\_propagator</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

                <div className="rkb-api-description">
                  设置AIGC隐性标识中的 `ContentPropagator` 字段，用于标识内容的传播者。仅在 `enable_aigc_tag` 为 `true` 时生效。

                  默认值：阿里云UID。
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>aigc\_propagate\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

                <div className="rkb-api-description">
                  设置AIGC隐性标识中的 `PropagateID` 字段，用于唯一标识一次具体的传播行为。仅在 `enable_aigc_tag` 为 `true` 时生效。

                  默认值：本次语音合成请求Request ID。
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>hot\_fix</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

                <div className="rkb-api-description">
                  文本热修复配置，用于自定义指定词语的发音或对待合成文本进行替换。

                  参数介绍：

                  - `pronunciation`：自定义发音。指定词语的拼音标注，用于纠正默认发音不准确的情况。
                  - `replace`：文本替换。在语音合成前将指定词语替换为目标文本，替换后的文本将作为实际合成内容。

                  以下示例用拼音标注中文词语的发音，并替换待合成文本。

                  ```json
                  {
                    "hot_fix": {
                      "pronunciation": [
                        {
                          "天气": "tian1 qi4"
                        }
                      ],
                      "replace": [
                        {
                          "今天": "金天"
                        }
                      ]
                    }
                  }
                  ```
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>enable\_llm\_tn</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

                <div className="rkb-api-description">
                  是否启用智能文本规范化。默认值为 `true`。

                  - `true`：使用大模型根据上下文判断数字、单位等的含义，选择合适的读法。开启后，首段音频（首包）的返回时间会延长。
                  - `false`：不使用大模型进行文本规范化。

                  **示例**

                  - 输入：请把 305 份资料送到 305 号会议室。
                  - 读法：请把三百零五份资料送到三零五号会议室。
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>enable\_markdown\_filter</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

                <div className="rkb-api-description">
                  是否启用 Markdown 过滤。启用后，服务会在合成前将 Markdown 转换成适合朗读的文本。

                  默认值：`false`。设为 `true` 启用。
                </div>
              </div>
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>input</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

            <div className="rkb-api-description">
              输入数据：固定为空对象 `{}`，待合成文本通过 `continue-task` 指令发送。
            </div>
          </div>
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

## continue-task <span id="h3continuetask" />

收到 `task-started` 后，客户端发送 `continue-task` 事件提交待合成文本。文本可一次性发送，也可分段按顺序发送。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>header</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

        <div className="rkb-api-children">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>action</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            <div className="rkb-api-description">
              指令类型，固定为 `continue-task`。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            <div className="rkb-api-description">
              任务 ID（UUID 格式），需要和 `run-task` 中的 `task_id` 保持一致。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>streaming</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            <div className="rkb-api-description">
              固定为 `duplex`。
            </div>
          </div>
        </div>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>payload</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

        <div className="rkb-api-children">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>input</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

            <div className="rkb-api-description">
              包含待合成文本。
            </div>

            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                <div className="rkb-api-description">
                  待合成文本。单次最多 20000 字符，累计最多 200000 字符。

                  <Note>
                    发送间隔不得超过 23 秒，否则连接超时。
                  </Note>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json title="请求：continue-task"
      {
        "header": {
          "action": "continue-task",
          "task_id": "a39861ca-2fd0-4d6e-a75c-79aa66a5c2d6",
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
          "task_id": "a39861ca-2fd0-4d6e-a75c-79aa66a5c2d6",
          "event": "result-generated",
          "attributes": {
            "x-dashscope-inner-response-type": "ws"
          }
        },
        "payload": {
          "output": {
            "sentence": {
              "index": 0,
              "words": []
            },
            "type": "sentence-begin",
            "original_text": "你好，欢迎使用语音合成。",
            "normalized_text": "你好，欢迎使用语音合成。"
          }
        }
      }
      ```
    </div>
  </div>
</div>

## finish-task <span id="h3finishtask" />

所有文本发送完毕后，客户端立即发送 `finish-task` 事件，通知服务端文本发送完毕并请求结束任务。如需取消当前轮次的合成，可在 `input` 中将 `directive` 设为 `cancel`。

<Tip>
  **发送 `finish-task` 后，仍需接收剩余合成结果和音频，直到收到 `task-finished`。** 取消任务时，服务端停止输出后续音频并返回 `task-finished`。
</Tip>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>header</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

        <div className="rkb-api-children">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>action</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            <div className="rkb-api-description">
              指令类型，固定为 `finish-task`。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            <div className="rkb-api-description">
              任务 ID（UUID 格式），需要和 `run-task` 中的 `task_id` 保持一致。
            </div>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>streaming</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            <div className="rkb-api-description">
              固定为 `duplex`
            </div>
          </div>
        </div>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>payload</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

        <div className="rkb-api-children">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>input</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

            <div className="rkb-api-description">
              任务输入。为空对象 `{}` 时表示正常结束任务；包含 `directive` 时可用于取消当前轮次的语音合成任务。
            </div>

            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>directive</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

                <div className="rkb-api-description">
                  控制任务结束行为。当前仅支持取值为 `cancel`，表示取消当前轮次的语音合成任务，服务端会立即返回 `task-finished` 事件，且不会输出后续音频。

                  取消后，可在当前 WebSocket 连接上重新发起语音合成任务（发送新的 `run-task` 事件），无需重新建立连接。
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      <Tabs>
        <Tab title="正常结束">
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
        </Tab>

        <Tab title="取消任务">
          ```json title="请求：finish-task"
          {
            "header": {
              "action": "finish-task",
              "task_id": "8dc46e0b-080a-4a40-bd6a-91d329221de1",
              "streaming": "duplex"
            },
            "payload": {
              "input": {
                "directive": "cancel"
              }
            }
          }
          ```

          ```json title="返回：task-finished"
          {
            "header": {
              "task_id": "8dc46e0b-080a-4a40-bd6a-91d329221de1",
              "event": "task-finished",
              "attributes": {
                "x-dashscope-inner-response-type": "ws"
              }
            },
            "payload": {
              "output": {}
            }
          }
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>
