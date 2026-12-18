> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询版本详情

> 按版本号查询 Wiki 页面某个历史版本的详情

<meta property="og:title" content="查询版本详情" />

## 前提 <span id="h-ragapi-wiki-get-revision-prereq" />

已完成 Endpoint 与鉴权配置，详见 [API 总览](/zh/model-studio/rag-api-overview)和[认证](/zh/model-studio/rag-api-authentication)。知识库需已开启 Wiki，开启方法见[创建知识库并导入](/zh/model-studio/rag-api-create-index)与[更新知识库](/zh/model-studio/rag-api-update-index)；Wiki 的适用范围见 [Wiki 与本体知识图谱](/zh/model-studio/rag-wiki)。

## 接口 <span id="h-ragapi-wiki-get-revision-endpoint" />

<strong>POST</strong> `/api/v1/indices/wiki/revisions/get`

版本号从[查询版本列表](/zh/model-studio/rag-api-wiki-list-revisions)获取，历史版本会被清理，版本号不保证连续。

只能查询历史版本，传入页面当前版本号会返回 `Index.WikiRevisionNotFound`；当前版本的内容用[查询页面详情](/zh/model-studio/rag-api-wiki-get-page)获取。响应只含该版本自身保存的内容，不含来源文档、目录与页面链接。

## 请求体 <span id="h-ragapi-wiki-get-revision-req" />

| 字段         | 必填 | 类型      | 说明                                                                                        | 示例值           |
| ---------- | -- | ------- | ----------------------------------------------------------------------------------------- | ------------- |
| `index_id` | 是  | string  | 知识库 ID，即[创建知识库并导入](/zh/model-studio/rag-api-create-index)返回的 `data.pipelineId`。           | `x7k2m9q4zt`  |
| `slug`     | 是  | string  | 页面路径标识，取自[查询页面列表](/zh/model-studio/rag-api-wiki-list-pages)。按原样传回，区分大小写。最长 255 字节（UTF-8）。 | `concept/rag` |
| `version`  | 是  | integer | 要查询的历史版本号，取自[查询版本列表](/zh/model-studio/rag-api-wiki-list-revisions)。最小值 1。                 | `1`           |

## 请求示例 <span id="h-ragapi-wiki-get-revision-eg" />

```bash
curl -X POST "$BASE_URL/api/v1/indices/wiki/revisions/get" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "index_id": "x7k2m9q4zt",
    "slug": "concept/rag",
    "version": 1
}'
```

其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com`（`{workspace_id}` 为业务空间 ID），`BAILIAN_API_KEY` 为阿里云百炼 API Key。

## 响应示例 <span id="h-ragapi-wiki-get-revision-resp" />

请求成功返回 200。

自动生成版本：

```json
{
  "request_id": "1c250159-372d-9605-b6b4-7b242dc1a540",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "status": "SUCCESS",
  "success": true,
  "data": {
    "slug": "concept/rag",
    "version": 1,
    "title": "RAG",
    "page_type": "CONCEPT",
    "summary": "检索增强生成的基本概念。",
    "edit_type": "AUTO",
    "edited_at": 1796280848223,
    "content": "# RAG\n\n检索增强生成先从知识库取回相关内容，再交给模型生成回答。",
    "aliases": [
      "RAG"
    ]
  }
}
```

人工编辑版本：

```json
{
  "request_id": "7f2c9d41-8a5b-4c6d-9e0f-1a2b3c4d5e6f",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "status": "SUCCESS",
  "success": true,
  "data": {
    "slug": "concept/rag",
    "version": 2,
    "title": "检索增强生成",
    "page_type": "CONCEPT",
    "summary": "先检索再生成的问答范式。",
    "edit_type": "USER",
    "edited_at": 1796283147876,
    "content": "# 检索增强生成\n\n先从知识库检索相关切片，再交给模型生成回答。",
    "aliases": [
      "RAG"
    ]
  }
}
```

## 响应字段 <span id="h-ragapi-wiki-get-revision-dto" />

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

| 字段          | 类型             | 说明                                                                    |
| ----------- | -------------- | --------------------------------------------------------------------- |
| `slug`      | string         | 页面路径标识                                                                |
| `version`   | integer        | 该历史版本的版本号                                                             |
| `title`     | string         | 该版本的页面标题                                                              |
| `page_type` | string         | 该版本的页面类型：摘要页 `SUMMARY`、实体页 `ENTITY`、概念页 `CONCEPT`、总览页 `INDEX`         |
| `summary`   | string         | 该版本的页面摘要，无摘要时为空串                                                      |
| `content`   | string         | 该版本的页面正文，Markdown 格式，无正文时为空串                                          |
| `aliases`   | array\<string> | 该版本的页面别名，无别名时为 `[]`                                                   |
| `edit_type` | string         | 该版本的产生方式：`AUTO` 自动生成、`AGENT` 由 Agent 对话工具修改、`USER` 人工编辑、`REVERT` 回滚产生 |
| `edited_at` | integer        | 该版本的产生时间，毫秒级 Unix 时间戳                                                 |

## 错误码 <span id="h-ragapi-wiki-get-revision-errors" />

本接口可能返回的错误码如下，通用鉴权与服务开通错误码见 [Knowledge API 错误码](/zh/model-studio/rag-api-errors)。

| HTTP 状态码 | 错误码                          | 说明                                 |
| -------- | ---------------------------- | ---------------------------------- |
| 400      | `Index.InvalidParameter`     | 参数缺失、非法或越界，按 `message` 定位字段        |
| 400      | `Index.IndexNotExist`        | 知识库不存在或不在当前业务空间                    |
| 400      | `Index.IndexFrozen`          | 知识库已冻结或正在解冻                        |
| 400      | `Index.WikiNotEnabled`       | 知识库未开启 Wiki                        |
| 400      | `Index.WikiPageNotFound`     | `slug` 对应的页面不存在                    |
| 400      | `Index.WikiRevisionNotFound` | `version` 对应的历史版本不存在、已被清理，或为页面当前版本 |
| 400      | `Index.WikiResourceNotFound` | 查询的 Wiki 内容不存在，具体接口与原因见 message    |
