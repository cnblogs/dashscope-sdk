> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 概览

> Harness Sandbox API 的前提条件、Endpoint 拼装、鉴权方式、文件上传与错误响应。

<meta property="og:title" content="概览" />

<Note>
  调用前请先配置[认证](/zh/model-studio/sandbox-api-authentication)；错误处理见[错误码](/zh/model-studio/sandbox-api-errors)。
</Note>

Harness Sandbox API 兼容 [E2B](https://e2b.dev/docs) 协议，提供沙箱实例的生命周期管理、模版管理与文件上传能力。管控面请求经阿里云百炼 AI 网关转发。

## 前提条件 <span id="h-sandbox-api-prereq" />

1. 已开通阿里云百炼，并[创建 API Key](/zh/model-studio/sandbox-api-authentication)。
2. **完成服务授权**：首次使用 Sandbox 需完成 SLR 授权，详见[快速开始](/zh/model-studio/sandbox-quick-start)。
3. **获取工作空间 ID**：阿里云百炼控制台右上角下拉菜单查看，形如 `{workspace_id}`。

## Endpoint <span id="h-sandbox-api-endpoint" />

API 基地址按工作空间与地域拼装：

```text
https://{workspace_id}.{region}.maas.aliyuncs.com/api/v1/agentstudio/sandbox
```

- `workspace_id`：工作空间 ID
- `region`：地域 ID，当前仅支持 `cn-beijing`

## 文件上传 <span id="h-sandbox-api-file-upload" />

模板挂载文件通过 `POST /api/v1/agentstudio/files` 上传，请求带 `source=sandbox_template`，待 `status` 变为 `available` 后再写入 `mntConfig`。表单上传、预签名票据、直传、确认、查询状态、下载和删除的完整接口与示例见[模板文件 API](/zh/model-studio/sandbox-api-files)。

### 文件限制 <span id="h-sandbox-api-file-upload-limits" />

| 维度        | 限制     |
| --------- | ------ |
| 单文件大小     | 50 MB  |
| 工作空间文件总容量 | 100 GB |
| 保存时效      | 30 天   |

文件类型按扩展名校验：`.yaml` 可上传；`.csv`、`.yml`、`.sh`、`.whl`、`.tar.gz` 不支持；`.ts` 返回视频格式错误。完整范围以接口返回为准。

<Note>
  只有 `source=sandbox_template` 且 `status=available` 的文件可写入 `mntConfig`。文件相关错误码见[错误码](/zh/model-studio/sandbox-api-errors)。
</Note>

## E2B 官方参考 <span id="h-sandbox-api-e2b-ref" />

Sandbox 当前对外提供兼容 E2B 协议的 HTTP API。各接口的方法、路径与响应结构贴近 E2B 官方定义，除更新模版为阿里云百炼自定义协议外，其余接口的通用字段与语义可参阅 E2B 官方 API 文档：

- [E2B API Reference](https://docs.e2b.dev/api-reference)

<Note>
  本文说明阿里云百炼侧的鉴权、Endpoint、文件上传与扩展配置；通用协议字段可对照 E2B 官方文档理解。
</Note>

## SDK <span id="h-sandbox-api-sdk" />

除直接调用 REST 接口外，还可通过 E2B 官方 SDK 接入。详见[实例管理与使用](/zh/model-studio/sandbox-instance-management)。
