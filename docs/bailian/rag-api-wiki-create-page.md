> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 新建页面

> 在知识库中新建一个 Wiki 页面

<meta property="og:title" content="新建页面" />

## 前提 <span id="h-ragapi-wiki-create-page-prereq" />

已完成 Endpoint 与鉴权配置，详见 [API 总览](/zh/model-studio/rag-api-overview)和[认证](/zh/model-studio/rag-api-authentication)。知识库需已开启 Wiki，开启方法见[创建知识库并导入](/zh/model-studio/rag-api-create-index)与[更新知识库](/zh/model-studio/rag-api-update-index)；Wiki 的适用范围见 [Wiki 与本体知识图谱](/zh/model-studio/rag-wiki)。

## 接口 <span id="h-ragapi-wiki-create-page-endpoint" />

<strong>POST</strong> `/api/v1/indices/wiki/pages/create`

成功返回新建后的完整页面，版本号为 1。可手动新建的只有概念页与实体页，摘要页与总览页由生成产出。

页面创建后立即参与 Wiki 检索。修改已有页面用[更新页面](/zh/model-studio/rag-api-wiki-update-page)。

## 请求体 <span id="h-ragapi-wiki-create-page-req" />

| 字段          | 必填 | 类型     | 说明                                                                                                                              | 示例值                                                          |
| ----------- | -- | ------ | ------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------ |
| `index_id`  | 是  | string | 知识库 ID，即[创建知识库并导入](/zh/model-studio/rag-api-create-index)返回的 `data.pipelineId`。                                                 | `x7k2m9q4zt`                                                 |
| `slug`      | 是  | string | 页面路径标识，知识库内唯一，创建后不可修改。<br />只允许字母、数字与连字符，可用单个 `/` 分段，`/` 不能出现在首尾、也不能连续。<br />区分大小写，建议全小写：正文链接中的目标会归一为小写。<br />最长 255 字节（UTF-8）。 | `concept/rerank`                                             |
| `title`     | 是  | string | 页面标题，不能为空白。最长 512 字节（UTF-8）。                                                                                                    | `重排序`                                                        |
| `page_type` | 是  | string | 页面类型取值：<br />1. 概念页 `CONCEPT`<br />2. 实体页 `ENTITY`，取值大小写敏感<br />摘要页与总览页由生成产出，不接受手动新建。                                           | `CONCEPT`                                                    |
| `content`   | 否  | string | 页面正文，Markdown 格式，不传即无正文。<br />用 `[[slug]]` 或 `[[slug\                                                                           | 显示文字]]` 指向其他页面，这些链接构成页面链接关系。<br />最长 50000 字符。               | `# 重排序\n\n先召回候选，再用重排序模型对候选打分排序，取分数最高的若干条交给 [[concept/rag\ | …` |
| `summary`   | 否  | string | 页面摘要，不传即无摘要。最长 2000 字符。                                                                                                         | `对召回结果按相关性重新排序。`                                             |
| `folder_id` | 否  | string | 所属目录 ID，取自[查询 Wiki 目录列表](/zh/model-studio/rag-api-wiki-list-folders)。不传或传空串落在根目录。                                               | `cbb27b51-5a37-4fc9-9959-17276307a8f9`                       |

## 请求示例 <span id="h-ragapi-wiki-create-page-eg" />

新建概念页：

```bash
curl -X POST "$BASE_URL/api/v1/indices/wiki/pages/create" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "index_id": "x7k2m9q4zt",
    "slug": "concept/rerank",
    "title": "重排序",
    "page_type": "CONCEPT",
    "summary": "对召回结果按相关性重新排序。",
    "content": "# 重排序\n\n先召回候选，再用重排序模型对候选打分排序，取分数最高的若干条交给 [[concept/rag|检索增强生成]]。",
    "folder_id": "cbb27b51-5a37-4fc9-9959-17276307a8f9"
}'
```

在根目录新建实体页：

