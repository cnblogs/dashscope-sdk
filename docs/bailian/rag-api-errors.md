> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Knowledge（原RAG） API 错误码

> RAG API 的错误响应结构、HTTP 状态码、业务错误码与重试策略。

<meta property="og:title" content="Knowledge（原RAG） API 错误码" />

所有错误响应使用统一结构：

```json
{
  "error": {
    "code": "INVALID_PARAMETER",
    "message": "字段 knowledge_base_id 不能为空",
    "param": "knowledge_base_id"
  },
  "request_id": "req_xxx"
}
```

## HTTP 状态码 <span id="h-ragapi-errors-http" />

| 状态码 | 含义     | 处理建议        |
| --- | ------ | ----------- |
| 400 | 请求参数错误 | 校对参数        |
| 401 | 鉴权失败   | 检查 API Key  |
| 403 | 无权限    | 申请对应权限范围    |
| 404 | 资源不存在  | 校对 ID       |
| 409 | 资源冲突   | 通常为名称重复     |
| 413 | 请求体过大  | 拆分请求        |
| 429 | 限流     | 退避重试        |
| 500 | 服务内部错误 | 重试,持续失败联系支持 |
| 503 | 服务不可用  | 退避重试        |

## 业务错误码 <span id="h-ragapi-errors-codes" />

| code                              | HTTP | 说明                                                        |                                   |
| --------------------------------- | ---- | --------------------------------------------------------- | --------------------------------- |
| INVALID\_PARAMETER                | 400  | 参数缺失或格式错误                                                 |                                   |
| `AclNotEnabled`                   | 400  | 对非企业版知识库传入了身份标签。详见[企业版知识库 ACL](/zh/model-studio/rag-acl)。 |                                   |
| UNAUTHORIZED                      | 401  | API Key 缺失或无效                                             |                                   |
| FORBIDDEN                         | 403  | 无操作权限                                                     |                                   |
| KB\_NOT\_FOUND                    | 404  | 知识库不存在                                                    |                                   |
| DOCUMENT\_NOT\_FOUND              | 404  | 文档不存在                                                     |                                   |
| DATA\_SOURCE\_NOT\_FOUND          | 404  | 数据源不存在                                                    |                                   |
| KB\_NAME\_CONFLICT                | 409  | 知识库名称已存在                                                  |                                   |
| QUOTA\_EXCEEDED                   | 429  | 超出租户配额                                                    |                                   |
| RATE\_LIMITED                     | 429  | 接口限流                                                      |                                   |
| EMBEDDING\_FAILED                 | 500  | 嵌入服务异常                                                    |                                   |
| RETRIEVAL\_TIMEOUT                | 504  | 检索超时,建议降低 top\_k 或启用更小的重排模型                               |                                   |
| SYNC\_SOURCE\_UNREACHABLE         | 502  | 数据源连接失败                                                   |                                   |
| `PreCheckError.RateLimitExceeded` | 429  | 同一业务空间内发起请求的用户过多，超出按用户维度的请求频率限制                           | 说明当前空间内并发请求的用户已超过限制，请稍后重试         |
| `BadRequest.IdentityTags`         | 400  | 知识检索的 `identity_tags` 与知识库索引中声明的身份标签字段不匹配                 | 提示 `identity_tags` 无法匹配索引中的身份标签字段 |

## 在线参数干预错误码 <span id="h-ragapi-errors-runtime-overrides" />

| code               | HTTP | 典型场景                                                | `message` 示例                                                                                                                          |
| ------------------ | ---- | --------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------- |
| `InvalidParameter` | 400  | 知识检索 `query_history` 非数组或元素结构非法                     | `query_history must be an array` / `... Each element in query_history must be a JSON object.`                                         |
| `InvalidParameter` | 400  | 知识检索 `query_history` 超条数上限                          | `Parameter(query_history.size) exceeds the limit of (60)`                                                                             |
| `InvalidParameter` | 400  | 知识检索在线 `enable_kb_router` 非布尔值                      | `enable_kb_router must be a boolean`                                                                                                  |
| `InvalidParameter` | 400  | 知识检索在线 `kb_router_model` 为空或不在平台白名单                 | `kb_router_model must be a non-blank string` / `kb_router_model is not supported: <model>`                                            |
| `InvalidParameter` | 400  | 知识检索在线 `hybrid_rerank` 非 JSON 对象                    | `hybrid_rerank must be an object`                                                                                                     |
| `InvalidParameter` | 400  | 知识检索在线顶层 `rerank_top_n` 非整数或越界                      | `rerank_top_n must be an integer` / `rerank_top_n must in [1, 20]`                                                                    |
| `ParamField.Error` | 400  | 知识问答在线参数类型不匹配、越界或向非空字段传 `null`                      | `temperature must be in [0.0, 2.0]` / `max_completion_tokens must be > 0` / `session_file_max_parse_length must be > 0`               |
| `ParamValue.Error` | 400  | 知识问答在线参数业务校验失败（模型不在白名单、知识库未绑定/重复、单库调优非法或过滤条件超 20 条） | `Requested agent_model '<model>' is not supported` / `kb not bound to agent: kb_xxx` / `duplicate kb id in kb_search_configs: kb_xxx` |

## Wiki 相关错误码 <span id="h-ragapi-errors-wiki" />

