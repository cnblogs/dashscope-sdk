> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新页面

> 更新 Wiki 页面的标题、摘要或正文

<meta property="og:title" content="更新页面" />

## 前提 <span id="h-ragapi-wiki-update-page-prereq" />

已完成 Endpoint 与鉴权配置，详见 [API 总览](/zh/model-studio/rag-api-overview)和[认证](/zh/model-studio/rag-api-authentication)。知识库需已开启 Wiki，开启方法见[创建知识库并导入](/zh/model-studio/rag-api-create-index)与[更新知识库](/zh/model-studio/rag-api-update-index)；Wiki 的适用范围见 [Wiki 与本体知识图谱](/zh/model-studio/rag-wiki)。

## 接口 <span id="h-ragapi-wiki-update-page-endpoint" />

<strong>POST</strong> `/api/v1/indices/wiki/pages/update`

成功返回更新后的完整页面。三项可选字段各自独立：不传保持原值，摘要与正文传空串表示清空。页面类型、别名与所在目录不可修改；`slug` 与 `wiki_page_id` 一起定位页面，两者必须对应同一页面，`slug` 不能用于改名。

`version` 用于并发校验：传入的必须是编辑前读到的当前版本号，页面在此期间被改过则本次更新被拒绝，需重新读取最新版本再提交。传入内容与页面当前内容完全一致时不产生新版本。

## 请求体 <span id="h-ragapi-wiki-update-page-req" />

| 字段             | 必填 | 类型      | 说明                                                                                                                                                                          | 示例值                                                          |
| -------------- | -- | ------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------ |
| `index_id`     | 是  | string  | 知识库 ID，即[创建知识库并导入](/zh/model-studio/rag-api-create-index)返回的 `data.pipelineId`。                                                                                             | `x7k2m9q4zt`                                                 |
| `wiki_page_id` | 是  | string  | 页面 ID，取自[查询页面列表](/zh/model-studio/rag-api-wiki-list-pages)或[查询页面详情](/zh/model-studio/rag-api-wiki-get-page)。<br />与 `slug` 必须对应同一页面，不匹配时返回 `Index.WikiPageVersionConflict`。 | `bdc0a783-68e6-4de5-ab82-65e5c46a6706`                       |
| `slug`         | 是  | string  | 页面路径标识，与 `wiki_page_id` 一起定位页面，两者必须对应同一页面，不能用于改名。最长 255 字节（UTF-8）。                                                                                                          | `concept/rag`                                                |
| `version`      | 是  | integer | 编辑前从[查询页面详情](/zh/model-studio/rag-api-wiki-get-page)读到的当前版本号，用于并发校验。与页面实际版本不一致时拒绝本次更新。最小值 1。                                                                                | `2`                                                          |
| `title`        | 否  | string  | 页面标题。不传保持原值，传了就不能是空白。最长 512 字节（UTF-8）。                                                                                                                                      | —                                                            |
| `summary`      | 否  | string  | 页面摘要。不传保持原值，传空串表示清空。最长 2000 字符。                                                                                                                                             | \`\`                                                         |
| `content`      | 否  | string  | 页面正文，Markdown 格式。<br />不传保持原值，传空串表示清空。<br />传了就会按新正文中的 `[[slug]]` 或 `[[slug\                                                                                                | 显示文字]]` 重算页面链接关系。<br />最长 50000 字符。                          | `# 检索增强生成\n\n先从知识库检索相关内容，再交给模型生成回答。检索结果可用 [[concept/rerank…` |

## 请求示例 <span id="h-ragapi-wiki-update-page-eg" />

修改正文：

```bash
curl -X POST "$BASE_URL/api/v1/indices/wiki/pages/update" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "index_id": "x7k2m9q4zt",
    "wiki_page_id": "bdc0a783-68e6-4de5-ab82-65e5c46a6706",
    "slug": "concept/rag",
    "version": 2,
    "content": "# 检索增强生成\n\n先从知识库检索相关内容，再交给模型生成回答。检索结果可用 [[concept/rerank|重排序]] 进一步筛选。"
}'
```

清空摘要：

```bash
curl -X POST "$BASE_URL/api/v1/indices/wiki/pages/update" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "index_id": "x7k2m9q4zt",
    "wiki_page_id": "bdc0a783-68e6-4de5-ab82-65e5c46a6706",
    "slug": "concept/rag",
    "version": 2,
    "summary": ""
}'
```

