> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询链接图谱

> 查询 Wiki 页面之间的链接关系与图谱规模

<meta property="og:title" content="查询链接图谱" />

## 前提 <span id="h-ragapi-wiki-graph-prereq" />

已完成 Endpoint 与鉴权配置，详见 [API 总览](/zh/model-studio/rag-api-overview)和[认证](/zh/model-studio/rag-api-authentication)。知识库需已开启 Wiki，开启方法见[创建知识库并导入](/zh/model-studio/rag-api-create-index)与[更新知识库](/zh/model-studio/rag-api-update-index)；Wiki 的适用范围见 [Wiki 与本体知识图谱](/zh/model-studio/rag-wiki)。

## 接口 <span id="h-ragapi-wiki-graph-endpoint" />

<strong>POST</strong> `/api/v1/indices/wiki/graph`

返回节点、有向连边与规模统计。`OVERVIEW` 模式返回全库概览，`CENTERED` 模式只返回 `center_slug` 周边指定层数内的页面。

节点数达到 `limit` 时图谱会被截断，`meta.truncated` 为 `true`；需要完整子图时调大 `limit` 或改用 `CENTERED` 模式缩小范围。节点的 `slug` 可直接用于[查询 Wiki 页面详情](/zh/model-studio/rag-api-wiki-get-page)。

## 请求体 <span id="h-ragapi-wiki-graph-req" />

| 字段            | 必填 | 类型             | 说明                                                                                                                                      | 示例值           |
| ------------- | -- | -------------- | --------------------------------------------------------------------------------------------------------------------------------------- | ------------- |
| `index_id`    | 是  | string         | 知识库 ID，即[创建知识库并导入](/zh/model-studio/rag-api-create-index)返回的 `data.pipelineId`。                                                         | `x7k2m9q4zt`  |
| `mode`        | 否  | string         | 图谱模式。`OVERVIEW` 返回全库概览，`CENTERED` 只返回 `center_slug` 周边指定层数内的页面。                                                                         | `CENTERED`    |
| `center_slug` | 否  | string         | 中心页面的路径标识，`mode` 为 `CENTERED` 时必填，其他模式忽略该字段。最长 255 字节（UTF-8）。                                                                           | `concept/rag` |
| `depth`       | 否  | integer        | 从中心页面向外扩展的层数，仅 `CENTERED` 模式生效。其他模式下取值同样校验，越界会报错。默认 `1`。取值范围 1-3。                                                                       | `2`           |
| `page_types`  | 否  | array\<string> | 只保留这些类型的节点，不传或传 `[]` 表示全部类型，重复取值自动去重。<br />页面类型取值：<br />1. 摘要页 `SUMMARY`<br />2. 实体页 `ENTITY`<br />3. 概念页 `CONCEPT`<br />4. 总览页 `INDEX` | —             |
| `limit`       | 否  | integer        | 返回节点数上限。达到上限时图谱被截断，`meta.truncated` 为 `true`。默认 `500`。取值范围 1-2000。                                                                      | `200`         |

## 请求示例 <span id="h-ragapi-wiki-graph-eg" />

全库概览：

```bash
curl -X POST "$BASE_URL/api/v1/indices/wiki/graph" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "index_id": "x7k2m9q4zt"
}'
```

以页面为中心展开两层：

```bash
curl -X POST "$BASE_URL/api/v1/indices/wiki/graph" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "index_id": "x7k2m9q4zt",
    "mode": "CENTERED",
    "center_slug": "concept/rag",
    "depth": 2,
    "limit": 200
}'
```

