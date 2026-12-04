> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 认证

> MCP API 使用百炼 API Key 鉴权，并通过工作空间 Endpoint 访问。

<meta property="og:title" content="认证" />

MCP API 使用阿里云百炼 API Key 鉴权。每个请求通过 HTTP Header 携带 API Key。

## 获取 API Key <span id="h-mcp-api-auth-key" />

1. 登录[阿里云百炼控制台](https://bailian.console.aliyun.com/)。
2. 前往 [API Key 页面](/zh/model-studio/get-api-key)，创建并复制 API Key。

<Warning>
  API Key 具有工作空间级权限。请妥善保管，不要写入代码仓库或公开渠道。
</Warning>

## 配置 Endpoint <span id="h-mcp-api-auth-endpoint" />

```text
https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/mcp/servers
```

- `workspace_id`：工作空间 ID。登录百炼控制台后，在右上角工作空间菜单中复制。

## 发起请求 <span id="h-mcp-api-auth-request" />

将 API Key 配置到环境变量：

```bash
export DASHSCOPE_API_KEY="sk-xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx"
```

每个请求携带 `Authorization` Header：

```bash
curl "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/mcp/servers/list?pageNo=1&pageSize=10" \
  -H "Authorization: Bearer $DASHSCOPE_API_KEY"
```

## 权限说明 <span id="h-mcp-api-auth-permission" />

- 阿里云主账号可直接调用全部接口。
- RAM 子账号需要获得对应权限授权。
- API Key 的权限范围由控制台配置决定。

<Note>
  认证失败或缺少工作空间信息时，接口返回 `403` `AccessDenied`。错误处理见[MCP API 错误码](/zh/model-studio/mcp-api/errors)。
</Note>
