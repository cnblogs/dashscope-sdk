> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 概览

> Managed Agents API 是阿里云百炼提供的智能体托管运行时，由平台托管会话、沙箱、工具执行与事件流。

<meta property="og:title" content="概览" />

<Note>
  调用前请先配置[认证](/zh/model-studio/managed-agents-api-authentication)；错误处理见[错误码](/zh/model-studio/managed-agents-api-errors)。
</Note>

## 前提条件 <span id="1cea3ecb89xo6" />

1. 已开通阿里云百炼，并[创建 API Key](/zh/model-studio/managed-agents-api-authentication)。
2. <strong>获取工作空间 ID</strong>：阿里云百炼控制台右上角下拉菜单查看，形如 `ws_xxxxxxxxxxxx`。

## Endpoint <span id="b9b8655d4821h" />

API 基地址按工作空间与地域拼装：

```text
https://{workspace_id}.{region}.maas.aliyuncs.com/api/v1/agentstudio
```

- `workspace_id`：工作空间 ID，例如 `ws_xxxxxxxxxxxx`
- `region`：地域 ID，当前仅支持 `cn-beijing`

## SDK <span id="h-sdk" />

除直接调用 REST 接口外，还可通过 Python 或 Java SDK 接入。Managed Agents 模块要求 Python SDK v1.26.2 及以上、Java SDK v2.22.24 及以上。若已安装旧版本，请重新执行安装命令以升级。

会话级智能体配置覆盖（`agent` 对象与 patch）和会话级 MCP 请求头（`mcp_configs`）需要 Python SDK v1.27.7 及以上、Java SDK v2.23.2 及以上；直接调用 REST 接口不受此限制。

<CodeGroup dropdown>
  ```python
  pip install dashscope
  ```

  ```java
  <dependency>
      <groupId>com.alibaba</groupId>
      <artifactId>dashscope-sdk-java</artifactId>
  </dependency>
  ```
</CodeGroup>

## 请求与响应 <span id="h-req-resp" />

- 请求体为 JSON，`Content-Type: application/json`
- 每次响应携带 `x-request-id` 头，可用于定位具体请求
- 列表端点支持分页：`limit`（默认 20，最大 100）、`page`（首次不传，后续传上一次响应的 `next_page`）。响应不含 `next_page` 表示已是末页。会话资源列表例外：`limit` 取值 1～1000，默认 100
