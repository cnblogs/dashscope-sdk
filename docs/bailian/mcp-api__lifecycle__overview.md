> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 生命周期

> 开通、关闭、停用和启用 MCP 服务。

<meta property="og:title" content="生命周期" />

生命周期接口用于开通和关闭官方 MCP，以及停用和启用自定义 MCP。

| 接口                                                        | 方法                           | 说明        |
| --------------------------------------------------------- | ---------------------------- | --------- |
| [开通 MCP](/zh/model-studio/mcp-api/lifecycle/activate)     | POST `/{mcpCode}/activate`   | 开通官方 MCP  |
| [关闭官方 MCP](/zh/model-studio/mcp-api/lifecycle/deactivate) | POST `/{mcpCode}/deactivate` | 关闭官方 MCP  |
| [停用自定义 MCP](/zh/model-studio/mcp-api/lifecycle/disable)   | POST `/{mcpCode}/disable`    | 停用自定义 MCP |
| [启用自定义 MCP](/zh/model-studio/mcp-api/lifecycle/enable)    | POST `/{mcpCode}/enable`     | 启用自定义 MCP |
