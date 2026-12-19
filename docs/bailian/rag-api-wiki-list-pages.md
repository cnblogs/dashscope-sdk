> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询页面列表

> 分页查询知识库的 Wiki 页面，支持类型、目录与关键词过滤

<meta property="og:title" content="查询页面列表" />

## 前提 <span id="h-ragapi-wiki-list-pages-prereq" />

已完成 Endpoint 与鉴权配置，详见 [API 总览](/zh/model-studio/rag-api-overview)和[认证](/zh/model-studio/rag-api-authentication)。知识库需已开启 Wiki，开启方法见[创建知识库并导入](/zh/model-studio/rag-api-create-index)与[更新知识库](/zh/model-studio/rag-api-update-index)；Wiki 的适用范围见 [Wiki 与本体知识图谱](/zh/model-studio/rag-wiki)。

## 接口 <span id="h-ragapi-wiki-list-pages-endpoint" />

<strong>POST</strong> `/api/v1/indices/wiki/pages/list`

分页查询指定知识库的 Wiki 页面，支持按页面类型、目录与关键词过滤，并按更新时间、创建时间、标题或页面类型排序。列表不返回正文，正文用[查询页面详情](/zh/model-studio/rag-api-wiki-get-page)按 `slug` 获取。

## 请求体 <span id="h-ragapi-wiki-list-pages-req" />

| 字段            | 必填 | 类型             | 说明                                                                                                                                              | 示例值           |
| ------------- | -- | -------------- | ----------------------------------------------------------------------------------------------------------------------------------------------- | ------------- |
| `index_id`    | 是  | string         | 知识库 ID，即[创建知识库并导入](/zh/model-studio/rag-api-create-index)返回的 `data.pipelineId`。                                                                 | `x7k2m9q4zt`  |
| `page_types`  | 否  | array\<string> | 按页面类型过滤，不传或传空数组表示全部类型。<br />四类页面取值：<br />1. 摘要页 `SUMMARY`<br />2. 实体页 `ENTITY`<br />3. 概念页 `CONCEPT`<br />4. 总览页 `INDEX`<br />取值大小写敏感，重复取值会被去重。 | `["CONCEPT"]` |
| `folder_id`   | 否  | string         | 按目录过滤，只返回该目录的直属页面，不含子目录。<br />不传表示全部目录，空串表示只查根目录，两者语义不同。<br />目录 ID 从[查询 Wiki 目录列表](/zh/model-studio/rag-api-wiki-list-folders)获取。              | \`\`          |
| `query`       | 否  | string         | 关键词，对页面标题、正文与别名做不区分大小写的包含匹配，不匹配摘要。<br />与其他过滤条件为 AND 关系。<br />不传或传空白表示不过滤。<br />最长 1024 字节（UTF-8）。                                              | `检索`          |
| `sort_by`     | 否  | string         | 排序字段取值：<br />1. `UPDATED_AT` 按最后更新时间<br />2. `CREATED_AT` 按创建时间<br />3. `TITLE` 按标题<br />4. `PAGE_TYPE` 按页面类型<br />取值大小写敏感。                     | —             |
| `sort_order`  | 否  | string         | 排序方向取值：<br />1. `DESC` 降序<br />2. `ASC` 升序<br />取值大小写敏感。                                                                                        | —             |
| `page_number` | 否  | integer        | 页码。大于总页数时返回空 `rows`，不报错。默认 `1`。取值范围 1-5000。                                                                                                     | `1`           |
| `page_size`   | 否  | integer        | 每页条数。默认 `20`。取值范围 1-200。                                                                                                                        | `10`          |

## 请求示例 <span id="h-ragapi-wiki-list-pages-eg" />

关键词与类型过滤：

```bash
curl -X POST "$BASE_URL/api/v1/indices/wiki/pages/list" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "index_id": "x7k2m9q4zt",
    "query": "检索",
    "page_types": ["CONCEPT"],
    "page_number": 1,
    "page_size": 10
}'
```

只查根目录：

```bash
curl -X POST "$BASE_URL/api/v1/indices/wiki/pages/list" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "index_id": "x7k2m9q4zt",
    "folder_id": ""
}'
```

其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com`（`{workspace_id}` 为业务空间 ID），`BAILIAN_API_KEY` 为阿里云百炼 API Key。

## 响应示例 <span id="h-ragapi-wiki-list-pages-resp" />

请求成功返回 200。

关键词与类型过滤：

