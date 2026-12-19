> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 按文档状态提交 Wiki 生成

> 按文档状态筛选整库文档，批量提交 Wiki 生成

<meta property="og:title" content="按文档状态提交 Wiki 生成" />

## 前提 <span id="h-ragapi-wiki-submit-prereq" />

已完成 Endpoint 与鉴权配置，详见 [API 总览](/zh/model-studio/rag-api-overview)和[认证](/zh/model-studio/rag-api-authentication)。知识库需已开启 Wiki，开启方法见[创建知识库并导入](/zh/model-studio/rag-api-create-index)与[更新知识库](/zh/model-studio/rag-api-update-index)；Wiki 的适用范围见 [Wiki 与本体知识图谱](/zh/model-studio/rag-wiki)。

## 接口 <span id="h-ragapi-wiki-submit-endpoint" />

<strong>POST</strong> `/api/v1/indices/wiki/submit`

提交范围由 `doc_status` 决定。返回只代表已受理，生成异步进行，进展用[查询 Wiki 生成进度](/zh/model-studio/rag-api-wiki-progress)查看。只提交指定若干文档时用[指定文档提交 Wiki 生成](/zh/model-studio/rag-api-wiki-submit-documents)。

重复提交是安全的：同一篇文档不会被重复生成，已在生成中或已生成成功的文档会被跳过。

## 请求体 <span id="h-ragapi-wiki-submit-req" />

| 字段           | 必填 | 类型     | 说明                                                                                                              | 示例值          |
| ------------ | -- | ------ | --------------------------------------------------------------------------------------------------------------- | ------------ |
| `index_id`   | 是  | string | 知识库 ID，即[创建知识库并导入](/zh/model-studio/rag-api-create-index)返回的 `data.pipelineId`。                                 | `x7k2m9q4zt` |
| `doc_status` | 否  | string | 本次要提交生成的文档状态。<br />`PENDING` 只提交待提交的文档，`ALL` 一并提交无需处理、待提交与生成失败的文档，`FAILED` 只重投生成失败的文档。<br />生成中与已生成成功的文档都不在范围内。 | `FAILED`     |

## 请求示例 <span id="h-ragapi-wiki-submit-eg" />

按待提交状态提交：

```bash
curl -X POST "$BASE_URL/api/v1/indices/wiki/submit" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "index_id": "x7k2m9q4zt"
}'
```

按生成失败状态重投：

```bash
curl -X POST "$BASE_URL/api/v1/indices/wiki/submit" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "index_id": "x7k2m9q4zt",
    "doc_status": "FAILED"
}'
```

其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com`（`{workspace_id}` 为业务空间 ID），`BAILIAN_API_KEY` 为阿里云百炼 API Key。

## 响应示例 <span id="h-ragapi-wiki-submit-resp" />

请求成功返回 200。

按待提交状态提交：

```json
{
  "request_id": "2a7f5c19-63d8-9b40-8e21-5f0a7c3d9416",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "status": "SUCCESS",
  "success": true,
  "data": {
    "accepted": true
  }
}
```

按生成失败状态重投：

```json
{
  "request_id": "9d1b48e7-25c3-9a60-b7f4-8e2d6a1c0537",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "status": "SUCCESS",
  "success": true,
  "data": {
    "accepted": true
  }
}
```

## 响应字段 <span id="h-ragapi-wiki-submit-dto" />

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

| 字段         | 类型      | 说明                                                                                     |
| ---------- | ------- | -------------------------------------------------------------------------------------- |
| `accepted` | boolean | 提交是否已受理，成功时为 `true`。生成异步进行，进展用[查询 Wiki 生成进度](/zh/model-studio/rag-api-wiki-progress)查看 |

## 错误码 <span id="h-ragapi-wiki-submit-errors" />

本接口可能返回的错误码如下，通用鉴权与服务开通错误码见 [Knowledge API 错误码](/zh/model-studio/rag-api-errors)。

| HTTP 状态码 | 错误码                            | 说明                                |
| -------- | ------------------------------ | --------------------------------- |
| 400      | `Index.InvalidParameter`       | 参数缺失、非法或取值不在白名单内，按 `message` 定位字段 |
| 400      | `Index.IndexNotExist`          | 知识库不存在或不在当前业务空间                   |
| 400      | `Index.WikiPreconditionNotMet` | 知识库刚创建、尚未就绪，稍后重试                  |
| 400      | `Index.WikiNotEnabled`         | 知识库未开启 Wiki                       |
| 409      | `Index.WikiCancelInProgress`   | 本知识库的取消尚未结束，等取消完成后再提交             |
