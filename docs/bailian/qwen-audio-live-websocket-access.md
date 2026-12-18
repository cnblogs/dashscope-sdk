> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Qwen-Audio-Live WebSocket 接入

> 使用 WebSocket 建立会话、传输音频并处理任务事件。

## 请求地址

Qwen-Audio-Live 仅支持业务空间专属域名。填写华北2（北京）的业务空间 ID。

<div className="rkb-api workspace-id-reference">
  <div className="api-host-regions">
    <div className="api-host-region-fallback">
      <div className="rkb-api-endpoint" role="group" aria-label="华北2（北京）"><span className="rkb-api-method">WebSocket</span><code><span>wss</span>://WorkspaceId.cn-beijing.maas.aliyuncs.com/api-ws/v1/live?model=qwen-audio-3.1-live</code></div>
    </div>
  </div>

  <p className="workspace-id-save-status" />
</div>

## 请求头

<div className="rkb-api">
  <div className="rkb-api-field workspace-id-authorization">
    <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">String</span><span className="rkb-api-required">必填</span></div>

    格式为 `Bearer <API Key>`。从华北2（北京）的 [API Key 管理](https://bailian.console.aliyun.com/cn-beijing/model/settings/api-key)获取对应业务空间的 API Key。
  </div>
</div>

## 查询参数

URL 中的 `model=qwen-audio-3.1-live` 用于选择 Qwen-Audio-Live 的服务入口。建立连接后，通过 `session.update` 中的 `session.model` 选择前台语音模型。可选值见 [session.update](/zh/model-studio/qwen-audio-live-client-events#live-session-update)。

## 建立会话并收发音频

1. 建立连接，发送 [`session.update`](/zh/model-studio/qwen-audio-live-client-events#live-session-update)。如需通过这条连接收发音频，在会话配置中省略 `session.transport`。等待 [`session.updated`](/zh/model-studio/qwen-audio-live-server-events#live-session-updated)。
2. 收到确认后，通过 `session.input_audio.append` 逐帧上传 Base64 编码的 16 kHz、16 位、单声道 PCM 音频。将 `session.output_audio.delta` 中的 Base64 数据解码为 24 kHz、16 位、单声道 PCM 音频。
3. 通过 `session.input_transcript.delta` 和 `session.output_transcript.delta` 分别读取输入转写和输出字幕。
4. 发送 `session.close`，收到 `session.closed` 后释放资源。

## 处理任务

| 模式        | 任务交互                                                                                                  |
| --------- | ----------------------------------------------------------------------------------------------------- |
| Client    | 收到 `session.delegation.created` 后执行任务，并通过 `session.commentary.append` 回传。前台模型可继续用语音回复。                |
| Responses | 从 `response.event` 读取后台事件。内层 `response.completed` 表示后台生成已结束。通过 `session.output_audio.delta` 接收前台语音回复。 |

前台模型请求调用函数时，应用会收到 `session.event`。执行后发送 `session.item.create` 回传结果。事件格式见 [客户端事件](/zh/model-studio/qwen-audio-live-client-events) 和 [服务端事件](/zh/model-studio/qwen-audio-live-server-events)。

运行录音示例见[快速开始](/zh/model-studio/qwen-audio-live)。业务接入见[任务委派与工具](/zh/model-studio/qwen-audio-live#live-delegation)。使用独立媒体连接收发音频时，见 [WebRTC 接入](/zh/model-studio/qwen-audio-live-webrtc-access)或 [AOQ 接入](/zh/model-studio/qwen-audio-live-aoq-access)。

## 处理错误

收到 [error](/zh/model-studio/qwen-audio-live-server-events#live-error) 时，按错误码检查请求。收到 [session.closed](/zh/model-studio/qwen-audio-live-server-events#live-session-closed) 后停止发送事件。需要继续对话时，建立新连接并重新配置会话。

<div dangerouslySetInnerHTML={{__html: "<img class=\"api-host-bootstrap\" src=\"data:image/png;base64,\" alt=\"\" width=\"1\" height=\"1\" onerror=\"this.onerror=null;&#10;const content=this.closest(&#x27;.icms-help-docs-content&#x27;);&#10;if(!content)return;&#10;if(window.modelStudioAPIHost)&#123;window.modelStudioAPIHost.schedule();&#125;&#10;else if(!document.getElementById(&#x27;model-studio-api-host-script&#x27;))&#123;&#10;const script=document.createElement(&#x27;script&#x27;);&#10;script.id=&#x27;model-studio-api-host-script&#x27;;&#10;const origin=location.hostname===&#x27;pre-help.aliyun.com&#x27;?&#x27;https://pre-sfm-cn-doc.alibaba-inc.com&#x27;:location.hostname===&#x27;help.aliyun.com&#x27;?&#x27;https://docs.bailian.console.aliyun.com&#x27;:location.origin;&#10;script.src=origin+&#x27;/api-host.js?v=806f6085eea1&#x27;;&#10;script.onerror=()=>&#123;&#10;script.remove();&#10;if(content.querySelector(&#x27;.api-host-load-error&#x27;))return;&#10;const status=content.querySelector(&#x27;.workspace-id-save-status&#x27;)||document.createElement(&#x27;p&#x27;);&#10;status.classList.add(&#x27;api-host-load-error&#x27;);&#10;status.setAttribute(&#x27;role&#x27;,&#x27;status&#x27;);&#10;status.textContent="业务空间 ID 编辑未加载，请刷新页面重试。";&#10;if(!status.isConnected)content.prepend(status);&#10;&#125;;&#10;document.head.append(script);&#10;&#125;\">"}} />
