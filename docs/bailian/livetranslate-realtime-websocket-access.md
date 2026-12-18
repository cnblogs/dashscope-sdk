> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-LiveTranslate-Realtime WebSocket 接入

> Qwen-LiveTranslate-Realtime WebSocket 接入

## 适用范围

本文面向 Qwen-LiveTranslate-Realtime，示例模型为 `qwen3.8-livetranslate-flash-realtime`。系列指南还列有 `qwen3.5-livetranslate-flash-realtime` 和快照版 `qwen3.5-livetranslate-flash-realtime-2026-05-19`。3.8 与 3.5 的配置和事件字段不同，按所选型号查阅事件参考。

- 使用所选地域和业务空间对应的 [API Key](/zh/model-studio/get-api-key) 与 [API Host](https://bailian.console.aliyun.com/cn-beijing/settings/workspace)（不含协议和路径）。
- 北京域名：`{WorkspaceId}.cn-beijing.maas.aliyuncs.com`；新加坡域名：`{WorkspaceId}.ap-southeast-1.maas.aliyuncs.com`。
- 长期 API Key 保存在服务端，不放入浏览器或移动端应用。

## 地址与鉴权

通过查询参数 `model` 指定要调用的模型。

<div className="rkb-api workspace-id-reference">
  <div className="api-host-regions">
    <div className="api-host-region-fallback">
      <div className="rkb-api-endpoint" role="group" aria-label="华北2（北京）"><span className="rkb-api-method">WebSocket</span><code><span>wss</span>://WorkspaceId.cn-beijing.maas.aliyuncs.com/api-ws/v1/realtime?model=qwen3.8-livetranslate-flash-realtime</code></div>
      <div className="rkb-api-endpoint" role="group" aria-label="新加坡"><span className="rkb-api-method">WebSocket</span><code><span>wss</span>://WorkspaceId.ap-southeast-1.maas.aliyuncs.com/api-ws/v1/realtime?model=qwen3.8-livetranslate-flash-realtime</code></div>
    </div>
  </div>

  <p className="workspace-id-save-status" />
</div>

其他域名的说明请参见 [Python SDK](/zh/model-studio/realtime-websocket-python-sdk-qwen-livetranslate-realtime#model-qwen-livetranslate-realtime-lt001prereqh2)。

在 WebSocket 握手请求头中设置 `Authorization: Bearer <API_KEY>`。不要把长期 API Key 放入浏览器或移动端。

可选的 `user-agent` 请求头用于标识客户端。通用 WebSocket 接入资料还列有 `X-DashScope-WorkSpace`（业务空间 ID）和 `X-DashScope-DataInspection`（数据合规检查配置），这两个请求头按模型要求使用。

临时 API Key 的生成方式和权限说明参见[生成临时 API Key](/zh/model-studio/generate-temporary-api-key)。

## 会话配置

建立连接并收到 `session.created` 后发送 `session.update`。收到 `session.updated` 确认后再发送输入；错误通过 `error` 事件处理。

以下示例使用 `qwen3.8-livetranslate-flash-realtime`，开启音频和图片输入。仅发送音频时，可省略 `input_modalities` 或设为 `["audio"]`。

示例还开启实时声音复刻。`frequency: once` 在会话开始时提取一次输入音色，供后续翻译复用，适合单人场景。详情参见[声音复刻](/zh/model-studio/qwen3-5-livetranslate-flash-realtime#8q75hr4eu55j0)。

```json expandable
{
  "type": "session.update",
  "session": {
    "input_modalities": [
      "audio",
      "video"
    ],
    "output_modalities": [
      "text",
      "audio"
    ],
    "audio": {
      "input": {
        "turn_detection": {
          "type": "speaker_detection",
          "threshold": 0.5
        }
      },
      "output": {
        "voice": "default"
      }
    },
    "enable_voice_clone": true,
    "voice_clone_options": {
      "frequency": "once"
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

使用 `qwen3.5-livetranslate-flash-realtime` 时，按[客户端事件中的 3.5 示例](/zh/model-studio/live-translator-client-events#af43722339yva)构造请求。配置和事件与 3.8 有以下差异：

- 输出模态使用 `session` 中的 `modalities`，可选值和默认值与 3.8 的 `output_modalities` 相同。
- 使用顶层 `session.voice` 设置音色。
- 可通过 `session` 的 `input_audio_transcription` 对象中的 `language` 指定源语种；省略时自动识别。
- 原文识别增量使用 `conversation.item.input_audio_transcription.text`；3.8 使用 `conversation.item.input_audio_transcription.delta`。
- 仅输出文本时，3.5 通过 `response.text.text` 返回译文增量，3.8 使用 `response.text.delta`。输出文本和音频时，3.5 通过 `response.audio_transcript.text` 返回译文增量，3.8 使用 `response.audio_transcript.delta`。

完整字段、默认值和事件参见[客户端事件](/zh/model-studio/live-translator-client-events)、[服务端事件](/zh/model-studio/live-translator-server-events)和[实时语音翻译指南](/zh/model-studio/qwen3-5-livetranslate-flash-realtime)。

## 输入、结果与结束

音频通过 `input_audio_buffer.append` 发送；输入格式、提交条件和图像输入限制见[客户端事件](/zh/model-studio/live-translator-client-events)。处理[服务端事件](/zh/model-studio/live-translator-server-events)中的结果、状态和错误，不将连接建立视为业务请求已完成。

使用 `qwen3.8-livetranslate-flash-realtime` 时，按 PCM 24 kHz 播放译音。

实时翻译使用本模型的翻译配置和事件，不套用 Omni 的 `response.create` 对话流程。输入结束后发送 `session.finish`，保持连接并继续接收剩余结果，收到 `session.finished` 后再关闭 WebSocket 连接。需要完整播放译音时，先完成本地播放收尾。具体事件字段见[客户端事件](/zh/model-studio/live-translator-client-events)和[服务端事件](/zh/model-studio/live-translator-server-events)。

## 错误处理

握手失败时，核对域名、地域、业务空间、API Key、模型名称及模型开通状态与权限。连接建立后，根据 `error` 事件定位问题，并参见[错误码](/zh/model-studio/error-code)。保留事件 ID 便于排查，不以无响应判定协议不支持。

## SDK 与参考

- [Python SDK](/zh/model-studio/realtime-websocket-python-sdk-qwen-livetranslate-realtime)
- [Java SDK](/zh/model-studio/qwen-livetranslate-java-sdk)

## 可用的 SDK

- [Python SDK](/zh/model-studio/realtime-websocket-python-sdk-qwen-livetranslate-realtime)
- [Java SDK](/zh/model-studio/qwen-livetranslate-java-sdk)
- [C# SDK](/zh/model-studio/qwen-livetranslate-csharp-sdk)
- [PHP SDK](/zh/model-studio/qwen-livetranslate-php-sdk)

## 常见问题

### 调用 qwen3.8-livetranslate-flash-realtime 时，发送 session.update 后断连并报 1006，如何排查？ <span id="faq-session-update-close-1006" />

如果还没收到 `session.updated` 就报 `1006`，说明客户端未收到关闭帧。请核对发出的 JSON 和 WebSocket 帧类型，记录 `error` 事件，再直连百炼对比，检查代理或网关是否提前断开连接或未转发消息。例如，`output_modalities` 取值无效时，服务端先发送 `error`，再以 `1007` 关闭连接。

请求有效时，以下两种配置都能收到 `session.updated`。

- **语音检测**`session.audio.input.turn_detection.type` 支持 `speaker_detection`（默认）和 `server_vad`。如果 `server_vad` 没生效，请检查是否沿用了 3.5 的 `session.turn_detection`。3.8 会忽略该字段并使用默认值。
- **纯文本模式**将 `session.output_modalities` 设为 `["text"]` 时，也可以在 `session.audio.output` 中指定有效的 `voice`。

<div dangerouslySetInnerHTML={{__html: "<img class=\"api-host-bootstrap\" src=\"data:image/png;base64,\" alt=\"\" width=\"1\" height=\"1\" onerror=\"this.onerror=null;&#10;const content=this.closest(&#x27;.icms-help-docs-content&#x27;);&#10;if(!content)return;&#10;if(window.modelStudioAPIHost)&#123;window.modelStudioAPIHost.schedule();&#125;&#10;else if(!document.getElementById(&#x27;model-studio-api-host-script&#x27;))&#123;&#10;const script=document.createElement(&#x27;script&#x27;);&#10;script.id=&#x27;model-studio-api-host-script&#x27;;&#10;const origin=location.hostname===&#x27;pre-help.aliyun.com&#x27;?&#x27;https://pre-sfm-cn-doc.alibaba-inc.com&#x27;:location.hostname===&#x27;help.aliyun.com&#x27;?&#x27;https://docs.bailian.console.aliyun.com&#x27;:location.origin;&#10;script.src=origin+&#x27;/api-host.js?v=806f6085eea1&#x27;;&#10;script.onerror=()=>&#123;&#10;script.remove();&#10;if(content.querySelector(&#x27;.api-host-load-error&#x27;))return;&#10;const status=content.querySelector(&#x27;.workspace-id-save-status&#x27;)||document.createElement(&#x27;p&#x27;);&#10;status.classList.add(&#x27;api-host-load-error&#x27;);&#10;status.setAttribute(&#x27;role&#x27;,&#x27;status&#x27;);&#10;status.textContent="业务空间 ID 编辑未加载，请刷新页面重试。";&#10;if(!status.isConnected)content.prepend(status);&#10;&#125;;&#10;document.head.append(script);&#10;&#125;\">"}} />
