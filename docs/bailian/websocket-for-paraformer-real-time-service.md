> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# WebSocket 接入指南

> 本文介绍通过 WebSocket 连接访问 Paraformer 实时语音识别服务的接口地址、请求头和交互流程。

<meta property="og:title" content="WebSocket 接入指南" />

使用 Python 调用模型时，请参见 [Paraformer Python SDK](/zh/model-studio/realtime-websocket-python-sdk-paraformer)。

<strong>用户指南：</strong>关于模型介绍和选型建议请参见[语音识别](/zh/model-studio/asr-model)，示例代码请参见[实时语音识别](/zh/model-studio/real-time-speech-recognition-user-guide)。

您可以使用下方列出的 SDK，也可以通过 WebSocket 直接连接服务。

## 接口地址 <span id="f8ab6424cbcdk" />

<Note>
  将 `{WorkspaceId}` 替换为[业务空间 ID](https://bailian.console.aliyun.com/cn-beijing/settings/workspace)，并将环境变量 `DASHSCOPE_API_KEY` 设为该地域的 [API Key](https://bailian.console.aliyun.com/cn-beijing/model/settings/api-key)。 各模型支持地域请参见[实时语音识别](/zh/model-studio/real-time-speech-recognition-user-guide#4a43cc1bb7kxg)。
</Note>

<div className="rkb-api">
  <Tabs>
    <Tab title="华北2（北京）">
      <div className="rkb-api-endpoint" role="group"><span className="rkb-api-method">WebSocket</span>`wss://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api-ws/v1/inference`</div>
    </Tab>
  </Tabs>
</div>

## 请求头 <span id="f5b7af17168sz" />

请求头中需添加如下信息：

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}><colgroup><col style={{ width: "25%" }} /><col style={{ width: "8.54%" }} /><col style={{ width: "10.31%" }} /><col style={{ width: "56.15%" }} /></colgroup><thead><tr><th style={{ verticalAlign: "top" }}><p><strong>参数</strong></p></th><th style={{ verticalAlign: "top" }}><p><strong>类型</strong></p></th><th style={{ verticalAlign: "top" }}><p><strong>是否必选</strong></p></th><th style={{ verticalAlign: "top" }}><p><strong>说明</strong></p></th></tr></thead><tbody><tr><td style={{ verticalAlign: "top" }}><p>Authorization</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>是</p></td><td style={{ verticalAlign: "top" }}><p>鉴权令牌，格式为<code>Bearer \<your\_api\_key></code>，使用时，将“<code>\<your\_api\_key></code>”替换为实际的API Key。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>user-agent</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>客户端标识，便于服务端追踪来源。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>X-DashScope-WorkSpace</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>阿里云百炼<a href="/zh/model-studio/use-workspace">业务空间ID</a>。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>X-DashScope-DataInspection</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>是否启用数据合规检测功能。默认不传或设为<code>enable</code>。如非必要，请勿启用该参数。</p></td></tr></tbody></table>

<Tip>
  Authorization 鉴权在 WebSocket 握手阶段验证。如果 API Key 无效或缺失，握手将失败并返回 HTTP 401/403 错误。
</Tip>

## 交互流程 <span id="62149ca39bx2i" />

客户端事件和服务端事件的详细说明，请参见[客户端事件](/zh/model-studio/paraformer-client-events)和[服务端事件](/zh/model-studio/paraformer-server-events)。

<img src="https://help-static-aliyun-doc.aliyuncs.com/assets/img/zh-CN/8352835871/CAEQURiBgMCczta5pxkiIGY0N2Q2YjIwZTM1MTQyNTY4ZmFkY2MwN2JmOTllODFl4709861_20241015153444.149.svg" alt="image" />

按时间顺序，客户端与服务端的交互流程如下：

1. 建立连接：客户端与服务端建立 WebSocket 连接。
2. 开启任务：客户端发送 run-task 指令以开启任务，并接收服务端返回的 task-started 事件，标志着任务已成功开启，可以进行后续步骤。
3. 发送音频流：客户端开始发送二进制音频（须为单声道音频），并同时接收服务端持续返回的 result-generated 事件，该事件包含语音识别结果。
4. 通知服务端结束任务：客户端发送 finish-task 指令通知服务端结束任务，并继续接收服务端返回的 result-generated 事件。
5. 任务结束：客户端收到服务端返回的 task-finished 事件，标志着任务结束。
6. 关闭连接：客户端关闭 WebSocket 连接。

## 可用的 SDK

- [Python SDK](/zh/model-studio/realtime-websocket-python-sdk-paraformer)
- [Java SDK](/zh/model-studio/paraformer-real-time-speech-recognition-java-sdk)
- [PHP SDK](/zh/model-studio/paraformer-realtime-php-sdk)
- [Android SDK](/zh/model-studio/android-sdk-for-paraformer-real-time-service)
- [iOS SDK](/zh/model-studio/ios-sdk-for-paraformer-real-time-service)
- [HarmonyOS SDK](/zh/model-studio/harmonyos-sdk-for-paraformer-real-time-service)