其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com`（`{workspace_id}` 为业务空间 ID），`BAILIAN_API_KEY` 为阿里云百炼 API Key。

## 响应示例 <span id="h-ragapi-wiki-graph-resp" />

请求成功返回 200。

全库概览：

```json
{
  "request_id": "1c250159-372d-9605-b6b4-7b242dc1a540",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "status": "SUCCESS",
  "success": true,
  "data": {
    "nodes": [
      {
        "slug": "concept/rag",
        "title": "检索增强生成",
        "page_type": "CONCEPT",
        "link_count": 5
      },
      {
        "slug": "concept/vector-index",
        "title": "向量索引",
        "page_type": "CONCEPT",
        "link_count": 3
      }
    ],
    "edges": [
      {
        "source": "concept/rag",
        "target": "concept/vector-index"
      }
    ],
    "meta": {
      "total": 2,
      "returned": 2,
      "truncated": false
    }
  }
}
```

以页面为中心展开两层：

```json
{
  "request_id": "6d4e8f2a-1b3c-4d5e-8f9a-0b1c2d3e4f5a",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "status": "SUCCESS",
  "success": true,
  "data": {
    "nodes": [
      {
        "slug": "concept/rag",
        "title": "检索增强生成",
        "page_type": "CONCEPT",
        "link_count": 5
      },
      {
        "slug": "entity/hangzhou",
        "title": "杭州",
        "page_type": "ENTITY",
        "link_count": 1
      }
    ],
    "edges": [
      {
        "source": "concept/rag",
        "target": "entity/hangzhou"
      }
    ],
    "meta": {
      "total": 24,
      "returned": 2,
      "truncated": true
    }
  }
}
```

## 响应字段 <span id="h-ragapi-wiki-graph-dto" />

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

| 字段      | 类型             | 说明                                                                     |
| ------- | -------------- | ---------------------------------------------------------------------- |
| `nodes` | array\<object> | 图谱节点，无节点时为 `[]`。元素字段见下表。                                               |
| `edges` | array\<object> | 图谱连边，方向为 `source` 链向 `target`。只返回两端都在 `nodes` 中的连边，无连边时为 `[]`。元素字段见下表。 |
| `meta`  | object         | 子字段见下表。                                                                |

<strong>`data.nodes[]` 元素</strong>

| 字段           | 类型      | 说明                                                                |
| ------------ | ------- | ----------------------------------------------------------------- |
| `slug`       | string  | 页面的路径标识，可用于[查询 Wiki 页面详情](/zh/model-studio/rag-api-wiki-get-page) |
| `title`      | string  | 页面标题                                                              |
| `page_type`  | string  | 页面类型：摘要页 `SUMMARY`、实体页 `ENTITY`、概念页 `CONCEPT`、总览页 `INDEX`         |
| `link_count` | integer | 该页面链入与链出数之和，可能大于本次返回的连边数                                          |

<strong>`data.edges[]` 元素</strong>

| 字段       | 类型     | 说明         |
| -------- | ------ | ---------- |
| `source` | string | 链出页面的路径标识  |
| `target` | string | 被链入页面的路径标识 |

<strong>`data.meta` 子字段</strong>

| 字段          | 类型      | 说明                                                       |
| ----------- | ------- | -------------------------------------------------------- |
| `total`     | integer | 知识库中符合 `page_types` 筛选的页面总数，不是本次子图的节点数                   |
| `returned`  | integer | 本次实际返回的节点数                                               |
| `truncated` | boolean | 为 `true` 表示本次返回未覆盖完整图谱，可调大 `limit` 或改用 `CENTERED` 模式缩小范围 |

## 错误码 <span id="h-ragapi-wiki-graph-errors" />

本接口可能返回的错误码如下，通用鉴权与服务开通错误码见 [Knowledge API 错误码](/zh/model-studio/rag-api-errors)。

| HTTP 状态码 | 错误码                          | 说明                              |
| -------- | ---------------------------- | ------------------------------- |
| 400      | `Index.InvalidParameter`     | 参数缺失、非法或越界，按 `message` 定位字段     |
| 400      | `Index.IndexNotExist`        | 知识库不存在或不在当前业务空间                 |
| 400      | `Index.IndexFrozen`          | 知识库已冻结或正在解冻                     |
| 400      | `Index.WikiNotEnabled`       | 知识库未开启 Wiki                     |
| 400      | `Index.WikiPageNotFound`     | `center_slug` 对应的页面不存在          |
| 400      | `Index.WikiResourceNotFound` | 查询的 Wiki 内容不存在，具体接口与原因见 message |
