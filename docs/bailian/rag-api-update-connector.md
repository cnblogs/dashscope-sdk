> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新数据集 ACL

> 开启或关闭文件数据集的 ACL 权限。关闭成功后清空数据集内文件的当前权限。

<meta property="og:title" content="更新数据集 ACL" />

## 前提 <span id="h-ragapi-update-connector-prereq" />

已获取阿里云百炼 API Key（[控制台 API Key 页面](https://bailian.console.aliyun.com/?tab=model#/api-key)）并完成鉴权配置，详见 [Knowledge（原RAG） API 概览](/zh/model-studio/rag-api-overview)与[鉴权](/zh/model-studio/rag-api-authentication)。数据导入接口与其他 Knowledge API（原RAG API） 使用相同的 Base URL 与鉴权方式，路径前缀为 `/api/v1/connector/dash/`。

## 接口 <span id="h-ragapi-update-connector-endpoint" />

<strong>POST</strong> `/api/v1/connector/dash/updateConnector`

<Note>
  `aclEnabled` 传 `false` 时，服务端会查询知识库引用情况；关闭成功后清空数据集内文件的当前权限。
</Note>

## 请求体 <span id="h-ragapi-update-connector-req" />

| 字段            | 必填 | 类型      | 说明                                                     | 示例值           |
| ------------- | -- | ------- | ------------------------------------------------------ | ------------- |
| `connectorId` | 是  | string  | 当前工作空间内目标 FILE 数据集的 ID。                                | `conn_abc123` |
| `aclEnabled`  | 是  | boolean | `true` 开启；`false` 关闭，服务端会查询知识库引用情况。关闭成功后清空数据集内文件的当前权限。 | `true`        |

## 请求示例 <span id="h-ragapi-update-connector-eg" />

```bash
curl -X POST "$BASE_URL/api/v1/connector/dash/updateConnector" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "connectorId": "conn_abc123",
    "aclEnabled": true
  }'
```

其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com`（`{workspace_id}` 为业务空间 ID），`BAILIAN_API_KEY` 为阿里云百炼 API Key。

## 响应示例 <span id="h-ragapi-update-connector-resp" />

成功返回 200。

```json
{
  "code": "Success",
  "status_code": 200,
  "data": {
    "connectorId": "conn_abc123"
  },
  "requestId": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx"
}
```

### 响应字段 <span id="h-ragapi-update-connector-dto" />

| 字段          | 类型      | 说明                                                                         |
| ----------- | ------- | -------------------------------------------------------------------------- |
| `code`      | string  | 响应码，成功时为 `Success`。失败时返回业务错误码。                                             |
| `message`   | string  | 错误或提示信息，成功时为空字符串。失败时说明原因。                                                  |
| `requestId` | string  | 请求唯一标识，排查问题时请提供此 ID。                                                       |
| `data`      | object  | 更新结果。子字段见下表。                                                               |
| `status`    | integer | 业务状态码。成功为 `200`，参数错误等失败场景为 `400`。注意失败时 HTTP 状态码仍为 200，需根据本字段与 `code` 判断结果。 |

<strong>`data` 子字段</strong>

| 字段            | 类型     | 说明               |
| ------------- | ------ | ---------------- |
| `connectorId` | string | 成功时返回本次更新的数据集 ID |

## 错误码 <span id="h-ragapi-update-connector-err" />

| HTTP 状态码 | 错误码 `code`         | 说明                                                           |
| -------- | ------------------ | ------------------------------------------------------------ |
| 400      | `InvalidParameter` | 请求参数无效。`message` 示例：`Required parameter missing or invalid.` |
| 401      | `InvalidApiKey`    | 鉴权失败，API Key 无效或缺失。`message` 示例：`Invalid API-key provided.`  |

业务失败时 HTTP 状态码仍为 200，需根据响应体中的 `status` 与 `code` 判断结果。

开启 ACL 失败时，`message` 可能为 `当前工作空间没有符合条件的企业级知识库，无法开启 ACL` 或 `暂时无法查询开启资格，请稍后重试`。关闭 ACL 失败时，`message` 可能为 `数据集已被知识库引用，无法关闭 ACL` 或 `暂时无法查询知识库引用，请稍后重试`。
