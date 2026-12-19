> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询 Wiki 总览

> 查询 Wiki 简介与按页面类型分组的目录条目

<meta property="og:title" content="查询 Wiki 总览" />

## 前提 <span id="h-ragapi-wiki-index-prereq" />

已完成 Endpoint 与鉴权配置，详见 [API 总览](/zh/model-studio/rag-api-overview)和[认证](/zh/model-studio/rag-api-authentication)。知识库需已开启 Wiki，开启方法见[创建知识库并导入](/zh/model-studio/rag-api-create-index)与[更新知识库](/zh/model-studio/rag-api-update-index)；Wiki 的适用范围见 [Wiki 与本体知识图谱](/zh/model-studio/rag-wiki)。

## 接口 <span id="h-ragapi-wiki-index-endpoint" />

<strong>POST</strong> `/api/v1/indices/wiki/index`

适合渲染知识库的目录首屏。不传 `page_types` 时返回 `SUMMARY`、`ENTITY`、`CONCEPT` 三类分组。

各分组独立统计 `total` 并给出自己的 `next_cursor`；翻页时把目标分组的 `next_cursor` 原样传回 `cursor`，`next_cursor` 为空串表示该分组已无更多数据。条目的 `slug` 可直接用于[查询 Wiki 页面详情](/zh/model-studio/rag-api-wiki-get-page)。

## 请求体 <span id="h-ragapi-wiki-index-req" />

| 字段           | 必填 | 类型             | 说明                                                                                                                                                                           | 示例值           |
| ------------ | -- | -------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------- |
| `index_id`   | 是  | string         | 知识库 ID，即[创建知识库并导入](/zh/model-studio/rag-api-create-index)返回的 `data.pipelineId`。                                                                                              | `x7k2m9q4zt`  |
| `page_types` | 否  | array\<string> | 要返回的页面类型分组，重复取值自动去重。<br />不传或传 `[]` 时返回 `SUMMARY`、`ENTITY`、`CONCEPT` 三类分组。<br />页面类型取值：<br />1. 摘要页 `SUMMARY`<br />2. 实体页 `ENTITY`<br />3. 概念页 `CONCEPT`<br />4. 总览页 `INDEX` | `["CONCEPT"]` |
| `limit`      | 否  | integer        | 每个分组本次最多返回的条数。传 0 或负数按默认值处理。默认 `50`。最大值 200。                                                                                                                                 | `1`           |
| `cursor`     | 否  | string         | 分页游标，首屏不传或传空串。翻页时原样传回上一次响应中目标分组的 `next_cursor`，各分组按同一游标推进。                                                                                                                   | `1`           |

## 请求示例 <span id="h-ragapi-wiki-index-eg" />

默认三类分组：

```bash
curl -X POST "$BASE_URL/api/v1/indices/wiki/index" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "index_id": "x7k2m9q4zt"
}'
```

指定类型并翻页：

```bash
curl -X POST "$BASE_URL/api/v1/indices/wiki/index" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "index_id": "x7k2m9q4zt",
    "page_types": ["CONCEPT"],
    "limit": 1,
    "cursor": "1"
}'
```

