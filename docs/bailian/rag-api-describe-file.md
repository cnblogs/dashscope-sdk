> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询文件详情

> 查询指定文件的详细信息，包括文件大小、MD5、标签、创建和更新时间等。

<meta property="og:title" content="查询文件详情" />

## 前提 <span id="h-ragapi-describe-file-prereq" />

已获取阿里云百炼 API Key（[控制台 API Key 页面](https://bailian.console.aliyun.com/?tab=model#/api-key)）并完成鉴权配置，详见 [Knowledge（原RAG） API 概览](/zh/model-studio/rag-api-overview)与[鉴权](/zh/model-studio/rag-api-authentication)。数据导入接口与其他 Knowledge API（原RAG API） 使用相同的 Base URL 与鉴权方式，路径前缀为 `/api/v1/connector/dash/`。

## 接口 <span id="h-ragapi-describe-file-endpoint" />

<strong>POST</strong> `/api/v1/connector/dash/describeFile`

查询指定文件的详细信息，包括文件大小、MD5、标签、创建和更新时间等。

## 请求体 <span id="h-ragapi-describe-file-req" />

| 字段       | 必填 | 类型     | 说明                      |
| -------- | -- | ------ | ----------------------- |
| `fileId` | 是  | string | 文件 ID，通过 `listFile` 获取。 |

## 请求示例 <span id="h-ragapi-describe-file-eg" />

```bash
curl -X POST "$BASE_URL/api/v1/connector/dash/describeFile" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "fileId": "file_abc123"
  }'
```

其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com`（`{workspace_id}` 为业务空间 ID），`BAILIAN_API_KEY` 为阿里云百炼 API Key。

## 响应示例 <span id="h-ragapi-describe-file-resp" />

成功返回 200。

```json
{
  "code": "Success",
  "message": "",
  "messageUnmodified": false,
  "requestId": "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
  "data": {
    "fileId": "file_xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx_xxxxxx",
    "status": "PARSE_SUCCESS",
    "fileName": "a.md",
    "fileType": "md",
    "parser": "DOCMIND_DIGITAL",
    "sizeBytes": 21,
    "uploadTime": "2026-04-01 16:03:45",
    "category": "cate_xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx_xxxxxx",
    "tags": ["产品", "指南"],
    "aclEnabled": true,
    "aclStatus": "EXPLICIT",
    "sourcePlatform": "FEISHU",
    "aclScope": ["u:feishu:on_9f2c"],
    "aclSyncTime": "2026-11-30T08:00:00Z"
  },
  "status": 200
}
```

### 响应字段 <span id="h-ragapi-describe-file-dto" />

| 字段          | 类型      | 说明                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  |
| ----------- | ------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `code`      | string  | 响应码，成功时为 `Success`。                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
| `message`   | string  | 错误或提示信息，成功时为空字符串。                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| `requestId` | string  | 请求唯一标识，排查问题时请提供此 ID。                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| `data`      | object  | 文件详情。子字段 `fileId`（string，文件 ID）、`fileName`（string，文件名）、`fileType`（string，文件类型，如 pdf、md、docx）、`category`（string，所属类目 ID）、`status`（string，文件状态。枚举：`INIT`、`PARSING`、`PARSE_SUCCESS`、`FAIL`）、`sizeBytes`（integer，文件大小（字节），最小为 1）、`parser`（string，解析方式，如 DASHSCOPE\_DOCMIND）、`uploadTime`（string，上传时间）、`tags`（array\<string>，文件标签列表）、`aclEnabled`（boolean，文件所属数据集是否已开启 ACL）、`aclStatus`（string，当前文件的权限状态，大写枚举见下文）、`sourcePlatform`（string，权限来源，取值见下文）、`aclScope`（array\<string>，文件当前的身份标签。历史文件尚无权限记录或手动清空后返回 `[]`；显式设为公开时返回 `["s:public"]`。源端标签可包含 `feishu`、`dtalk` 或 `sharepoint`）、`aclSyncTime`（string，有权限同步记录时返回最近同步时间，使用 ISO 8601 UTC 格式，例如 `2026-11-30T08:00:00Z`）。 |
| `status`    | integer | 业务状态码。成功为 `200`，参数错误等失败场景为 `400`。注意失败时 HTTP 状态码仍为 200，需根据本字段与 `code` 判断结果。                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          |

## ACL 字段取值 <span id="h-ragapi-describe-file-acl" />

### 身份标签（aclScope） <span id="h-ragapi-describe-file-acl-scope" />

手动设置标签时，用户、部门和群组均使用 `bailian` 来源。每次最多 2000 个标签，每个标签最长 512 个字符。主体 ID 不能含空白或冒号。

| 示例                   | 含义                    |
| -------------------- | --------------------- |
| `u:bailian:10086`    | 允许指定用户读取。             |
| `d:bailian:4521`     | 允许指定部门读取。             |
| `g:bailian:group123` | 允许指定群组读取。             |
| `s:public`           | 显式公开。                 |
| `[]`                 | 空标签。导入或覆盖后，文件详情显示空数组。 |

### 权限状态（aclStatus） <span id="h-ragapi-describe-file-acl-status" />

| 取值              | 含义                |
| --------------- | ----------------- |
| `UNSET`         | 尚未设置权限，或已清空标签。    |
| `EXPLICIT`      | 已设置权限，具体标签见文件详情。  |
| `FAILED`        | 源端权限读取或解析失败。      |
| `OVERFLOW`      | 标签数量或长度超限。        |
| `UNSUPPORTED`   | 采集结果无法转换为支持的权限标签。 |
| `NOT_SUPPORTED` | 语雀文件不支持 ACL。      |

### 权限来源（sourcePlatform） <span id="h-ragapi-describe-file-acl-source" />

| 取值                                       | 来源                    | 可批量编辑 |
| ---------------------------------------- | --------------------- | ----- |
| `LOCAL`、`OSS`                            | 手动上传、OSS 文件           | 是     |
| `FEISHU`、`DINGDING`、`SHAREPOINT`、`YUQUE` | 飞书、钉钉、SharePoint、语雀同步 | 否     |
| `DASH`、`UNKNOWN`                         | Dash 来源、未识别来源         | 否     |

## 错误码 <span id="h-ragapi-describe-file-err" />

| HTTP 状态码 | 错误码 `code`         | 说明                                                           |
| -------- | ------------------ | ------------------------------------------------------------ |
| 400      | `InvalidParameter` | 请求参数无效。`message` 示例：`Required parameter missing or invalid.` |
| 401      | `InvalidApiKey`    | 鉴权失败，API Key 无效或缺失。`message` 示例：`Invalid API-key provided.`  |

业务失败时 HTTP 状态码仍为 200，需根据响应体中的 `status` 与 `code` 判断结果。
