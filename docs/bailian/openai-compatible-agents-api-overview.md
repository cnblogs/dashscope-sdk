> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 概览

> OpenAI 兼容 API 的 Endpoint、认证方式和可用接口。

<meta property="og:title" content="概览" />

## 前提条件 <span id="h-oa-prereq" />

1. 已开通阿里云百炼，并[创建 API Key](/zh/model-studio/openai-compatible-agents-api-authentication)。
2. 已获取工作空间 ID（`ws_xxxxxxxxxxxx`）。

## Endpoint <span id="h-oa-endpoint" />

```text
https://{workspace_id}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1
```

- `workspace_id`：工作空间 ID。
- 当前地域为 `cn-beijing`。
- 将 `{workspace_id}` 替换为实际工作空间 ID。
- 请求路径拼接在 Base URL 之后，例如 `POST {Base URL}/agents`。

## 认证 <span id="h-oa-auth" />

全部请求通过 HTTP Header 携带 API Key：

```text
Authorization: Bearer $DASHSCOPE_API_KEY
```

兼容客户端可以同时发送 `OpenAI-Beta: agents=v1`；该接口不依赖该 Header 选择默认值。鉴权、工作空间路由和权限配置见[认证](/zh/model-studio/openai-compatible-agents-api-authentication)。

## 可用 API <span id="h-oa-apis" />

| 资源                                                                       | 端点                                                                  | 用途                 |
| ------------------------------------------------------------------------ | ------------------------------------------------------------------- | ------------------ |
| [Agent](/zh/model-studio/openai-compatible-agents-api-agent)             | `POST /agents`                                                      | 创建可复用 Agent        |
|                                                                          | `GET /agents/{agent_id}`                                            | 获取 Agent           |
|                                                                          | `GET /agents`                                                       | 列出 Agent           |
|                                                                          | `POST /agents/{agent_id}`                                           | 更新 Agent           |
|                                                                          | `DELETE /agents/{agent_id}`                                         | 删除 Agent           |
| [Session](/zh/model-studio/openai-compatible-agents-api-session)         | `POST /agents/sessions`                                             | 创建 Session 并提交首轮输入 |
|                                                                          | `GET /agents/sessions`                                              | 列出 Session         |
|                                                                          | `GET /agents/sessions/{session_id}`                                 | 获取 Session         |
|                                                                          | `POST /agents/sessions/{session_id}`                                | 更新 Session 配置      |
|                                                                          | `DELETE /agents/sessions/{session_id}`                              | 删除 Session         |
| [Event](/zh/model-studio/openai-compatible-agents-api-event)             | `POST /agents/sessions/{session_id}/events`                         | 提交消息、取消或工具结果       |
|                                                                          | `GET /agents/sessions/{session_id}/events`                          | 订阅实时 SSE 事件流       |
| [History](/zh/model-studio/openai-compatible-agents-api-turns)           | `GET /agents/sessions/{session_id}/turns`                           | 查询 Turn            |
|                                                                          | `GET /agents/sessions/{session_id}/items`                           | 查询 Item            |
|                                                                          | `GET /agents/sessions/{session_id}/subagents`                       | 查询子 Agent          |
| [Environment](/zh/model-studio/openai-compatible-agents-api-environment) | `POST /agents/environments`                                         | 创建托管环境             |
|                                                                          | `GET /agents/environments/{environment_id}`                         | 获取环境               |
|                                                                          | `GET /agents/environments`                                          | 列出环境               |
|                                                                          | `GET /agents/environments/templates`                                | 列出环境模板             |
|                                                                          | `GET /agents/environments/templates/{template_id}`                  | 获取环境模板             |
|                                                                          | `POST /agents/environments/templates`                               | 创建环境模板             |
|                                                                          | `POST /agents/environments/templates/{template_id}`                 | 更新环境模板             |
|                                                                          | `DELETE /agents/environments/templates/{template_id}`               | 删除环境模板             |
| [File](/zh/model-studio/openai-compatible-agents-api-file)               | `POST /agents/file`                                                 | 上传源文件              |
|                                                                          | `GET /agents/file`                                                  | 列出源文件              |
|                                                                          | `GET /agents/file/{file_id}`                                        | 获取源文件              |
|                                                                          | `DELETE /agents/file/{file_id}`                                     | 删除源文件              |
|                                                                          | `POST /agents/environments/{environment_id}/files`                  | 将源文件写入环境           |
| [Artifact](/zh/model-studio/openai-compatible-agents-api-artifact)       | `GET /agents/sessions/{session_id}/artifacts`                       | 查询产物               |
|                                                                          | `GET /agents/sessions/{session_id}/artifacts/{artifact_id}/content` | 下载产物               |
| [Vault](/zh/model-studio/openai-compatible-agents-api-vault)             | `POST /vaults`                                                      | 创建 Vault           |
|                                                                          | `POST /vaults/{vault_id}/credentials`                               | 创建 Credential      |

上表是常用接口示例，不是完整清单；完整接口见左侧导航。

## SDK 安装 <span id="h-oa-sdk" />

安装 OpenAI Python SDK：

```bash
pip install openai requests
```

调用示例见[快速开始](/zh/model-studio/openai-compatible-agents-api-quickstart)。
