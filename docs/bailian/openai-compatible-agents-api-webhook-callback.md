> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 通知与验签

> Agents API Webhook 的通知请求、事件类型、签名验证、投递重试与支持范围。

<meta property="og:title" content="通知与验签" />

## 概述 <span id="h-oa-webhook-callback-overview" />

平台向端点 `url` 发送 HTTPS POST 请求，请求体为原始 JSON 字符串。通知不携带 API Key，接收端使用签名验证来源。收到通知后按 `data.id` 查询资源最新状态；查询使用 Agents API 的 Base URL `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1`。

## 事件类型 <span id="h-oa-webhook-callback-events" />

支持的事件类型可通过[查询事件类型](/zh/model-studio/openai-compatible-agents-api-webhook-event-types)接口获取。

| 事件类型                            | 含义                    | `data` 主要字段                                      |
| ------------------------------- | --------------------- | ------------------------------------------------ |
| `agent.session.created`         | Session 创建            | `id`、`environment_type`，存在环境时包含 `environment_id` |
| `agent.session.in_progress`     | 开始执行或恢复执行             | 同上                                               |
| `agent.session.idle`            | Session 进入空闲          | 同上；不代表最后一轮一定成功                                   |
| `agent.session.failed`          | Session 进入失败          | 同上；不是每次 Turn 失败都发送                               |
| `agent.session.action_required` | 出现外部待办                | `id`、`required_action.type`                      |
| `agent.environment.ready`       | Environment 准备完成或恢复就绪 | `id`                                             |
| `agent.environment.failed`      | Environment 进入失败      | `id`                                             |
| `agent.environment.suspended`   | Environment 可恢复挂起     | `id`                                             |
| `agent.environment.expired`     | Environment 过期        | `id`                                             |

`environment_type` 的协议值为 `none`、`openai_hosted`、`self_hosted`；当前只产生 `none` 和 `openai_hosted`。`action_required` 当前只产生 `function_call` 待办；收到通知后查询 Session 当前的 `required_actions`，再回传结果。Session 删除没有单独的删除事件。`agent.session.idle` 或 `agent.session.failed` 只表示状态变化；需要最终输出时，将 `data.id` 作为 `session_id` 查询 Session、Turns 或 Items。

其他事件类型不在支持范围内，订阅或发送测试通知时返回 `400`。

## 通知请求 <span id="h-oa-webhook-callback-request" />

| 请求头                 | 含义                              |
| ------------------- | ------------------------------- |
| `Content-Type`      | `application/json`              |
| `User-Agent`        | `Bailian-AgentsAPI-Webhook/1.0` |
| `webhook-id`        | 投递标识，同一投递重试保持不变                 |
| `webhook-timestamp` | 本次尝试的 Unix 秒字符串，每次尝试重新生成        |
| `webhook-signature` | 一个或两个 `v1,<Base64签名>`，多个用空格分隔   |

事件信封：

| 字段           | 类型      | 含义                                  |
| ------------ | ------- | ----------------------------------- |
| `id`         | string  | 事件 ID，格式 `evt_<ULID>`；同一事件的各次投递保持一致 |
| `object`     | string  | 固定为 `event`                         |
| `created_at` | integer | 事件发生时间，Unix 秒                       |
| `type`       | string  | 事件类型                                |
| `data`       | object  | 资源简要数据，不是完整资源                       |

`data.id` 是 Session 或 Environment 的 ID；正文 `id` 是事件 ID；请求头 `webhook-id` 是投递 ID。三者不能混用。

```json
{
  "id": "evt_example",
  "object": "event",
  "created_at": 1796180400,
  "type": "agent.session.created",
  "data": {
    "id": "sess_example",
    "environment_type": "none"
  }
}
```

## 验签 <span id="h-oa-webhook-callback-signature" />

通知使用 Standard Webhooks 的 HMAC-SHA256 签名，正文不加密。

1. 读取未经解析或重新序列化的原始请求体字节。
2. 读取 `webhook-id`、`webhook-timestamp`、`webhook-signature`。
3. 去除 `signing_secret` 的 `whsec_` 前缀并做标准 Base64 解码。
4. 将 `webhook-id + "." + webhook-timestamp + "." + 原始正文` 按 UTF-8 拼接，计算 HMAC-SHA256 并做标准 Base64 编码。
5. 将 `webhook-signature` 按空格拆分为多个 `v1,<签名>`，任一匹配即通过，比较使用恒定时间算法。
6. 校验时间戳，建议使用 5 分钟容忍窗口，并用 `webhook-id` 做幂等去重。

优先使用 OpenAI 官方 SDK 或 Standard Webhooks 库：

```python
import json
import os

from openai import OpenAI

webhook_client = OpenAI(
    api_key="unused-for-local-signature-verification",
    webhook_secret=os.environ["AGENTS_API_WEBHOOK_SECRET"],
)

def verify_webhook(raw_body: bytes, headers: dict):
    webhook_client.webhooks.verify_signature(
        payload=raw_body.decode("utf-8"),
        headers=headers,
    )
    return json.loads(raw_body)
```

接入 HTTP 框架时先读取 raw body，再调用验签；验签失败直接拒绝。通过验签后按 `webhook-id` 幂等处理，耗时业务放到后台任务，快速返回 `2xx`。

## 投递、重试与暂停 <span id="h-oa-webhook-callback-delivery" />

- 接收端返回任意 `2xx` 表示成功。非 `2xx`、网络异常或超时按指数退避重试，首次投递后最长重试 72 小时，单次间隔上限 1 小时。
- 同一投递保持 `webhook-id`、事件 ID 和原始正文；每次尝试生成新的时间戳和签名，重试读取端点当时有效的 URL 和密钥。
- 允许重复投递，不保证不同事件的到达顺序。按 `webhook-id` 幂等，并以资源查询结果为准。
- 连续 20 个业务投递最终失败后，端点暂停。合法更新端点可恢复，空对象也有效；暂停期间未投递的事件不补发。
- 管理接口不提供事件历史、投递历史、重放或手工重发。删除或暂停时已经发出的请求无法撤回。

## 支持范围 <span id="h-oa-webhook-callback-scope" />

- 只支持本文列出的 9 类事件，其他事件类型返回 `400`。
- `agent.session.action_required` 当前只产生 `function_call` 待办。
- `self_hosted` 环境、`environment_connection` 和 `computer_use_approval_request` 待办暂不支持。
- 通知只携带资源 ID 和必要上下文；查询 Session 或 Environment 详情时使用 Agents API 的 Base URL。