其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com`（`{workspace_id}` 为业务空间 ID），`BAILIAN_API_KEY` 为阿里云百炼 API Key。

## 响应示例 <span id="h-ragapi-wiki-update-page-resp" />

请求成功返回 200。

修改正文：

```json
{
  "request_id": "7a3e05c9-46b8-91d2-8c70-5f1a9b3e2864",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "status": "SUCCESS",
  "success": true,
  "data": {
    "wiki_page_id": "bdc0a783-68e6-4de5-ab82-65e5c46a6706",
    "slug": "concept/rag",
    "parent_slug": "",
    "title": "检索增强生成",
    "page_type": "CONCEPT",
    "summary": "把检索结果作为上下文交给模型生成回答。",
    "aliases": [
      "RAG"
    ],
    "content": "# 检索增强生成\n\n先从知识库检索相关内容，再交给模型生成回答。检索结果可用 [[concept/rerank|重排序]] 进一步筛选。",
    "folder_id": "cbb27b51-5a37-4fc9-9959-17276307a8f9",
    "category_path": [
      "技术",
      "检索"
    ],
    "out_links": [
      "concept/rerank"
    ],
    "in_links": [
      "summary/product-doc"
    ],
    "version": 3,
    "updated_at": 1796285901233
  }
}
```

清空摘要：

```json
{
  "request_id": "1b8d62f4-09a7-93c5-b6e1-4d2c8a0f5739",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "status": "SUCCESS",
  "success": true,
  "data": {
    "wiki_page_id": "bdc0a783-68e6-4de5-ab82-65e5c46a6706",
    "slug": "concept/rag",
    "parent_slug": "",
    "title": "检索增强生成",
    "page_type": "CONCEPT",
    "summary": "",
    "aliases": [
      "RAG"
    ],
    "content": "# 检索增强生成\n\n先从知识库检索相关内容，再交给模型生成回答。",
    "folder_id": "cbb27b51-5a37-4fc9-9959-17276307a8f9",
    "category_path": [
      "技术",
      "检索"
    ],
    "out_links": [],
    "in_links": [
      "summary/product-doc"
    ],
    "version": 3,
    "updated_at": 1796285901233
  }
}
```

## 响应字段 <span id="h-ragapi-wiki-update-page-dto" />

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
| `slug`          | string         | 页面路径标识，知识库内唯一，按原样传回即可                                                                    |
| `parent_slug`   | string         | 父页面的 `slug`，没有父页面时为空串                                                                    |
| `title`         | string         | 页面标题                                                                                     |
| `page_type`     | string         | 页面类型：摘要页 `SUMMARY`、实体页 `ENTITY`、概念页 `CONCEPT`、总览页 `INDEX`                                |
| `summary`       | string         | 页面摘要，无摘要时为空串                                                                             |
| `aliases`       | array\<string> | 页面别名，无别名时为 `[]`                                                                          |
| `content`       | string         | 页面正文，Markdown 格式，无正文时为空串                                                                 |
| `folder_id`     | string         | 所在目录 ID，根目录页面为空串                                                                         |
| `category_path` | array\<string> | 目录名组成的层级路径，如 `["技术", "检索"]`。根目录页面为 `[]`                                                  |
| `out_links`     | array\<string> | 本页链出的页面 `slug`，无链出时为 `[]`                                                                |
| `in_links`      | array\<string> | 链入本页的页面 `slug`，无链入时为 `[]`                                                                |
| `version`       | integer        | 操作后的当前版本号。新建为 1，更新与回滚后递增；回滚返回的是回滚后的新版本号，不是目标历史版本号                                        |
| `updated_at`    | integer        | 最后更新时间，毫秒级 Unix 时间戳                                                                      |

## 错误码 <span id="h-ragapi-wiki-update-page-errors" />

本接口可能返回的错误码如下，通用鉴权与服务开通错误码见 [Knowledge API 错误码](/zh/model-studio/rag-api-errors)。

| HTTP 状态码 | 错误码                                    | 说明                                                              |
| -------- | -------------------------------------- | --------------------------------------------------------------- |
| 400      | `Index.InvalidParameter`               | 参数缺失、`title` 传了空白或长度越界，按 `message` 定位字段                         |
| 400      | `Index.IndexNotExist`                  | 知识库不存在或不在当前业务空间                                                 |
| 400      | `Index.IndexFrozen`                    | 知识库已冻结或正在解冻                                                     |
| 400      | `Index.WikiNotEnabled`                 | 知识库未开启 Wiki                                                     |
| 400      | `Index.WikiPageNotFound`               | `wiki_page_id` 对应的页面不存在                                         |
| 409      | `Index.WikiGenerationInProgress`       | 知识库正在生成 Wiki，生成完成后再编辑页面                                         |
| 409      | `Index.WikiPageVersionConflict`        | `version` 与页面当前版本不一致，或 `slug` 与 `wiki_page_id` 不匹配；重新读取最新版本后再提交 |
| 409      | `Index.WikiPageSourceEvidenceConflict` | 页面的来源文档不在生成完成状态，等该文档生成完成后再编辑                                    |
| 409      | `Index.WikiPageConflictUnknown`        | 其他写入冲突，`message` 给出具体原因                                         |
| 408      | `Index.WikiOperationTimeout`           | 操作超时、结果未确认，先刷新页面状态再决定是否重试                                       |
| 408      | `Index.WikiPageWriteTimeout`           | 等待写入结果超时、结果未确认，先刷新页面状态再决定是否重试                                   |
| 502      | `Index.WikiPageSyncFailed`             | 变更已回滚、未保存，可直接重试                                                 |
| 502      | `Index.WikiPageSyncUnconfirmed`        | 变更是否生效未确认，先刷新页面状态再决定是否重试                                        |
