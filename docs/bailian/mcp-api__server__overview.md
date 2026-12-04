> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 服务管理

> 查询、创建、更新和删除 MCP 服务。

<meta property="og:title" content="服务管理" />

服务管理接口用于查询 MCP 列表和详情、创建自定义 MCP、更新配置以及删除服务。

| 接口                                                  | 方法                  | 说明             |
| --------------------------------------------------- | ------------------- | -------------- |
| [查询 MCP 列表](/zh/model-studio/mcp-api/server/list)   | GET `/list`         | 分页查询官方和自定义 MCP |
| [创建自定义 MCP](/zh/model-studio/mcp-api/server/create) | POST `/`            | 创建并部署自定义 MCP   |
| [查询 MCP 详情](/zh/model-studio/mcp-api/server/get)    | GET `/{mcpCode}`    | 查询 MCP 详情      |
| [更新自定义 MCP](/zh/model-studio/mcp-api/server/update) | POST `/{mcpCode}`   | 更新名称、描述或配置     |
| [删除自定义 MCP](/zh/model-studio/mcp-api/server/delete) | DELETE `/{mcpCode}` | 删除自定义 MCP      |