```json
{
  "request_id": "30dd7ee2-0157-9ee1-9024-2d26f703ffa2",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "success": true,
  "page_number": 1,
  "page_size": 10,
  "total_count": 2,
  "rows": [
    {
      "wiki_page_id": "bdc0a783-68e6-4de5-ab82-65e5c46a6706",
      "slug": "concept/rag",
      "title": "检索增强生成",
      "page_type": "CONCEPT",
      "summary": "把检索结果作为上下文交给模型生成回答。",
      "aliases": [
        "RAG"
      ],
      "folder_id": "cbb27b51-5a37-4fc9-9959-17276307a8f9",
      "category_path": [
        "技术",
        "检索"
      ],
      "version": 2,
      "created_at": 1796280848223,
      "updated_at": 1796283147876
    },
    {
      "wiki_page_id": "7c1f0a52-93d4-4c6e-8b21-0f5a2d9e4c17",
      "slug": "concept/vector-index",
      "title": "向量索引",
      "page_type": "CONCEPT",
      "summary": "以向量相似度组织文档的索引结构。",
      "aliases": [],
      "folder_id": "cbb27b51-5a37-4fc9-9959-17276307a8f9",
      "category_path": [
        "技术",
        "检索"
      ],
      "version": 1,
      "created_at": 1796280901455,
      "updated_at": 1796280901455
    }
  ]
}
```

只查根目录：

```json
{
  "request_id": "8f2c1d34-6b7a-4e5f-9c8d-1a2b3c4d5e6f",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "success": true,
  "page_number": 1,
  "page_size": 20,
  "total_count": 1,
  "rows": [
    {
      "wiki_page_id": "531537a2-f468-4429-ae85-9602967b86ad",
      "slug": "entity/hangzhou",
      "title": "杭州",
      "page_type": "ENTITY",
      "summary": "浙江省省会。",
      "aliases": [],
      "category_path": [],
      "version": 1,
      "created_at": 1796284723678,
      "updated_at": 1796284723678
    }
  ]
}
```

## 响应字段 <span id="h-ragapi-wiki-list-pages-dto" />

| 字段            | 类型             | 说明                                                                                      |
| ------------- | -------------- | --------------------------------------------------------------------------------------- |
| `request_id`  | string         | 请求唯一标识，排查问题时请提供此 ID。                                                                    |
| `code`        | string         | 响应码，成功时为 `Success`。                                                                     |
| `status_code` | integer        | 响应体中的业务状态码，不代表传输层 HTTP 状态码。                                                             |
| `success`     | boolean        | 请求是否成功，判定调用结果以此字段为准。                                                                    |
| `message`     | string         | 响应消息，成功时为 `success`。                                                                    |
| `page_number` | integer        | 当前页码。                                                                                   |
| `page_size`   | integer        | 当前每页条数。                                                                                 |
| `total_count` | integer        | 符合过滤条件的页面总数，用于计算总页数。                                                                    |
| `rows`        | array\<object> | 当前页数据，无数据时为 `[]`。列表不返回正文，正文用[查询页面详情](/zh/model-studio/rag-api-wiki-get-page)获取。元素字段见下表。 |

<strong>`rows` 子字段</strong>

| 字段              | 类型             | 说明                                                                                       |
| --------------- | -------------- | ---------------------------------------------------------------------------------------- |
| `wiki_page_id`  | string         | 页面 ID，页面的稳定标识。更新、删除与回滚页面时与 `slug` 一起回传，两者必须对应同一页面，不匹配时返回 `Index.WikiPageVersionConflict` |
| `slug`          | string         | 页面路径标识，知识库内唯一，按原样传回即可                                                                    |
| `title`         | string         | 页面标题                                                                                     |
| `page_type`     | string         | 页面类型：摘要页 `SUMMARY`、实体页 `ENTITY`、概念页 `CONCEPT`、总览页 `INDEX`                                |
| `summary`       | string         | 页面摘要                                                                                     |
| `aliases`       | array\<string> | 页面别名，无别名时为 `[]`                                                                          |
| `folder_id`     | string         | 所在目录 ID。根目录页面不返回该字段                                                                      |
| `category_path` | array\<string> | 目录名组成的层级路径，如 `["技术", "检索"]`。根目录页面为 `[]`                                                  |
| `version`       | integer        | 当前版本号，从 1 起。历史版本会被保留策略清理，版本号不保证连续                                                        |
| `created_at`    | integer        | 创建时间，毫秒级 Unix 时间戳                                                                        |
| `updated_at`    | integer        | 最后更新时间，毫秒级 Unix 时间戳                                                                      |

## 错误码 <span id="h-ragapi-wiki-list-pages-errors" />

本接口可能返回的错误码如下，通用鉴权与服务开通错误码见 [Knowledge API 错误码](/zh/model-studio/rag-api-errors)。

| HTTP 状态码 | 错误码                          | 说明                              |
| -------- | ---------------------------- | ------------------------------- |
| 400      | `Index.InvalidParameter`     | 参数缺失、非法或越界，按 `message` 定位字段     |
| 400      | `Index.IndexNotExist`        | 知识库不存在或不在当前业务空间                 |
| 400      | `Index.IndexFrozen`          | 知识库已冻结或正在解冻                     |
| 400      | `Index.WikiNotEnabled`       | 知识库未开启 Wiki                     |
| 400      | `Index.WikiFolderNotFound`   | `folder_id` 指定的目录不存在            |
| 400      | `Index.WikiResourceNotFound` | 查询的 Wiki 内容不存在，具体接口与原因见 message |
