> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-Audio-Live 服务端事件

> 读取会话状态、语音回复和任务执行结果。

通过控制 WebSocket 接收 JSON 事件。使用 WebRTC 或 AOQ 时，先从控制 WebSocket 等待 `session.updated`。媒体连接就绪后，也可通过 WebRTC DataChannel 或 AOQ 数据轨接收服务端事件。

按 `type` 处理事件。回执的 `client_event_id` 对应请求的 `event_id`。服务端事件自己的 `event_id` 标识当前事件。

## session.created <span id="live-session-created" />

连接建立后，服务返回会话的默认信息。发送 `session.update` 后，等待 `session.updated` 确认配置生效。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.created`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        服务端事件 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>session</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

        默认会话信息。

        <Accordion title="查看子字段">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            业务会话 ID。AOQ Relay 使用独立的 `sid`。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            兼容对象名，例如 `realtime.session`。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            部署的默认前台语音模型。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>modalities</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">按模型返回</span></div>

            输出模态。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>voice</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">按模型返回</span></div>

            默认音色。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>turn\_detection</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">按模型返回</span></div>

            默认轮次检测配置。 以下检测参数在 `type` 为 `server_vad` 时返回。

            <Accordion title="查看子字段">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                轮次检测类型。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>threshold</code><span className="rkb-api-type">number</span></div>

                语音活动检测阈值。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>prefix\_padding\_ms</code><span className="rkb-api-type">integer</span></div>

                检测到语音开始时保留的前置音频时长，单位为毫秒。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>silence\_duration\_ms</code><span className="rkb-api-type">integer</span></div>

                判定语音结束所需的静音时长，单位为毫秒。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>create\_response</code><span className="rkb-api-type">boolean</span></div>

                是否在检测到语音结束后自动生成回复。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>interrupt\_response</code><span className="rkb-api-type">boolean</span></div>

                检测到用户开始讲话时，是否打断正在生成的回复。
              </div>
            </Accordion>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>input\_audio\_transcription</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">按模型返回</span></div>

            输入音频转写能力及默认配置。

            <Accordion title="查看子字段">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span></div>

                用于输入音频转写的模型。
              </div>
            </Accordion>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>model\_inference</code><span className="rkb-api-type">boolean</span><span className="rkb-api-required">必填</span></div>

            服务具有接入模型的能力。会话配置生效后再开始推理交互。
          </div>
        </Accordion>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json expandable
      {
        "type": "session.created",
        "event_id": "evt_created",
        "session": {
          "id": "sess_demo",
          "object": "realtime.session",
          "model": "<默认前台模型 ID>",
          "modalities": [
            "text",
            "audio"
          ],
          "turn_detection": {
            "type": "server_vad"
          },
          "input_audio_transcription": {
            "model": "<转写模型 ID>"
          },
          "model_inference": true
        }
      }
      ```
    </div>
  </div>
</div>

## session.updated <span id="live-session-updated" />

