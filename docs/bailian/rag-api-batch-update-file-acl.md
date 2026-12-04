> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 批量更新文件 ACL

> 批量覆盖或追加文件数据集内文件的 ACL 身份标签。仅处理手动上传和 OSS 文件。

<meta property="og:title" content="批量更新文件 ACL" />

## 前提 <span id="h-ragapi-batch-update-file-acl-prereq" />

已获取阿里云百炼 API Key（[控制台 API Key 页面](https://bailian.console.aliyun.com/?tab=model#/api-key)）并完成鉴权配置，详见 [Knowledge（原RAG） API 概览](/zh/model-studio/rag-api-overview)与[鉴权](/zh/model-studio/rag-api-authentication)。数据导入接口与其他 Knowledge API（原RAG API） 使用相同的 Base URL 与鉴权方式，路径前缀为 `/api/v1/connector/dash/`。

当前工作空间须支持 ACL，且目标 FILE 数据集已开启 ACL。

## 接口 <span id="h-ragapi-batch-update-file-acl-endpoint" />

<strong>POST</strong> `/api/v1/connector/dash/batchUpdateFileAcl`

批量覆盖或追加文件数据集内文件的 ACL 身份标签。只处理手动上传和 OSS 文件；只读来源直接跳过，结果中没有对应项。

## 请求体 <span id="h-ragapi-batch-update-file-acl-req" />

| 字段            | 必填 | 类型             | 说明                                                                                                                                                                                 |
| ------------- | -- | -------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `connectorId` | 是  | string         | 目标文件数据集 ID。                                                                                                                                                                        |
| `codeList`    | 是  | array\<string> | 传 1 至 100 个非空文件编码，取文件列表或详情中的 `fileId`。重复编码只处理一次。                                                                                                                                   |
| `updateMode`  | 否  | string         | 默认 `REPLACE`，用本次标签覆盖原权限。`APPEND` 按文件追加标签并去重。取值区分大小写。                                                                                                                               |
| `aclScope`    | 是  | array\<string> | 须提供字段，显式 `null` 按 `[]` 处理。`REPLACE` 传 `[]` 清空，`APPEND` 传 `[]` 保留原值。追加后超过 2000 个标签的文件返回单项失败。标签格式见[查询文件详情](/zh/model-studio/rag-api-describe-file#h-ragapi-describe-file-acl-scope)。 |

## 请求示例 <span id="h-ragapi-batch-update-file-acl-eg" />

```bash expandable
curl -X POST "$BASE_URL/api/v1/connector/dash/batchUpdateFileAcl" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "connectorId": "conn_abc123",
    "codeList": ["file_abc123", "file_def456"],
    "updateMode": "REPLACE",
    "aclScope": ["u:bailian:10086", "d:bailian:4521"]
  }'
```

其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com`（`{workspace_id}` 为业务空间 ID），`BAILIAN_API_KEY` 为阿里云百炼 API Key。

## 响应示例 <span id="h-ragapi-batch-update-file-acl-resp" />

成功返回 200。

```json expandable
{
  "code": "Success",
  "status_code": 200,
  "data": {
    "results": [
      {"fileId": "file_abc123", "success": true},
      {"fileId": "file_def456", "success": true}
    ]
  },
  "requestId": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx"
}
```

### 响应字段 <span id="h-ragapi-batch-update-file-acl-dto" />

| 字段          | 类型      | 说明                                                                                                                                                                                                                                                                                               |
| ----------- | ------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `code`      | string  | 响应码，成功时为 `Success`。整批请求校验失败时返回业务错误码。                                                                                                                                                                                                                                                             |
| `message`   | string  | 错误或提示信息，成功时为空字符串。整批请求校验失败时说明原因。                                                                                                                                                                                                                                                                  |
| `requestId` | string  | 请求唯一标识，排查问题时请提供此 ID。                                                                                                                                                                                                                                                                             |
| `data`      | object  | 逐文件处理结果。子字段 `results`（array\<object>，请求通过校验后返回逐文件结果。只读来源直接跳过，结果中没有对应项；全部跳过时返回 `[]`。元素为对象，字段：`fileId`（string，对应 `codeList` 中的文件编码）、`success`（boolean，`true` 表示该文件处理成功。文件不存在、已删除或属于其他数据集时，该项返回 `false`，其他文件继续处理）、`errorCode`（string，单个文件失败时返回该文件的业务错误码）、`errorMessage`（string，单个文件失败时返回该文件的失败原因））。 |
| `status`    | integer | 业务状态码。成功为 `200`，参数错误等失败场景为 `400`。注意失败时 HTTP 状态码仍为 200，需根据本字段与 `code` 判断结果。                                                                                                                                                                                                                       |

## 错误码 <span id="h-ragapi-batch-update-file-acl-err" />

| HTTP 状态码 | 错误码 `code`         | 说明                                                           |
| -------- | ------------------ | ------------------------------------------------------------ |
| 400      | `InvalidParameter` | 请求参数无效。`message` 示例：`Required parameter missing or invalid.` |
| 401      | `InvalidApiKey`    | 鉴权失败，API Key 无效或缺失。`message` 示例：`Invalid API-key provided.`  |

业务失败时 HTTP 状态码仍为 200，需根据响应体中的 `status` 与 `code` 判断结果。整批请求校验失败时，读取外层 `code` 和 `message`；单个文件失败时，读取 `data.results[]` 中对应项的 `errorCode` 和 `errorMessage`。