旗舰版知识库开启 Wiki 与 Wiki 检索相关错误码如下。实际响应中 `code` 可能带服务名前缀（如 `Index.WikiConfigInvalid`）。Wiki 配置的请求字段使用 camelCase（如 `wikiAutoUpdate`、`synthesisModelId`），但校验失败时 `message` 中的字段名为 snake\_case（如 `wiki_auto_update`、`synthesis_model_id`），需注意映射。

| code                      | HTTP | 说明                                                                                                               |
| ------------------------- | ---- | ---------------------------------------------------------------------------------------------------------------- |
| `WikiNotEnabled`          | 400  | Wiki 检索时服务绑定的知识库未全部开启 Wiki                                                                                       |
| `WikiPreconditionNotMet`  | 400  | 知识库不存在、不属于当前账号、已被删除，或知识库服务尚未就绪                                                                                   |
| `WikiEditionNotSupported` | 400  | 开启 Wiki 时知识库不是旗舰版；或降配为标准版的同时要求开启                                                                                 |
| `WikiSceneNotSupported`   | 400  | 开启 Wiki 时知识场景不是 `basic_document_qa`                                                                              |
| `WikiOperationConflict`   | 409  | 开启中要求关闭、关闭中要求开启，或有其他 Wiki 操作进行中                                                                                  |
| `WikiConfigInvalid`       | 400  | Wiki 配置键非法，如缺少 `extraction` 组、`synthesisModelId` 缺失或不在候选清单、`extractionGranularity` 取值非法、指令超长，按 `message` 里的字段名定位 |

### Wiki 生成与页面管理错误码 <span id="h-ragapi-errors-wiki-pages" />

[Wiki 生成与总览](/zh/model-studio/rag-api-wiki-generation)与 [Wiki 页面管理](/zh/model-studio/rag-api-wiki-pages)各接口返回的错误码如下，`code` 带 `Index.` 前缀。

| code                                   | HTTP | 说明                                                                                  |
| -------------------------------------- | ---- | ----------------------------------------------------------------------------------- |
| `Index.InvalidParameter`               | 400  | 参数缺失、非法或越界，按 `message` 定位字段                                                         |
| `Index.IndexNotExist`                  | 400  | 知识库不存在或不在当前业务空间                                                                     |
| `Index.IndexFrozen`                    | 400  | 知识库已冻结或正在解冻                                                                         |
| `Index.WikiNotEnabled`                 | 400  | 知识库未开启 Wiki                                                                         |
| `Index.WikiPreconditionNotMet`         | 400  | 知识库刚创建、尚未就绪，稍后重试                                                                    |
| `Index.WikiCancelInProgress`           | 409  | 本知识库的取消尚未结束，等取消完成后再提交                                                               |
| `Index.WikiGenerationInProgress`       | 409  | 知识库正在生成 Wiki，生成完成后再编辑、删除或回滚页面                                                       |
| `Index.WikiFolderNotFound`             | 400  | `folder_id` 或 `parent_id` 指定的目录不存在                                                  |
| `Index.WikiPageNotFound`               | 400  | `slug`、`wiki_page_id` 或 `center_slug` 对应的页面不存在                                      |
| `Index.WikiPageAlreadyExist`           | 400  | `slug` 已被占用，换一个 `slug` 或改为更新已有页面                                                    |
| `Index.WikiRevisionNotFound`           | 400  | `version` 或 `target_version` 对应的历史版本不存在、已被清理，或为页面当前版本                               |
| `Index.WikiResourceNotFound`           | 400  | 查询的 Wiki 内容不存在，具体接口与原因见 `message`                                                   |
| `Index.WikiPageVersionConflict`        | 409  | `version` 或 `current_version` 与页面当前版本不一致，或 `slug` 与 `wiki_page_id` 不匹配；重新读取最新版本后再提交 |
| `Index.WikiPageSourceEvidenceConflict` | 409  | 页面的来源文档不在生成完成状态，等该文档生成完成后再操作                                                        |
| `Index.WikiPageConflictUnknown`        | 409  | 其他写入冲突，`message` 给出具体原因                                                             |
| `Index.WikiOperationTimeout`           | 408  | 操作超时、结果未确认，先刷新页面状态再决定是否重试                                                           |
| `Index.WikiPageWriteTimeout`           | 408  | 等待写入结果超时、结果未确认，先刷新页面状态再决定是否重试                                                       |
| `Index.WikiPageSyncFailed`             | 502  | 变更已回滚、未生效，可直接重试                                                                     |
| `Index.WikiPageSyncUnconfirmed`        | 502  | 变更是否生效未确认，先刷新页面状态再决定是否重试                                                            |

## 重试策略 <span id="h-ragapi-errors-retry" />

| 错误类型      | 是否重试 | 间隔                                |
| --------- | ---- | --------------------------------- |
| 4xx(限流除外) | 否    | —                                 |
| 429 限流    | 是    | `Retry-After` 头给出,或 1s/2s/4s 指数退避 |
| 5xx       | 是    | 1s/2s/4s,最多 3 次                   |

`status_code` 为 5xx 的错误（如 `SystemError`）均为服务端异常，处理口径相同：可稍后重试（建议退避间隔），持续失败时携带 `request_id` 联系支持。
\| 504 超时 | 是 | 直接重试,最多 2 次 |

## 排错 <span id="h-ragapi-errors-troubleshoot" />

每个响应都带 `request_id`。联系支持时附上该 ID，可快速定位日志。

<Tip>
  看看具体接口，从[查询知识库列表](/zh/model-studio/rag-api-list-indices)开始。
</Tip>