```bash
curl -X POST "$BASE_URL/api/v1/indices/wiki/pages/create" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "index_id": "x7k2m9q4zt",
    "slug": "entity/hangzhou",
    "title": "杭州",
    "page_type": "ENTITY",
    "content": "杭州是浙江省省会。"
}'
```

其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com`（`{workspace_id}` 为业务空间 ID），`BAILIAN_API_KEY` 为阿里云百炼 API Key。

## 响应示例 <span id="h-ragapi-wiki-create-page-resp" />

请求成功返回 200。

新建概念页：

```json
{
  "request_id": "5b0d81f3-27a9-94c6-8e13-0f7b4a2d6951",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "status": "SUCCESS",
  "success": true,
  "data": {
    "wiki_page_id": "9a4c1e70-52b8-4d3f-9e61-7c05a2b8d413",
    "slug": "concept/rerank",
    "parent_slug": "",
    "title": "重排序",
    "page_type": "CONCEPT",
    "summary": "对召回结果按相关性重新排序。",
    "aliases": [],
    "content": "# 重排序\n\n先召回候选，再用重排序模型对候选打分排序，取分数最高的若干条交给 [[concept/rag|检索增强生成]]。",
    "folder_id": "cbb27b51-5a37-4fc9-9959-17276307a8f9",
    "category_path": [
      "技术",
      "检索"
    ],
    "out_links": [
      "concept/rag"
    ],
    "in_links": [],
    "version": 1,
    "updated_at": 1796283147876
  }
}
```

在根目录新建实体页：

```json
{
  "request_id": "2c6f90b4-83d1-95a7-b0e4-1d8c5f3a7602",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "status": "SUCCESS",
  "success": true,
  "data": {
    "wiki_page_id": "4e8b03d7-91c5-4a62-8f70-3b9d16e0c582",
    "slug": "entity/hangzhou",
    "parent_slug": "",
    "title": "杭州",
    "page_type": "ENTITY",
    "summary": "",
    "aliases": [],
    "content": "杭州是浙江省省会。",
    "folder_id": "",
    "category_path": [],
    "out_links": [],
    "in_links": [],
    "version": 1,
    "updated_at": 1796284723678
  }
}
```

## 响应字段 <span id="h-ragapi-wiki-create-page-dto" />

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

## 错误码 <span id="h-ragapi-wiki-create-page-errors" />

本接口可能返回的错误码如下，通用鉴权与服务开通错误码见 [Knowledge API 错误码](/zh/model-studio/rag-api-errors)。

| HTTP 状态码 | 错误码                              | 说明                                                          |
| -------- | -------------------------------- | ----------------------------------------------------------- |
| 400      | `Index.InvalidParameter`         | 参数缺失、`slug` 格式非法、`page_type` 不在可新建取值内或长度越界，按 `message` 定位字段 |
| 400      | `Index.IndexNotExist`            | 知识库不存在或不在当前业务空间                                             |
| 400      | `Index.IndexFrozen`              | 知识库已冻结或正在解冻                                                 |
| 400      | `Index.WikiNotEnabled`           | 知识库未开启 Wiki                                                 |
| 400      | `Index.WikiPageAlreadyExist`     | `slug` 已被占用，换一个 `slug` 或改为更新已有页面                            |
| 400      | `Index.WikiFolderNotFound`       | `folder_id` 对应的目录不存在                                        |
| 409      | `Index.WikiGenerationInProgress` | 知识库正在生成 Wiki，生成完成后再编辑页面                                     |
| 409      | `Index.WikiPageConflictUnknown`  | 其他写入冲突，`message` 给出具体原因                                     |
| 408      | `Index.WikiOperationTimeout`     | 操作超时、结果未确认，先刷新页面状态再决定是否重试                                   |
| 408      | `Index.WikiPageWriteTimeout`     | 等待写入结果超时、结果未确认，先刷新页面状态再决定是否重试                               |
| 502      | `Index.WikiPageSyncFailed`       | 变更已回滚、未保存，可直接重试                                             |
| 502      | `Index.WikiPageSyncUnconfirmed`  | 变更是否生效未确认，先刷新页面状态再决定是否重试                                    |
