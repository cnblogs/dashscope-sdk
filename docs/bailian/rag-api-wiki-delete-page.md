> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 删除页面

> 删除知识库中的 Wiki 页面

<meta property="og:title" content="删除页面" />

## 前提 <span id="h-ragapi-wiki-delete-page-prereq" />

已完成 Endpoint 与鉴权配置，详见 [API 总览](/zh/model-studio/rag-api-overview)和[认证](/zh/model-studio/rag-api-authentication)。知识库需已开启 Wiki，开启方法见[创建知识库并导入](/zh/model-studio/rag-api-create-index)与[更新知识库](/zh/model-studio/rag-api-update-index)；Wiki 的适用范围见 [Wiki 与本体知识图谱](/zh/model-studio/rag-wiki)。

## 接口 <span id="h-ragapi-wiki-delete-page-endpoint" />

<strong>POST</strong> `/api/v1/indices/wiki/pages/delete`

删除指定页面，删除后该页面不再出现在[查询页面列表](/zh/model-studio/rag-api-wiki-list-pages)与检索结果中。`slug` 与 `wiki_page_id` 一起定位页面，两者必须对应同一页面；`version` 用于并发校验：传入删除前读到的当前版本号，页面在此期间被改过则本次删除被拒绝，需重新读取最新版本再提交。

本接口成功时不返回 `data`，以响应中的 `success` 判定删除结果。

## 请求体 <span id="h-ragapi-wiki-delete-page-req" />

| 字段             | 必填 | 类型      | 说明                                                                                                                                                                              | 示例值                                    |
| -------------- | -- | ------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------- |
| `index_id`     | 是  | string  | 知识库 ID，即[创建知识库并导入](/zh/model-studio/rag-api-create-index)返回的 `data.pipelineId`。                                                                                                 | `x7k2m9q4zt`                           |
| `wiki_page_id` | 是  | string  | 要删除的页面 ID，取自[查询页面列表](/zh/model-studio/rag-api-wiki-list-pages)或[查询页面详情](/zh/model-studio/rag-api-wiki-get-page)。<br />与 `slug` 必须对应同一页面，不匹配时返回 `Index.WikiPageVersionConflict`。 | `bdc0a783-68e6-4de5-ab82-65e5c46a6706` |
| `slug`         | 是  | string  | 页面路径标识，与 `wiki_page_id` 一起定位页面，两者必须对应同一页面。最长 255 字节（UTF-8）。                                                                                                                     | `concept/rag`                          |
| `version`      | 是  | integer | 删除前从[查询页面详情](/zh/model-studio/rag-api-wiki-get-page)读到的当前版本号，用于并发校验。与页面实际版本不一致时拒绝本次删除。最小值 1。                                                                                    | `2`                                    |

## 请求示例 <span id="h-ragapi-wiki-delete-page-eg" />

```bash
curl -X POST "$BASE_URL/api/v1/indices/wiki/pages/delete" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "index_id": "x7k2m9q4zt",
    "wiki_page_id": "bdc0a783-68e6-4de5-ab82-65e5c46a6706",
    "slug": "concept/rag",
    "version": 2
}'
```

其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com`（`{workspace_id}` 为业务空间 ID），`BAILIAN_API_KEY` 为阿里云百炼 API Key。

## 响应示例 <span id="h-ragapi-wiki-delete-page-resp" />

请求成功返回 200。

删除成功：

```json
{
  "request_id": "4d7b90e2-63a1-95c8-b0f4-2e8c1a5d7093",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "status": "SUCCESS",
  "success": true
}
```

## 响应字段 <span id="h-ragapi-wiki-delete-page-dto" />

| 字段            | 类型      | 说明                            |
| ------------- | ------- | ----------------------------- |
| `request_id`  | string  | 请求唯一标识，排查问题时请提供此 ID。          |
| `code`        | string  | 响应码，成功时为 `Success`。           |
| `status_code` | integer | 响应体中的业务状态码，不代表传输层 HTTP 状态码。   |
| `success`     | boolean | 请求是否成功，判定调用结果以此字段为准。          |
| `message`     | string  | 响应消息，成功时为 `success`。          |
| `status`      | string  | 请求状态：成功 `SUCCESS`，失败 `ERROR`。 |

## 错误码 <span id="h-ragapi-wiki-delete-page-errors" />

本接口可能返回的错误码如下，通用鉴权与服务开通错误码见 [Knowledge API 错误码](/zh/model-studio/rag-api-errors)。

| HTTP 状态码 | 错误码                                    | 说明                                                              |
| -------- | -------------------------------------- | --------------------------------------------------------------- |
| 400      | `Index.InvalidParameter`               | 参数缺失或长度越界，按 `message` 定位字段                                      |
| 400      | `Index.IndexNotExist`                  | 知识库不存在或不在当前业务空间                                                 |
| 400      | `Index.IndexFrozen`                    | 知识库已冻结或正在解冻                                                     |
| 400      | `Index.WikiNotEnabled`                 | 知识库未开启 Wiki                                                     |
| 400      | `Index.WikiPageNotFound`               | `wiki_page_id` 对应的页面不存在                                         |
| 409      | `Index.WikiGenerationInProgress`       | 知识库正在生成 Wiki 或该页面有未完成的发布，生成完成后再删除                               |
| 409      | `Index.WikiPageVersionConflict`        | `version` 与页面当前版本不一致，或 `slug` 与 `wiki_page_id` 不匹配；重新读取最新版本后再提交 |
| 409      | `Index.WikiPageSourceEvidenceConflict` | 页面的来源文档不在生成完成状态，等该文档生成完成后再删除                                    |
| 409      | `Index.WikiPageConflictUnknown`        | 其他写入冲突，`message` 给出具体原因                                         |
| 408      | `Index.WikiOperationTimeout`           | 操作超时、结果未确认，先刷新页面状态再决定是否重试                                       |
| 408      | `Index.WikiPageWriteTimeout`           | 等待写入结果超时、结果未确认，先刷新页面状态再决定是否重试                                   |
| 502      | `Index.WikiPageSyncFailed`             | 变更已回滚、未删除，可直接重试                                                 |
| 502      | `Index.WikiPageSyncUnconfirmed`        | 删除是否生效未确认，先刷新页面状态再决定是否重试                                        |
