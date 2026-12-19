> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 取消生成

> 中断知识库当前正在进行的 Wiki 生成

<meta property="og:title" content="取消生成" />

## 前提 <span id="h-ragapi-wiki-cancel-prereq" />

已完成 Endpoint 与鉴权配置，详见 [API 总览](/zh/model-studio/rag-api-overview)和[认证](/zh/model-studio/rag-api-authentication)。知识库需已开启 Wiki，开启方法见[创建知识库并导入](/zh/model-studio/rag-api-create-index)与[更新知识库](/zh/model-studio/rag-api-update-index)；Wiki 的适用范围见 [Wiki 与本体知识图谱](/zh/model-studio/rag-wiki)。

## 接口 <span id="h-ragapi-wiki-cancel-endpoint" />

<strong>POST</strong> `/api/v1/indices/wiki/cancel`

把生成中的文档从本轮撤下。已生成成功的页面原样保留，本接口不改变知识库的 Wiki 开启状态。

返回只代表已受理：撤销是异步过程，期间文档处于取消中，最终落回待提交、生成成功或生成失败，用[查询生成进度](/zh/model-studio/rag-api-wiki-progress)观察。

重复调用同样返回受理，不会重复撤销同一篇文档。取消尚未结束时，[按文档状态提交 Wiki 生成](/zh/model-studio/rag-api-wiki-submit)与[指定文档提交 Wiki 生成](/zh/model-studio/rag-api-wiki-submit-documents)会返回 `Index.WikiCancelInProgress`。

## 请求体 <span id="h-ragapi-wiki-cancel-req" />

| 字段         | 必填 | 类型     | 说明                                                                                               | 示例值          |
| ---------- | -- | ------ | ------------------------------------------------------------------------------------------------ | ------------ |
| `index_id` | 是  | string | 知识库 ID，即[创建知识库并导入](/zh/model-studio/rag-api-create-index)返回的 `data.pipelineId`。取消范围为该知识库当前这一轮生成。 | `x7k2m9q4zt` |

## 请求示例 <span id="h-ragapi-wiki-cancel-eg" />

```bash
curl -X POST "$BASE_URL/api/v1/indices/wiki/cancel" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "index_id": "x7k2m9q4zt"
}'
```

其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com`（`{workspace_id}` 为业务空间 ID），`BAILIAN_API_KEY` 为阿里云百炼 API Key。

## 响应示例 <span id="h-ragapi-wiki-cancel-resp" />

请求成功返回 200。

取消已受理：

```json
{
  "request_id": "3e9a70c2-58d1-94b6-a2f7-0c5b8d3e1647",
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

## 响应字段 <span id="h-ragapi-wiki-cancel-dto" />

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

| 字段         | 类型      | 说明                                                                                       |
| ---------- | ------- | ---------------------------------------------------------------------------------------- |
| `accepted` | boolean | 取消是否已受理，成功时为 `true`。不返回撤销条数，每篇文档的最终状态用[查询生成进度](/zh/model-studio/rag-api-wiki-progress)查看 |

## 错误码 <span id="h-ragapi-wiki-cancel-errors" />

本接口可能返回的错误码如下，通用鉴权与服务开通错误码见 [Knowledge API 错误码](/zh/model-studio/rag-api-errors)。

| HTTP 状态码 | 错误码                            | 说明                |
| -------- | ------------------------------ | ----------------- |
| 400      | `Index.InvalidParameter`       | `index_id` 缺失或为空白 |
| 400      | `Index.IndexNotExist`          | 知识库不存在或不在当前业务空间   |
| 400      | `Index.WikiPreconditionNotMet` | 知识库刚创建、尚未就绪，稍后重试  |
| 400      | `Index.WikiNotEnabled`         | 知识库未开启 Wiki       |