其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com`（`{workspace_id}` 为业务空间 ID），`BAILIAN_API_KEY` 为阿里云百炼 API Key。

## 响应示例 <span id="h-ragapi-wiki-index-resp" />

请求成功返回 200。

默认三类分组：

```json
{
  "request_id": "1c250159-372d-9605-b6b4-7b242dc1a540",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "status": "SUCCESS",
  "success": true,
  "data": {
    "intro": "本知识库汇总了检索增强生成相关的产品文档与技术概念。",
    "version": 3,
    "groups": [
      {
        "page_type": "CONCEPT",
        "total": 2,
        "items": [
          {
            "slug": "concept/rag",
            "title": "检索增强生成",
            "summary": "把检索结果作为上下文交给模型生成回答。",
            "category_path": [
              "技术",
              "检索"
            ]
          },
          {
            "slug": "concept/vector-index",
            "title": "向量索引",
            "summary": "用向量相似度召回相关内容。",
            "category_path": [
              "技术",
              "检索"
            ]
          }
        ],
        "next_cursor": ""
      },
      {
        "page_type": "ENTITY",
        "total": 1,
        "items": [
          {
            "slug": "entity/hangzhou",
            "title": "杭州",
            "summary": "浙江省省会。",
            "category_path": []
          }
        ],
        "next_cursor": ""
      }
    ]
  }
}
```

指定类型并翻页：

```json
{
  "request_id": "6d4e8f2a-1b3c-4d5e-8f9a-0b1c2d3e4f5a",
  "status_code": 200,
  "code": "Success",
  "message": "success",
  "status": "SUCCESS",
  "success": true,
  "data": {
    "intro": "本知识库汇总了检索增强生成相关的产品文档与技术概念。",
    "version": 3,
    "groups": [
      {
        "page_type": "CONCEPT",
        "total": 120,
        "items": [
          {
            "slug": "concept/rerank",
            "title": "重排序",
            "summary": "对召回结果重新打分排序。",
            "category_path": [
              "技术",
              "检索"
            ]
          }
        ],
        "next_cursor": "2"
      }
    ]
  }
}
```

## 响应字段 <span id="h-ragapi-wiki-index-dto" />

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

| 字段        | 类型             | 说明                                |
| --------- | -------------- | --------------------------------- |
| `intro`   | string         | Wiki 总览的简介文本，尚未生成总览页时为空串          |
| `version` | integer        | 总览页的当前版本号，不是各目录条目的版本号。尚未生成总览页时为 0 |
| `groups`  | array\<object> | 按页面类型分组的目录，无分组时为 `[]`。元素字段见下表。    |

<strong>`data.groups[]` 元素</strong>

| 字段            | 类型             | 说明                                                              |
| ------------- | -------------- | --------------------------------------------------------------- |
| `page_type`   | string         | 该分组对应的页面类型：摘要页 `SUMMARY`、实体页 `ENTITY`、概念页 `CONCEPT`、总览页 `INDEX` |
| `total`       | integer        | 该类型的页面总数，不是本次 `items` 的条数                                       |
| `items`       | array\<object> | 当前分页窗口内的目录条目，无数据时为 `[]`。元素字段见下表。                                |
| `next_cursor` | string         | 该分组下一页的游标，为空串表示该分组已无更多数据                                        |

<strong>`data.groups[].items[]` 元素</strong>

| 字段              | 类型             | 说明                                                                |
| --------------- | -------------- | ----------------------------------------------------------------- |
| `slug`          | string         | 页面的路径标识，可用于[查询 Wiki 页面详情](/zh/model-studio/rag-api-wiki-get-page) |
| `title`         | string         | 页面标题                                                              |
| `summary`       | string         | 页面摘要，无摘要时为空串                                                      |
| `category_path` | array\<string> | 目录名组成的层级路径，根目录页面为 `[]`                                            |

## 错误码 <span id="h-ragapi-wiki-index-errors" />

本接口可能返回的错误码如下，通用鉴权与服务开通错误码见 [Knowledge API 错误码](/zh/model-studio/rag-api-errors)。

| HTTP 状态码 | 错误码                          | 说明                              |
| -------- | ---------------------------- | ------------------------------- |
| 400      | `Index.InvalidParameter`     | 参数缺失、非法或越界，按 `message` 定位字段     |
| 400      | `Index.IndexNotExist`        | 知识库不存在或不在当前业务空间                 |
| 400      | `Index.IndexFrozen`          | 知识库已冻结或正在解冻                     |
| 400      | `Index.WikiNotEnabled`       | 知识库未开启 Wiki                     |
| 400      | `Index.WikiResourceNotFound` | 查询的 Wiki 内容不存在，具体接口与原因见 message |
