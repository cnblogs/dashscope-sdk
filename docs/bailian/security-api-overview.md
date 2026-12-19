> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 概览

> Security API 的前提条件、Endpoint 拼装与鉴权方式。

<meta property="og:title" content="概览" />

<Note>
  调用前请先配置[认证](/zh/model-studio/security-api-authentication)；错误处理见[错误码](/zh/model-studio/security-api-errors)。
</Note>

Security API 提供 Agent 安全防护数据的查询与告警导出能力。文档路径前缀为 `/api/v1/agentstudio/security`。

## 前提条件 <span id="h-secapi-overview-prereq" />

1. 已开通阿里云百炼，并[创建 API Key](/zh/model-studio/security-api-authentication)。
2. **获取工作空间 ID**：阿里云百炼控制台右上角下拉菜单查看，形如 `{workspace_id}`。

## Endpoint <span id="h-secapi-overview-endpoint" />

API 基地址按工作空间与地域拼装：

```text
https://{workspace_id}.{region}.maas.aliyuncs.com/api/v1/agentstudio/security
```

- `workspace_id`：工作空间 ID
- `region`：地域 ID，当前仅支持 `cn-beijing`