会话配置已生效。使用返回的配置。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.updated`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        服务端事件 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>session</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

        生效的会话配置。含会话元数据和任务模式。

        <Accordion title="查看子字段">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            业务会话 ID。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            生效的前台语音模型。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">按配置返回</span></div>

            会话对象类型。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>modalities</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">按配置返回</span></div>

            生效的输出模态。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>delegation</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

            任务模式。

            <Accordion title="查看子字段">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                `client` 或 `responses`。
              </div>
            </Accordion>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>transport</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">按配置返回</span></div>

            返回所选传输方式的连接信息。

            <Accordion title="查看子字段">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">按配置返回</span></div>

                使用 WebRTC 时，值为 `rtc`。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>sdp</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">按配置返回</span></div>

                使用 WebRTC 时返回 Answer SDP。客户端将它设为远端描述。详见 [WebRTC 接入](/zh/model-studio/qwen-audio-live-webrtc-access)。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>aoq</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">按配置返回</span></div>

                使用 AOQ 时返回临时连接信息。请在收到 `session.updated` 后的 5 分钟内使用返回的 `sid` 和临时凭证发起连接。接入步骤见 [AOQ 接入](/zh/model-studio/qwen-audio-live-aoq-access)。

                <Accordion title="查看子字段">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>sid</code><span className="rkb-api-type">string</span></div>

                    AOQ 会话 ID。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>aoqTokenForClient</code><span className="rkb-api-type">string</span></div>

                    客户端连接 Relay 时使用的临时令牌。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>clientRelayCertFingerprint</code><span className="rkb-api-type">string</span></div>

                    Relay 的 TLS 证书指纹。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>clientRelayEndpoints</code><span className="rkb-api-type">array</span></div>

                    可连接的 Relay 地址列表。

                    <Accordion title="查看子字段">
                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>endpoint</code><span className="rkb-api-type">string</span></div>

                        Relay 地址。
                      </div>

                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>port</code><span className="rkb-api-type">integer</span></div>

                        Relay 端口。
                      </div>

                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>route\_index</code><span className="rkb-api-type">integer</span></div>

                        Relay 路由索引。
                      </div>
                    </Accordion>
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>extraInfo</code><span className="rkb-api-type">object</span></div>

                    附加连接信息。

                    <Accordion title="查看子字段">
                      <div className="rkb-api-field">
                        <div className="rkb-api-field-head"><code>workspaceIdHash</code><span className="rkb-api-type">string</span></div>

                        业务空间 ID 的哈希值。
                      </div>
                    </Accordion>
                  </div>
                </Accordion>
              </div>
            </Accordion>
          </div>
        </Accordion>
      </div>
    </div>

    <div className="rkb-api-examples">
      <Tabs>
        <Tab title="WebSocket">
          ```json expandable
          {
            "type": "session.updated",
            "event_id": "evt_updated",
            "session": {
              "id": "sess_demo",
              "object": "realtime.session",
              "model": "qwen-audio-4.0-realtime-preview",
              "modalities": [
                "text",
                "audio"
              ],
              "delegation": {
                "type": "client"
              }
            }
          }
          ```
        </Tab>

        <Tab title="WebRTC（节选）">
          ```json expandable
          {
            "type": "session.updated",
            "event_id": "evt_updated",
            "session": {
              "id": "sess_demo",
              "transport": {
                "type": "rtc",
                "sdp": "<Answer SDP>"
              }
            }
          }
          ```
        </Tab>

        <Tab title="AOQ（节选）">
          ```json expandable
          {
            "type": "session.updated",
            "event_id": "evt_updated",
            "session": {
              "id": "sess_demo",
              "transport": {
                "aoq": {
                  "sid": "<AOQ session ID>",
                  "aoqTokenForClient": "<temporary token>",
                  "clientRelayCertFingerprint": "<Relay TLS certificate fingerprint>",
                  "clientRelayEndpoints": [
                    {
                      "endpoint": "192.0.2.10",
                      "port": 8443,
                      "route_index": 0
                    }
                  ],
                  "extraInfo": {
                    "workspaceIdHash": "<workspace ID hash>"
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

## session.input\_audio.muted <span id="live-input-audio-muted" />

输入已静音。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.input_audio.muted`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        服务端事件 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>client\_event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        对应客户端请求的 `event_id`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "type": "session.input_audio.muted",
        "event_id": "evt_muted",
        "client_event_id": "evt_mute"
      }
      ```
    </div>
  </div>
</div>

## session.input\_audio.unmuted <span id="live-input-audio-unmuted" />

输入已恢复。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.input_audio.unmuted`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        服务端事件 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>client\_event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        对应客户端请求的 `event_id`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "type": "session.input_audio.unmuted",
        "event_id": "evt_unmuted",
        "client_event_id": "evt_unmute"
      }
      ```
    </div>
  </div>
</div>

## session.input\_transcript.delta <span id="live-input-transcript-delta" />

收到用户语音的转写。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.input_transcript.delta`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        服务端事件 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>delta</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        本次返回的转写文本。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>start\_ms</code><span className="rkb-api-type">number</span><span className="rkb-api-required">必填</span></div>

        会话时间线上的开始时间，单位为毫秒。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>end\_ms</code><span className="rkb-api-type">number</span><span className="rkb-api-required">必填</span></div>

        会话时间线上的结束时间，单位为毫秒。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "type": "session.input_transcript.delta",
        "event_id": "evt_input_transcript",
        "delta": "帮我查库存。",
        "start_ms": 1600,
        "end_ms": 1600
      }
      ```
    </div>
  </div>
</div>

## session.output\_transcript.delta <span id="live-output-transcript-delta" />

收到前台语音回复的字幕。字幕时间戳用于定位会话时间线。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.output_transcript.delta`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        服务端事件 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>delta</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        本次返回的回复文本。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>start\_ms</code><span className="rkb-api-type">number</span><span className="rkb-api-required">必填</span></div>

        会话时间线上的开始时间，单位为毫秒。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>end\_ms</code><span className="rkb-api-type">number</span><span className="rkb-api-required">必填</span></div>

        会话时间线上的结束时间，单位为毫秒。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "type": "session.output_transcript.delta",
        "event_id": "evt_output_transcript",
        "delta": "库存还有七把雨伞。",
        "start_ms": 5400,
        "end_ms": 5400
      }
      ```
    </div>
  </div>
</div>

## session.output\_audio.delta <span id="live-output-audio-delta" />

收到前台语音的音频分片。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.output_audio.delta`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        服务端事件 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>delta</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        Base64 编码的 24 kHz 单声道 PCM16LE 原始音频。解码后字节数为偶数。音频没有 WAV 文件头。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>start\_ms</code><span className="rkb-api-type">number</span><span className="rkb-api-required">必填</span></div>

        会话时间线上的开始时间，单位为毫秒。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>end\_ms</code><span className="rkb-api-type">number</span><span className="rkb-api-required">必填</span></div>

        会话时间线上的结束时间，单位为毫秒。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "type": "session.output_audio.delta",
        "delta": "AAAAAA==",
        "start_ms": 5400,
        "end_ms": 5420
      }
      ```
    </div>
  </div>
</div>

## session.delegation.created <span id="live-delegation-created" />

前台模型派发任务。Client 和 Responses 模式都可收到该事件。回传任务结果时，使用对应任务事件中的 `delegation_id`。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.delegation.created`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        服务端事件 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>offset\_ms</code><span className="rkb-api-type">number</span><span className="rkb-api-required">必填</span></div>

        本次派发在会话时间线上的偏移，单位为毫秒。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>delegation\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        本次派发对应的任务 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        任务 ID。回传时使用 `delegation_id`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>summary</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">任务派发时返回</span></div>

        本次派发的任务摘要。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>context</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">任务派发时返回</span></div>

        任务受理时的上下文快照。

        <Accordion title="查看子字段">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>summary</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            上下文摘要。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>messages</code><span className="rkb-api-type">array\[object]</span><span className="rkb-api-optional">任务派发时返回</span></div>

            上下文消息。

            <Accordion title="查看子字段">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>seq</code><span className="rkb-api-type">integer</span></div>

                消息在上下文中的序号。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>item\_id</code><span className="rkb-api-type">string</span></div>

                消息项 ID。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span></div>

                消息发送方的角色。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>source</code><span className="rkb-api-type">string</span></div>

                消息来源。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>audio\_start\_ms</code><span className="rkb-api-type">integer</span></div>

                音频开始时间在会话时间线上的偏移，单位为毫秒。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>audio\_end\_ms</code><span className="rkb-api-type">integer</span></div>

                音频结束时间在会话时间线上的偏移，单位为毫秒。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>playback</code><span className="rkb-api-type">string</span></div>

                音频播放状态。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">string</span></div>

                消息文本。
              </div>
            </Accordion>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>incomplete</code><span className="rkb-api-type">boolean</span></div>

            上下文快照是否不完整。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>truncated</code><span className="rkb-api-type">boolean</span></div>

            上下文快照是否已截断。
          </div>
        </Accordion>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>supplements</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">按任务返回</span></div>

        本批受理的补充内容及各自的上下文。

        <Accordion title="查看子字段">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>summary</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            补充内容摘要。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>context</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">任务派发时返回</span></div>

            任务受理时的上下文快照。

            <Accordion title="查看子字段">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>summary</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                上下文摘要。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>messages</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">任务派发时返回</span></div>

                上下文消息。
              </div>
            </Accordion>
          </div>
        </Accordion>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>arguments</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        兼容字段。JSON 字符串，可包含 `summary`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json expandable
      {
        "type": "session.delegation.created",
        "event_id": "evt_delegation",
        "offset_ms": 3600,
        "delegation_id": "task_stock",
        "task_id": "task_stock",
        "summary": "查询雨伞库存。",
        "context": {
          "summary": "",
          "messages": [
            {
              "seq": 1,
              "item_id": "item_stock_001",
              "role": "user",
              "audio_start_ms": 900,
              "audio_end_ms": 3600,
              "content": "查询雨伞库存。"
            }
          ],
          "incomplete": false,
          "truncated": false
        },
        "supplements": [
          {
            "summary": "查询雨伞库存。",
            "context": {
              "summary": "",
              "messages": []
            }
          }
        ],
        "arguments": "{\"summary\":\"查询雨伞库存。\"}"
      }
      ```
    </div>
  </div>
</div>

## session.event <span id="live-session-event" />

接收前台函数调用。使用 `call_id` 关联结果。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.event`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        服务端事件 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>client\_event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        对应客户端请求的 `event_id`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

        前台模型的函数调用事件。

        <Accordion title="查看子字段">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            内层事件名。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>item</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">按事件返回</span></div>

            函数调用项。

            <Accordion title="查看子字段">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                函数调用项为 `function_call`。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                函数名。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>call\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                调用 ID。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>arguments</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                JSON 字符串形式的函数参数。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">按事件返回</span></div>

                调用项 ID。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">按事件返回</span></div>

                调用项状态。
              </div>
            </Accordion>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>output\_index</code><span className="rkb-api-type">number</span><span className="rkb-api-optional">按事件返回</span></div>

            调用项的输出位置。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>response\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">按事件返回</span></div>

            前台响应 ID。
          </div>
        </Accordion>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json expandable
      {
        "type": "session.event",
        "event_id": "evt_frontend_tool",
        "event": {
          "type": "response.output_item.added",
          "item": {
            "type": "function_call",
            "name": "lookup_stock",
            "call_id": "call_stock",
            "arguments": "{\"item\":\"雨伞\"}",
            "id": "item_stock",
            "status": "completed"
          },
          "output_index": 0,
          "response_id": "resp_frontend"
        }
      }
      ```
    </div>
  </div>
</div>

## response.event <span id="live-response-event" />

服务通过 `response.event` 转发后台模型返回的所有 Responses 流式事件。`event.type` 为 `response.completed` 时，表示后台生成完成。前台语音回复通过字幕和音频事件返回。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `response.event`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        服务端事件 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>delegation\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">按事件返回</span></div>

        关联的任务 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>client\_event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        对应客户端请求的 `event_id`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

        内层事件对象。客户端根据 `event.type` 读取对应字段。下方仅列出部分子字段。Responses 流式事件的结构见 [Responses 流式输出](/zh/model-studio/qwen-api-via-openai-responses#94ea60632am5g)。

        <Accordion title="查看子字段">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            内层事件名。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>response</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">按事件返回</span></div>

            后台响应对象。返回字段随事件类型变化。字段定义见 [Responses 响应对象](/zh/model-studio/retrieve-a-response#retrieve-resp-h2)。

            <Accordion title="查看子字段">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">按事件返回</span></div>

                后台响应 ID。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

                后台模型的 Token 用量。

                <Accordion title="查看子字段">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>input\_tokens</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">按事件返回</span></div>

                    后台模型消耗的输入 Token 数。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>output\_tokens</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">按事件返回</span></div>

                    后台模型生成的输出 Token 数。
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>total\_tokens</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">按事件返回</span></div>

                    输入和输出的 Token 总数。
                  </div>
                </Accordion>
              </div>
            </Accordion>
          </div>
        </Accordion>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json expandable
      {
        "type": "response.event",
        "event_id": "evt_backend_completed",
        "delegation_id": "task_calc",
        "event": {
          "type": "response.completed",
          "response": {
            "id": "resp_calc",
            "usage": {
              "input_tokens": 28,
              "output_tokens": 12,
              "total_tokens": 40
            }
          }
        }
      }
      ```
    </div>
  </div>
</div>

## session.thinking.appended <span id="live-thinking-appended" />

服务已受理任务进度。对于请求 `session.thinking.append`，可用关联字段匹配回执。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.thinking.appended`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        服务端事件 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>start\_ms</code><span className="rkb-api-type">number</span><span className="rkb-api-required">必填</span></div>

        会话时间线上的开始时间，单位为毫秒。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>end\_ms</code><span className="rkb-api-type">number</span><span className="rkb-api-required">必填</span></div>

        会话时间线上的结束时间，单位为毫秒。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>client\_event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        对应客户端请求的 `event_id`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "type": "session.thinking.appended",
        "event_id": "evt_ack",
        "start_ms": 2000,
        "end_ms": 2000,
        "client_event_id": "evt_client_request"
      }
      ```
    </div>
  </div>
</div>

## session.instructions.appended <span id="live-instructions-appended" />

服务已受理客户端通过 `session.instruction.append` 提交的追问。请求名用 `instruction`，回执名用 `instructions`。回执包含 `client_event_id` 时，可用它匹配请求的 `event_id`。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.instructions.appended`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        服务端事件 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>start\_ms</code><span className="rkb-api-type">number</span><span className="rkb-api-required">必填</span></div>

        会话时间线上的开始时间，单位为毫秒。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>end\_ms</code><span className="rkb-api-type">number</span><span className="rkb-api-required">必填</span></div>

        会话时间线上的结束时间，单位为毫秒。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>client\_event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        对应客户端请求的 `event_id`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "type": "session.instructions.appended",
        "event_id": "evt_ack",
        "start_ms": 2000,
        "end_ms": 2000,
        "client_event_id": "evt_client_request"
      }
      ```
    </div>
  </div>
</div>

## session.commentary.appended <span id="live-commentary-appended" />

服务已受理结果或文本。对于请求 `session.commentary.append`，可用关联字段匹配回执。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.commentary.appended`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        服务端事件 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>start\_ms</code><span className="rkb-api-type">number</span><span className="rkb-api-required">必填</span></div>

        会话时间线上的开始时间，单位为毫秒。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>end\_ms</code><span className="rkb-api-type">number</span><span className="rkb-api-required">必填</span></div>

        会话时间线上的结束时间，单位为毫秒。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>client\_event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

        对应客户端请求的 `event_id`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json
      {
        "type": "session.commentary.appended",
        "event_id": "evt_ack",
        "start_ms": 2000,
        "end_ms": 2000,
        "client_event_id": "evt_client_request"
      }
      ```
    </div>
  </div>
</div>

## session.usage.updated <span id="live-usage-updated" />

会话激活后，服务每 5 秒上报一次累计计费时长，空闲时也会上报。当前值取最新的 `usage.seconds`，最终值从 `session.closed` 中读取。后台模型的 Token 用量见 `response.event`。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.usage.updated`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        服务端事件 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

        会话用量。

        <Accordion title="查看子字段">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>seconds</code><span className="rkb-api-type">number</span><span className="rkb-api-required">必填</span></div>

            会话累计计费时长（秒）。连接建立后，取 3 秒与实际会话时长中的较大值。
          </div>
        </Accordion>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>context\_window</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

        上下文使用情况。

        <Accordion title="查看子字段">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>usage\_ratio</code><span className="rkb-api-type">number</span><span className="rkb-api-optional">可选</span></div>

            Token 用量除以上下文上限。结果可能滞后。
          </div>
        </Accordion>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json expandable
      {
        "type": "session.usage.updated",
        "event_id": "evt_usage",
        "usage": {
          "seconds": 32.5
        },
        "context_window": {
          "usage_ratio": 0.12
        }
      }
      ```
    </div>
  </div>
</div>

## session.closed <span id="live-session-closed" />

会话已结束。停止发送事件并释放资源。需要继续对话时，建立新连接并初始化会话。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `session.closed`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        服务端事件 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>reason</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        关闭原因。可能为 `close_requested`、`expired`、`content`、`remote_hangup` 或 `connection_lost`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>session</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

        会话关闭时返回的配置快照。

        <Accordion title="查看子字段">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">随快照返回</span></div>

            业务会话 ID。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">随快照返回</span></div>

            会话对象类型。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">随快照返回</span></div>

            快照中的状态可能仍为 `active`。以 `session.closed` 事件判断会话已关闭。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">随快照返回</span></div>

            会话使用的前台语音模型。
          </div>
        </Accordion>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

        会话结束时的最终用量。

        <Accordion title="查看子字段">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>seconds</code><span className="rkb-api-type">number</span><span className="rkb-api-required">必填</span></div>

            会话累计计费时长（秒）。连接建立后，取 3 秒与实际会话时长中的较大值。
          </div>
        </Accordion>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json expandable
      {
        "type": "session.closed",
        "event_id": "evt_closed",
        "reason": "close_requested",
        "session": {
          "id": "sess_demo",
          "object": "realtime.session",
          "status": "active",
          "model": "qwen-audio-4.0-realtime-preview"
        },
        "usage": {
          "seconds": 45.8
        }
      }
      ```
    </div>
  </div>
</div>

## error <span id="live-error" />

收到 `error` 时，根据 `error.code` 检查请求和会话状态。如果随后收到 `session.closed`，需要继续对话时再建立新连接并配置会话。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        事件类型，固定为 `error`。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

        服务端事件 ID。
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>error</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

        错误详情。

        <Accordion title="查看子字段">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            `invalid_request_error` 或 `server_error`。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>code</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            错误码。例如 `invalid_session_configuration` 或 `invalid_event_state`。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>message</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

            错误说明。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

            对应客户端请求的 `event_id`。
          </div>
        </Accordion>
      </div>
    </div>

    <div className="rkb-api-examples">
      ```json expandable
      {
        "type": "error",
        "event_id": "evt_server_error",
        "error": {
          "type": "invalid_request_error",
          "code": "invalid_session_configuration",
          "message": "Invalid session configuration",
          "event_id": "evt_update_client"
        }
      }
      ```
    </div>
  </div>
</div>
