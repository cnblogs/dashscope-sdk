> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 概览

> OpenAI 兼容 API 的 Endpoint、认证方式与 SDK 安装。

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

## SDK 安装 <span id="h-oa-sdk" />

安装 OpenAI Python SDK：

```bash
pip install openai requests
```

调用示例见[快速开始](/zh/model-studio/openai-compatible-agents-api-quickstart)。
