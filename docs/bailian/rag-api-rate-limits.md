> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 限流

> RAG API 各接口的请求频率限制与超限处理建议。

<meta property="og:title" content="限流" />

为保障服务稳定性，各接口设有请求频率限制。知识库管理和数据导入接口按 QPS（每秒请求数）限流；知识检索与问答接口按实例绑定的知识库并发能力限流。超出限制时返回 HTTP `429 Too Many Requests`。

## 知识库管理接口 <span id="h-ragapi-ratelimit-kb" />

| 接口                                                     | 端点                             | QPS 上限 |
| ------------------------------------------------------ | ------------------------------ | ------ |
| 检索                                                     | `/rag/index/retrieve`          | 2,000  |
| [查询任务状态](/zh/model-studio/rag-api-get-sync-job-status) | `/rag/index_job/status`        | 20     |
| [查询文档列表](/zh/model-studio/rag-api-list-documents)      | `/rag/index/files`             | 15     |
| [查询文件详情](/zh/model-studio/rag-api-list-file-details)   | `/rag/list/index/file/details` | 10     |
| [创建知识库并导入](/zh/model-studio/rag-api-create-index)      | `/rag/index/create_v2`         | 10     |
| [提交导入任务](/zh/model-studio/rag-api-submit-sync-job)     | `/rag/index/job/create`        | 10     |
| [查询知识库列表](/zh/model-studio/rag-api-list-indices)       | `/rag/index/list`              | 10     |
| [更新知识库](/zh/model-studio/rag-api-update-index)         | `/rag/index/update`            | 10     |
| [删除知识库](/zh/model-studio/rag-api-delete-index)         | `/rag/index/delete`            | 10     |
| [删除文档](/zh/model-studio/rag-api-delete-document)       | `/rag/index/delete_file`       | 10     |
| [查询切片列表](/zh/model-studio/rag-api-list-chunks)         | `/pipeline/{id}/chunklist`     | 10     |
| [更新切片](/zh/model-studio/rag-api-update-chunk)          | `/rag/index/chunk/update`      | 10     |
| [删除切片](/zh/model-studio/rag-api-delete-chunk)          | `/rag/index/chunk/delete`      | 10     |
| [获取监控数据](/zh/model-studio/rag-api-get-index-monitor)   | `/rag/index/monitor`           | 1      |

## 数据导入接口 <span id="h-ragapi-ratelimit-import" />

| 接口                                                  | 端点                           | QPS 上限 |
| --------------------------------------------------- | ---------------------------- | ------ |
| [查询文件详情](/zh/model-studio/rag-api-describe-file)    | `/describeFile`              | 10     |
| [删除文件](/zh/model-studio/rag-api-delete-file)        | `/deleteFile`                | 10     |
| [申请上传租约](/zh/model-studio/rag-api-upload-lease)     | `/applyFileUploadLease`      | 10     |
| [注册文件](/zh/model-studio/rag-api-add-file)           | `/addFile`                   | 10     |
| [查询类目列表](/zh/model-studio/rag-api-list-category)    | `/listCategory`              | 5      |
| [新增类目](/zh/model-studio/rag-api-add-category)       | `/addCategory`               | 5      |
| [删除类目](/zh/model-studio/rag-api-delete-category)    | `/deleteCategory`            | 5      |
| [查询文件列表](/zh/model-studio/rag-api-list-file)        | `/listFile`                  | 5      |
| [查询数据集](/zh/model-studio/rag-api-get-connector)     | `/getConnector`              | 5      |
| [批量更新标签](/zh/model-studio/rag-api-batch-update-tag) | `/batchUpdateFileTag`        | 5      |
| [新增数据集](/zh/model-studio/rag-api-add-connector)     | `/addConnector`              | 2      |
| [OSS 批量导入](/zh/model-studio/rag-api-oss-import)     | `/addFilesFromAuthorizedOss` | 5      |

## 知识检索与问答 <span id="h-ragapi-ratelimit-qa" />

知识检索与问答接口按实例绑定的知识库（pipeline）维度限流。实例绑定多个知识库时，取绑定知识库中最低的并发能力。触发限流时返回 HTTP 429，错误码 `THROTTLING.pipelineQPSLimit`，报错信息会指向触发限流的知识库 ID。

除知识库维度的限流外，知识检索与问答接口还会按用户维度限流：同一业务空间内，发起请求的用户数量超过上限时同样返回 HTTP 429，错误码 `PreCheckError.RateLimitExceeded`，需要稍后重试。该限制用于避免单个业务空间内过多用户同时调用影响限流统计口径（社区版实例不适用此限制）。

| 接口                                       | 端点                  | 限流规则              |
| ---------------------------------------- | ------------------- | ----------------- |
| [知识检索](/zh/model-studio/knowledgesearch) | `/knowledge/search` | 按实例绑定知识库的最低并发能力限流 |
| [知识问答](/zh/model-studio/knowledgechat)   | `/knowledge/chat`   | 按实例绑定知识库的最低并发能力限流 |

知识库并发能力：

| 知识库规格 | 并发能力           | 说明                           |
| ----- | -------------- | ---------------------------- |
| 标准版   | 1 QPS（固定值）     | 接口表现为每 10 秒最多 10 次请求         |
| 旗舰版   | 1 RCU = 50 QPS | 按知识库配置的 RCU 计算，可配置 1–200 RCU |
| 企业版   | 1 RCU = 50 QPS | 按知识库配置的 RCU 计算，可配置 1–200 RCU |

示例：

- 实例仅绑定标准版知识库：每 10 秒最多 10 次请求。
- 实例同时绑定标准版和旗舰版或企业版知识库：按标准版限流，即每 10 秒最多 10 次请求。
- 实例绑定 1 RCU 的旗舰版知识库和 2 RCU 的企业版知识库：按 1 RCU 限流，即 50 QPS。

## 超限处理 <span id="h-ragapi-ratelimit-handling" />

触发限流时，接口返回：

```json
{
  "code": "Throttling",
  "status_code": 429,
  "message": "Requests rate limit exceeded, please try again later.",
  "request_id": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx"
}
```

**建议：**

- 收到 429 后，使用指数退避策略重试（如间隔 1s → 2s → 4s）
- 批量操作控制并发数，避免瞬时突发
- 监控数据等低 QPS 接口，建议客户端缓存结果，减少调用频率

<Tip>
  如果当前限额无法满足业务需求，请通过工单申请提升配额。
</Tip>
