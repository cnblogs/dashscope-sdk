> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 指定文档提交 Wiki 生成

> 对指定文档提交 Wiki 生成，返回本次提交的条数统计

<meta property="og:title" content="指定文档提交 Wiki 生成" />

## 前提 <span id="h-ragapi-wiki-submit-documents-prereq" />

已完成 Endpoint 与鉴权配置，详见 [API 总览](/zh/model-studio/rag-api-overview)和[认证](/zh/model-studio/rag-api-authentication)。知识库需已开启 Wiki，开启方法见[创建知识库并导入](/zh/model-studio/rag-api-create-index)与[更新知识库](/zh/model-studio/rag-api-update-index)；Wiki 的适用范围见 [Wiki 与本体知识图谱](/zh/model-studio/rag-wiki)。

## 接口 <span id="h-ragapi-wiki-submit-documents-endpoint" />

<strong>POST</strong> `/api/v1/indices/wiki/documents/submit`

整库提交一轮生成用[按文档状态提交 Wiki 生成](/zh/model-studio/rag-api-wiki-submit)。

判据不符的文档只计入 `skipped`，不会让整个请求失败。`success` 只表示提交请求被受理，逐篇结果看 `submitted`、`skipped` 与 `failed`；整批文档都提交失败时请求本身仍返回成功。逐篇失败原因用[查询文档列表](/zh/model-studio/rag-api-list-documents)或[查询文件详情列表](/zh/model-studio/rag-api-list-file-details)返回的 `wiki_error_message` 查看。

## 请求体 <span id="h-ragapi-wiki-submit-documents-req" />

| 字段         | 必填 | 类型             | 说明                                                                                                              | 示例值                                              |
| ---------- | -- | -------------- | --------------------------------------------------------------------------------------------------------------- | ------------------------------------------------ |
| `index_id` | 是  | string         | 知识库 ID，即[创建知识库并导入](/zh/model-studio/rag-api-create-index)返回的 `data.pipelineId`。                                 | `x7k2m9q4zt`                                     |
| `doc_ids`  | 是  | array\<string> | 要提交生成的文档 ID 列表，取自[查询文档列表](/zh/model-studio/rag-api-list-documents)。不能为空数组。重复 ID 按出现次数计入 `requested`，同一篇文档只生成一次。 | `["file_abc_123","file_def_456","file_ghi_789"]` |

## 请求示例 <span id="h-ragapi-wiki-submit-documents-eg" />

```bash
curl -X POST "$BASE_URL/api/v1/indices/wiki/documents/submit" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "index_id": "x7k2m9q4zt",
    "doc_ids": ["file_abc_123", "file_def_456", "file_ghi_789"]
}'
```

其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com`（`{workspace_id}` 为业务空间 ID），`BAILIAN_API_KEY` 为阿里云百炼 API Key。

## 响应示例 <span id="h-ragapi-wiki-submit-documents-resp" />

请求成功返回 200。

部分文档被跳过：

```json
{
  "request_id": "4b8e2d05-71f9-9c36-a05d-3e7b1c9f8240",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "status": "SUCCESS",
  "success": true,
  "data": {
    "requested": 5,
    "submitted": 3,
    "skipped": 2,
    "failed": 0
  }
}
```

全部文档失败：

```json
{
  "request_id": "1f6c93a8-40b2-97e5-8d14-6a2e5b7c0391",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "status": "SUCCESS",
  "success": true,
  "data": {
    "requested": 3,
    "submitted": 0,
    "skipped": 0,
    "failed": 3
  }
}
```

## 响应字段 <span id="h-ragapi-wiki-submit-documents-dto" />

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

| 字段          | 类型      | 说明                                                                                                                                                                       |
| ----------- | ------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `requested` | integer | 本次请求的文档条数，等于 `submitted`、`skipped` 与 `failed` 之和                                                                                                                         |
| `submitted` | integer | 已提交生成的文档条数。生成异步进行，进展用[查询 Wiki 生成进度](/zh/model-studio/rag-api-wiki-progress)查看                                                                                            |
| `skipped`   | integer | 未提交的文档条数。导入未完成、已生成成功、正在生成或取消中、以及在本知识库下查不到的文档都计入这一档，不报错                                                                                                                   |
| `failed`    | integer | 提交失败的文档条数。这些文档已置为生成失败，可再次提交重投。逐篇失败原因用[查询文档列表](/zh/model-studio/rag-api-list-documents)或[查询文件详情列表](/zh/model-studio/rag-api-list-file-details)返回的 `wiki_error_message` 查看 |

## 错误码 <span id="h-ragapi-wiki-submit-documents-errors" />

本接口可能返回的错误码如下，通用鉴权与服务开通错误码见 [Knowledge API 错误码](/zh/model-studio/rag-api-errors)。

| HTTP 状态码 | 错误码                            | 说明                                        |
| -------- | ------------------------------ | ----------------------------------------- |
| 400      | `Index.InvalidParameter`       | 参数缺失、`doc_ids` 为空数组或条数越界，按 `message` 定位字段 |
| 400      | `Index.IndexNotExist`          | 知识库不存在或不在当前业务空间                           |
| 400      | `Index.WikiPreconditionNotMet` | 知识库刚创建、尚未就绪，稍后重试                          |
| 400      | `Index.WikiNotEnabled`         | 知识库未开启 Wiki                               |
| 409      | `Index.WikiCancelInProgress`   | 本知识库的取消尚未结束，等取消完成后再提交                     |
