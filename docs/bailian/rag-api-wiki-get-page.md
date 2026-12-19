> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询页面详情

> 按 slug 查询 Wiki 页面的正文、摘要与来源文档

<meta property="og:title" content="查询页面详情" />

## 前提 <span id="h-ragapi-wiki-get-page-prereq" />

已完成 Endpoint 与鉴权配置，详见 [API 总览](/zh/model-studio/rag-api-overview)和[认证](/zh/model-studio/rag-api-authentication)。知识库需已开启 Wiki，开启方法见[创建知识库并导入](/zh/model-studio/rag-api-create-index)与[更新知识库](/zh/model-studio/rag-api-update-index)；Wiki 的适用范围见 [Wiki 与本体知识图谱](/zh/model-studio/rag-wiki)。

## 接口 <span id="h-ragapi-wiki-get-page-endpoint" />

<strong>POST</strong> `/api/v1/indices/wiki/pages/get`

`slug` 从[查询页面列表](/zh/model-studio/rag-api-wiki-list-pages)获取。

## 请求体 <span id="h-ragapi-wiki-get-page-req" />

| 字段         | 必填 | 类型     | 说明                                                                                        | 示例值           |
| ---------- | -- | ------ | ----------------------------------------------------------------------------------------- | ------------- |
| `index_id` | 是  | string | 知识库 ID，即[创建知识库并导入](/zh/model-studio/rag-api-create-index)返回的 `data.pipelineId`。           | `x7k2m9q4zt`  |
| `slug`     | 是  | string | 页面路径标识，取自[查询页面列表](/zh/model-studio/rag-api-wiki-list-pages)。按原样传回，区分大小写。最长 255 字节（UTF-8）。 | `concept/rag` |

## 请求示例 <span id="h-ragapi-wiki-get-page-eg" />

```bash
curl -X POST "$BASE_URL/api/v1/indices/wiki/pages/get" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "index_id": "x7k2m9q4zt",
    "slug": "concept/rag"
}'
```

其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com`（`{workspace_id}` 为业务空间 ID），`BAILIAN_API_KEY` 为阿里云百炼 API Key。

## 响应示例 <span id="h-ragapi-wiki-get-page-resp" />

请求成功返回 200。

子目录页面：

```json
{
  "request_id": "1c250159-372d-9605-b6b4-7b242dc1a540",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "status": "SUCCESS",
  "success": true,
  "data": {
    "wiki_page_id": "bdc0a783-68e6-4de5-ab82-65e5c46a6706",
    "slug": "concept/rag",
    "title": "检索增强生成",
    "page_type": "CONCEPT",
    "summary": "把检索结果作为上下文交给模型生成回答。",
    "content": "# 检索增强生成\n\n先从知识库检索相关内容，再交给模型生成回答。",
    "aliases": [
      "RAG"
    ],
    "folder_id": "cbb27b51-5a37-4fc9-9959-17276307a8f9",
    "category_path": [
      "技术",
      "检索"
    ],
    "out_links": [
      "concept/vector-index"
    ],
    "in_links": [
      "summary/product-doc"
    ],
    "source_docs": [
      {
        "doc_id": "file_abc_123",
        "doc_name": "产品文档.pdf"
      }
    ],
    "version": 2,
    "edit_type": "USER",
    "created_at": 1796280848223,
    "updated_at": 1796283147876
  }
}
```

根目录页面：

```json
{
  "request_id": "6d4e8f2a-1b3c-4d5e-8f9a-0b1c2d3e4f5a",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "status": "SUCCESS",
  "success": true,
  "data": {
    "wiki_page_id": "531537a2-f468-4429-ae85-9602967b86ad",
    "slug": "entity/hangzhou",
    "title": "杭州",
    "page_type": "ENTITY",
    "summary": "浙江省省会。",
    "content": "杭州是浙江省省会。",
    "aliases": [],
    "category_path": [],
    "out_links": [],
    "in_links": [],
    "source_docs": [],
    "version": 1,
    "edit_type": "AUTO",
    "created_at": 1796284723678,
    "updated_at": 1796284723678
  }
}
```

## 响应字段 <span id="h-ragapi-wiki-get-page-dto" />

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

| 字段              | 类型             | 说明                                                                                       |
| --------------- | -------------- | ---------------------------------------------------------------------------------------- |
| `wiki_page_id`  | string         | 页面 ID，页面的稳定标识。更新、删除与回滚页面时与 `slug` 一起回传，两者必须对应同一页面，不匹配时返回 `Index.WikiPageVersionConflict` |
| `slug`          | string         | 页面路径标识，知识库内唯一                                                                            |
| `title`         | string         | 页面标题                                                                                     |
| `page_type`     | string         | 页面类型：摘要页 `SUMMARY`、实体页 `ENTITY`、概念页 `CONCEPT`、总览页 `INDEX`                                |
| `summary`       | string         | 页面摘要，无摘要时为空串                                                                             |
| `content`       | string         | 页面正文，Markdown 格式，无正文时为空串                                                                 |
| `aliases`       | array\<string> | 页面别名，无别名时为 `[]`                                                                          |
| `folder_id`     | string         | 所在目录 ID。根目录页面不返回该字段                                                                      |
| `category_path` | array\<string> | 目录名组成的层级路径，如 `["技术", "检索"]`。根目录页面为 `[]`                                                  |
| `out_links`     | array\<string> | 本页链出的页面 slug，无链出时为 `[]`                                                                  |
| `in_links`      | array\<string> | 链入本页的页面 slug，无链入时为 `[]`                                                                  |
| `source_docs`   | array\<object> | 生成该页面的来源文档，已去重，不含文档原文。无来源时为 `[]`。元素字段见下表。                                                |
| `version`       | integer        | 当前版本号，从 1 起。更新、删除与回滚页面时需回传该值做并发校验                                                        |
| `edit_type`     | string         | 当前版本的产生方式：`AUTO` 自动生成、`AGENT` 由 Agent 对话工具修改、`USER` 人工编辑、`REVERT` 回滚产生                   |
| `created_at`    | integer        | 创建时间，毫秒级 Unix 时间戳                                                                        |
| `updated_at`    | integer        | 最后更新时间，毫秒级 Unix 时间戳                                                                      |

<strong>`data.source_docs[]` 元素</strong>

| 字段         | 类型     | 说明                 |
| ---------- | ------ | ------------------ |
| `doc_id`   | string | 来源文档 ID            |
| `doc_name` | string | 来源文档名称，文档无名时不返回该字段 |

## 错误码 <span id="h-ragapi-wiki-get-page-errors" />

本接口可能返回的错误码如下，通用鉴权与服务开通错误码见 [Knowledge API 错误码](/zh/model-studio/rag-api-errors)。

| HTTP 状态码 | 错误码                      | 说明                          |
| -------- | ------------------------ | --------------------------- |
| 400      | `Index.InvalidParameter` | 参数缺失、非法或越界，按 `message` 定位字段 |
| 400      | `Index.IndexNotExist`    | 知识库不存在或不在当前业务空间             |
| 400      | `Index.IndexFrozen`      | 知识库已冻结或正在解冻                 |
| 400      | `Index.WikiNotEnabled`   | 知识库未开启 Wiki                 |
| 400      | `Index.WikiPageNotFound` | `slug` 对应的页面不存在             |
