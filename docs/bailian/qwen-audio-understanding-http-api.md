> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-Audio-Understanding HTTP API

> Qwen-Audio-Understanding HTTP API 参考，介绍音频与提示词输入、请求参数、响应字段及 SSE 流式输出。

## 调用模型

<Note>
  将 `{WorkspaceId}` 替换为[业务空间 ID](https://bailian.console.aliyun.com/cn-beijing/settings/workspace)，并将环境变量 `DASHSCOPE_API_KEY` 设为该地域的 [API Key](https://bailian.console.aliyun.com/cn-beijing/model/settings/api-key)。 各模型支持地域请参见[音频理解](/zh/model-studio/audio-understanding#支持的模型)。
</Note>

<div className="rkb-api">
  <Tabs>
    <Tab title="华北2（北京）">
      <div className="rkb-api-endpoint" role="group"><span className="rkb-api-method">POST</span>`https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/multimodal-generation/generation`</div>
    </Tab>

    <Tab title="新加坡">
      <div className="rkb-api-endpoint" role="group"><span className="rkb-api-method">POST</span>`https://{WorkspaceId}.ap-southeast-1.maas.aliyuncs.com/api/v1/services/aigc/multimodal-generation/generation`</div>
    </Tab>
  </Tabs>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ### 请求头

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          使用 `Bearer <API Key>` 格式，填写调用地域和业务空间对应的 [API Key](https://bailian.console.aliyun.com/cn-beijing/model/settings/api-key)。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Content-Type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          固定为 `application/json`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>X-DashScope-SSE</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          是否使用 SSE 流式输出，默认值为 `disable`。

          - `disable`：一次性返回 JSON 响应。
          - `enable`：通过 SSE 返回 `result` 事件。
        </div>
      </div>

      <div className="rkb-api-group">
        ### 请求体

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          模型名称，如 qwen-audio-3.1-understanding。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>instruction</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          人设描述，可不填。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>input</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

          输入内容。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>messages</code><span className="rkb-api-type">array</span><span className="rkb-api-required">必填</span></div>

              消息列表。

              <Note>
                当前仅支持一条 `user` 消息。
              </Note>

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  消息角色，固定为 `user`。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array</span><span className="rkb-api-required">必填</span></div>

                  内容块列表。

                  <Note>
                    恰好包含一个 `text` 和一个 `input_audio`。
                  </Note>

                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                      内容类型。取值：

                      - `text`：文字提示词。
                      - `input_audio`：音频输入。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

                      文字提示词，说明需要对音频完成的任务。`type` 为 `text` 时必填。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>input\_audio</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

                      音频信息。`type` 为 `input_audio` 时必填。

                      <div className="rkb-api-children">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                          音频的公网 HTTP(S) URL，或 `data:audio/...;base64,...` 格式的 Base64 Data URI。
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>format</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                          音频格式，必须与实际输入一致。支持的格式请参见[输入要求](/zh/model-studio/audio-understanding#audio-understanding-input)。
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>parameters</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          请求配置。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>sample\_rate</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

              音频采样率，单位为 Hz，默认值为 `16000`。PCM 输入需显式设置实际采样率。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>incremental\_output</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

              是否增量输出，默认值为 `false`。

              - `false`：每个事件返回累积全文。
              - `true`：每个事件仅返回本次新增的文本片段，按顺序拼接各事件的 `text` 得到完整回答。

              <Note>
                仅在 SSE 模式下生效。
              </Note>
            </div>
          </div>
        </div>
      </div>

      <div className="rkb-api-group">
        ### 返回参数

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          请求的唯一标识。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">object</span></div>

          模型输出。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>choices</code><span className="rkb-api-type">array</span></div>

              模型回答列表。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>finish\_reason</code><span className="rkb-api-type">string</span></div>

                  结束原因，回答完成时为 `stop`。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>message</code><span className="rkb-api-type">object</span></div>

                  模型回答消息。

                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span></div>

                      回答角色，固定为 `assistant`。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array</span></div>

                      输出内容块列表，本接口返回文本内容块。

                      <div className="rkb-api-children">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span></div>

                          模型生成的回答文本。
                        </div>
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

          本次请求的 Token 用量。SSE 模式下，各事件携带当前累计用量。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>input\_tokens</code><span className="rkb-api-type">integer</span></div>

              输入 Token 总量，包括音频和文本。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>input\_tokens\_details</code><span className="rkb-api-type">object</span></div>

              输入 Token 明细。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>audio\_tokens</code><span className="rkb-api-type">integer</span></div>

                  音频输入的 Token 数。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>text\_tokens</code><span className="rkb-api-type">integer</span></div>

                  文本的 Token 数。
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output\_tokens</code><span className="rkb-api-type">integer</span></div>

              输出文本的 Token 数。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output\_tokens\_details</code><span className="rkb-api-type">object</span></div>

              输出 Token 明细。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>text\_tokens</code><span className="rkb-api-type">integer</span></div>

                  文本的 Token 数。
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>total\_tokens</code><span className="rkb-api-type">integer</span></div>

              输入与输出 Token 数之和。
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      <Tabs>
        <Tab title="非流式调用">
          ```bash expandable title="请求示例"
          curl "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/multimodal-generation/generation" \
            -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
            -H "Content-Type: application/json" \
            -H "X-DashScope-SSE: disable" \
            -d '{
            "model": "qwen-audio-3.1-understanding",
            "input": {
              "messages": [
                {
                  "role": "user",
                  "content": [
                    {
                      "type": "text",
                      "text": "请准确转写这段音频中的说话内容。"
                    },
                    {
                      "type": "input_audio",
                      "input_audio": {
                        "data": "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav",
                        "format": "wav"
                      }
                    }
                  ]
                }
              ]
            },
            "parameters": {
              "sample_rate": 16000,
              "incremental_output": false
            }
          }'
          ```

          ```json expandable title="响应示例"
          {
            "output": {
              "choices": [
                {
                  "finish_reason": "stop",
                  "message": {
                    "role": "assistant",
                    "content": [
                      {
                        "text": "请把七元项目的报告发给罗科，下周我们要上线玄枢系统。"
                      }
                    ]
                  }
                }
              ]
            },
            "usage": {
              "input_tokens": 88,
              "input_tokens_details": {
                "audio_tokens": 78,
                "text_tokens": 10
              },
              "output_tokens": 17,
              "output_tokens_details": {
                "text_tokens": 17
              },
              "total_tokens": 105
            },
            "request_id": "example-request-id"
          }
          ```
        </Tab>

        <Tab title="增量流式调用">
          ```bash expandable title="请求示例"
          curl -N "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/multimodal-generation/generation" \
            -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
            -H "Content-Type: application/json" \
            -H "X-DashScope-SSE: enable" \
            -d '{
            "model": "qwen-audio-3.1-understanding",
            "input": {
              "messages": [
                {
                  "role": "user",
                  "content": [
                    {
                      "type": "text",
                      "text": "请准确转写这段音频中的说话内容。"
                    },
                    {
                      "type": "input_audio",
                      "input_audio": {
                        "data": "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav",
                        "format": "wav"
                      }
                    }
                  ]
                }
              ]
            },
            "parameters": {
              "sample_rate": 16000,
              "incremental_output": true
            }
          }'
          ```

          ```text title="流式响应"
          event: result
          data: {"output":{"choices":[{"message":{"role":"assistant","content":[{"text":"请把七元项目的报告发给罗"}]}}]},"usage":{"input_tokens":88,"input_tokens_details":{"audio_tokens":78,"text_tokens":10},"output_tokens":7,"output_tokens_details":{"text_tokens":7},"total_tokens":95},"request_id":"example-request-id"}

          event: result
          data: {"output":{"choices":[{"message":{"role":"assistant","content":[{"text":"科，下周我们要上线玄"}]}}]},"usage":{"input_tokens":88,"input_tokens_details":{"audio_tokens":78,"text_tokens":10},"output_tokens":13,"output_tokens_details":{"text_tokens":13},"total_tokens":101},"request_id":"example-request-id"}

          event: result
          data: {"output":{"choices":[{"finish_reason":"stop","message":{"role":"assistant","content":[{"text":"枢系统。"}]}}]},"usage":{"input_tokens":88,"input_tokens_details":{"audio_tokens":78,"text_tokens":10},"output_tokens":17,"output_tokens_details":{"text_tokens":17},"total_tokens":105},"request_id":"example-request-id"}
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## 错误码

<Table style={{ tableLayout: "fixed" }}>
  <colgroup>
    <col style={{ width: "15%" }} />

    <col style={{ width: "30%" }} />

    <col style={{ width: "55%" }} />
  </colgroup>

  <thead><tr><th>HTTP 状态码</th><th>错误码</th><th>说明</th></tr></thead>

  <tbody>
    <tr>
      <td>
        400
      </td>

      <td>
        `InvalidParameter`
      </td>

      <td>
        输入消息、内容块、音频 URL 或 Data URI 格式不正确，或文件中没有音频流。
      </td>
    </tr>

    <tr>
      <td>
        400
      </td>

      <td>
        `FILE_DOWNLOAD_FAILED`
      </td>

      <td>
        音频下载失败。
      </td>
    </tr>

    <tr>
      <td>
        400
      </td>

      <td>
        `FILE_TOO_LARGE`
      </td>

      <td>
        音频文件超过大小限制。
      </td>
    </tr>

    <tr>
      <td>
        400
      </td>

      <td>
        `FILE_NORMALIZE_FAILED`
      </td>

      <td>
        音频探测、解码或格式转换失败。
      </td>
    </tr>

    <tr>
      <td>
        400
      </td>

      <td>
        `NO_VALID_AUDIO_ERROR`
      </td>

      <td>
        未检测到有效音频。
      </td>
    </tr>

    <tr>
      <td>
        400
      </td>

      <td>
        `AUDIO_DURATION_TOO_LONG`
      </td>

      <td>
        音频超过时长限制。
      </td>
    </tr>

    <tr>
      <td>
        400
      </td>

      <td>
        `DataInspectionFailed`
      </td>

      <td>
        输入或输出内容未通过内容安全审核。
      </td>
    </tr>

    <tr>
      <td>
        500
      </td>

      <td>
        `ASR_RESPONSE_ERROR`
      </td>

      <td>
        音频理解响应处理失败，例如响应解析失败、未收到最终结果或结果为空。
      </td>
    </tr>
  </tbody>
</Table>
