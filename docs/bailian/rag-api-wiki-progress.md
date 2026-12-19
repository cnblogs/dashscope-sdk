> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询生成进度

> 按文档级 Wiki 生成状态统计知识库内的文档数量

<meta property="og:title" content="查询生成进度" />

## 前提 <span id="h-ragapi-wiki-progress-prereq" />

已完成 Endpoint 与鉴权配置，详见 [API 总览](/zh/model-studio/rag-api-overview)和[认证](/zh/model-studio/rag-api-authentication)。本接口不要求知识库已开启 Wiki；Wiki 的开启方法见[创建知识库并导入](/zh/model-studio/rag-api-create-index)与[更新知识库](/zh/model-studio/rag-api-update-index)。

## 接口 <span id="h-ragapi-wiki-progress-endpoint" />

<strong>POST</strong> `/api/v1/indices/wiki/progress`

Wiki 的开启通过[创建知识库并导入](/zh/model-studio/rag-api-create-index)或[更新知识库](/zh/model-studio/rag-api-update-index)完成，开启后存量文档自动进入待提交。

## 请求体 <span id="h-ragapi-wiki-progress-req" />

| 字段         | 必填 | 类型     | 说明                                                                              | 示例值          |
| ---------- | -- | ------ | ------------------------------------------------------------------------------- | ------------ |
| `index_id` | 是  | string | 知识库 ID，即[创建知识库并导入](/zh/model-studio/rag-api-create-index)返回的 `data.pipelineId`。 | `x7k2m9q4zt` |

## 请求示例 <span id="h-ragapi-wiki-progress-eg" />

```bash
curl -X POST "$BASE_URL/api/v1/indices/wiki/progress" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "index_id": "x7k2m9q4zt"
}'
```

其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com`（`{workspace_id}` 为业务空间 ID），`BAILIAN_API_KEY` 为阿里云百炼 API Key。

## 响应示例 <span id="h-ragapi-wiki-progress-resp" />

请求成功返回 200。

生成进行中：

```json
{
  "request_id": "0b9c47a1-52e8-9d34-b1f7-6a3c8e5d2049",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "status": "SUCCESS",
  "success": true,
  "data": {
    "none": 0,
    "pending": 3,
    "processing": 5,
    "cancelling": 0,
    "ready": 40,
    "failed": 2
  }
}
```

全部生成完成：

```json
{
  "request_id": "7e3a91c6-84d2-9f50-a6b8-2c1d4e7f9083",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "status": "SUCCESS",
  "success": true,
  "data": {
    "none": 0,
    "pending": 0,
    "processing": 0,
    "cancelling": 0,
    "ready": 50,
    "failed": 0
  }
}
```

## 响应字段 <span id="h-ragapi-wiki-progress-dto" />

| 字段            | 类型      | 说明                            |
| ------------- | ------- | ----------------------------- |
| `request_id`  | string  | 请求唯一标识，排查问题时请提供此 ID。          |
| `code`        | string  | 响应码，成功时为 `Success`。           |
| `status_code` | integer | 响应体中的业务状态码，不代表传输层 HTTP 状态码。   |
| `success`     | boolean | 请求是否成功，判定调用结果以此字段为准。          |
| `message`     | string  | 响应消息，成功时为 `success`。          |
| `status`      | string  | 请求状态：成功 `SUCCESS`，失败 `ERROR`。 |
| `data`        | object  | 子字段见下表。                       |

<strong>`data` 子字段</strong>

| 字段           | 类型      | 说明                                     |
| ------------ | ------- | -------------------------------------- |
| `none`       | integer | 无需 Wiki 处理的文档数。未开启 Wiki 的知识库，文档全部落在这一档 |
| `pending`    | integer | 待提交的文档数。新导入的文档与生成被撤销的文档都在这一档           |
| `processing` | integer | 生成中的文档数                                |
| `cancelling` | integer | 取消中的文档数。取消受理后文档先进入这一档，再落到待提交、生成成功或生成失败 |
| `ready`      | integer | 生成成功的文档数                               |
| `failed`     | integer | 生成失败的文档数。这些文档不会被再次自动生成，需要手动重新提交        |

## 错误码 <span id="h-ragapi-wiki-progress-errors" />

本接口可能返回的错误码如下，通用鉴权与服务开通错误码见 [Knowledge API 错误码](/zh/model-studio/rag-api-errors)。

| HTTP 状态码 | 错误码                      | 说明                |
| -------- | ------------------------ | ----------------- |
| 400      | `Index.InvalidParameter` | `index_id` 缺失或为空白 |
| 400      | `Index.IndexNotExist`    | 知识库不存在或不在当前业务空间   |
