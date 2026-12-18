> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建知识库并导入

> 一步完成创建知识库和导入文件（合并了 CreateIndex 和 SubmitIndexJob），可选同时开启 Wiki 生成。创建成功后返回知识库 ID（data.pipelineId）和导入任务 ID（data.ingestionId）。

<meta property="og:title" content="创建知识库并导入" />

## 前提 <span id="h-ragapi-create-index-prereq" />

已获取 API Key 和业务空间 ID，并完成鉴权配置，详见[API 总览](/zh/model-studio/rag-api-overview)与[鉴权说明](/zh/model-studio/rag-api-authentication)。

## 接口 <span id="h-ragapi-create-index-endpoint" />

<strong>POST</strong> `/api/v1/indices/rag/index/create_v2`

## 请求体 <span id="h-ragapi-create-index-req" />

<Warning>
  文件 ID 参数名为 `docIds`，不是 `file_ids` 或 `fileIds`。但校验失败时错误信息中的参数名为 `file_ids`。
</Warning>

### 基本参数 <span id="h-ragapi-create-index-basic" />

| 字段                                  | 必填   | 类型              | 说明                                                                                                                                                                                                                                                                                                                                 | 示例值                                   |
| ----------------------------------- | ---- | --------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------- |
| `name`                              | 是    | string          | 知识库名称，1-20 字符，业务空间内唯一                                                                                                                                                                                                                                                                                                              | `your-kb-name`                        |
| `description`                       | 否    | string          | 知识库描述，0-500 字符，默认为空                                                                                                                                                                                                                                                                                                                | `your-kb-description`                 |
| `structureType`                     | 是    | string          | 结构类型。`document` 和 `multimedia` 使用 `unstructured`，`table` 使用 `structured`。<br />图片问答（`knowledgeType=image`、`knowledgeScene=image_qa`）按 `sourceType` 选择：从文件数据集导入图片文件（`DATA_CENTER_FILE` 或 `DATA_CENTER_CATEGORY`）时传 `unstructured`；从表格数据集导入结构化数据表（`DATA_CENTER_STRUCTURED_TABLE`）时传 `structured`，并提供 `tableIds` 和 `columns`。         | `unstructured`                        |
| `knowledgeType`                     | 否    | string          | 知识库类型取值：<br />1. `document`（文档搜索）<br />2. `table`（数据查询）<br />3. `image`（图片问答，结构类型取决于导入的数据源）<br />4. `multimedia`（音视频搜索）<br />必须与 `knowledgeScene` 同时提供或同时省略；<br />同时省略时，系统按 `structureType` 采用默认配置。<br />场景约束见下表                                                                                                                   | `image`                               |
| `knowledgeScene`                    | 否    | string          | 使用场景，取值取决于 `knowledgeType`，必须与 `knowledgeType` 同时提供或同时省略。<br />注意：`lite_document_qa` 要求 `sinkType=BUILT_IN`；<br />`visual_perception_qa` 和 `image_qa` 要求通过 `multimodalEmbeddingModelName` 指定多模态向量模型。<br />此外 `document` 还接受 `visual_document_qa`（图文并茂回复），但控制台已不再提供该入口                                                              | `image_qa`                            |
| `sinkType`                          | 是    | string          | 向量存储类型。<br />`DEFAULT`、`BUILT_IN` 均表示平台内置向量存储；<br />`ADB` 表示 AnalyticDB for PostgreSQL，需同时传 `sinkInstanceId` 和 `sinkRegion`。<br />`lite_document_qa` 仅支持 `BUILT_IN`                                                                                                                                                                | `DEFAULT`                             |
| `sourceType`                        | 是    | string          | 导入模式。<br />`DATA_CENTER_FILE`：按指定文件导入，必须传 `docIds`；<br />`DATA_CENTER_CATEGORY`：按类目导入，必须传 `categoryIds`；<br />`DATA_CENTER_STRUCTURED_TABLE`：按结构化数据表导入，适用于数据查询及从表格数据集导入数据的图片问答，必须传 `tableIds` 和 `columns`。<br />顶层 `sourceType` 决定参数校验分支，`dataSources` 中的同名字段不能替代它                                                                 | `DATA_CENTER_FILE`                    |
| `embeddingModelName`                | 否    | string          | 向量嵌入模型名称，如 `text-embedding-v3`、`text-embedding-v4`、`qwen3.7-text-embedding`。<br />基础文档问答未传时默认为 `text-embedding-v3`                                                                                                                                                                                                                 | `text-embedding-v4`                   |
| `multimodalEmbeddingModelName`      | 条件必填 | string          | 多模态向量模型名称，如 `qwen3-vl-embedding`。<br />`knowledgeScene` 为 `visual_perception_qa` 或 `image_qa` 时必填，缺失或取值非法会返回 `invalid multi embedding model`；<br />音视频搜索场景可选传                                                                                                                                                                      | `qwen3-vl-embedding`                  |
| `docIds`                            | 条件必填 | `array<string>` | `sourceType=DATA_CENTER_FILE` 时必填的文件 ID 列表；<br />仅传 `categoryIds` 不能替代。<br />值来自 [addFile](/zh/model-studio/rag-api-add-file) 注册文件后返回的 `fileId`，或通过 [listFile](/zh/model-studio/rag-api-list-file) 查询已有文件获取。<br />建议导入不超过 10000 个。<br />注意参数名取值：<br />1. `docIds`，不是 `file_ids`<br />2. `fileIds`<br />但校验失败时错误信息中的参数名为 `file_ids` | `["your-file-id-1","your-file-id-2"]` |
| `categoryIds`                       | 条件必填 | `array<string>` | `sourceType=DATA_CENTER_CATEGORY` 时必填的类目 ID 列表；<br />仅传 `docIds` 不能替代。<br />通过指定类目 ID，可导入对应类目下的所有文件，建议导入不超过 10000 个。<br />类目 ID 通过 [listCategory](/zh/model-studio/rag-api-list-category) 获取                                                                                                                                       | `["your-category-id"]`                |
| `dataSources`                       | 否    | `array<object>` | 数据源配置列表，可不传。<br />子字段 `sourceType` 不能替代顶层 `sourceType` 决定导入模式；<br />如填写，建议与顶层 `sourceType` 保持一致。元素字段见下表。                                                                                                                                                                                                                           | `[{"sourceType":"DATA_CENTER_FILE"}]` |
| `pipelineCommercialType`            | 否    | string          | 规格类型取值：<br />1. `standard`（标准版，默认）<br />2. `enterprise`（旗舰版）<br />3. `enterprise-pro`（企业版，支持文档级 [ACL](/zh/model-studio/rag-acl)）                                                                                                                                                                                                   | `enterprise`                          |
| `pipelineCommercialCu`              | 条件必填 | integer         | RCU 数量，取值范围 1-200。<br />`pipelineCommercialType` 为 `enterprise` 或 `enterprise-pro` 时必填，否则返回 `Required parameter(index_commercial_cu) missing or invalid`                                                                                                                                                                           | `1`                                   |
| `pipelineRetrieveRateLimitStrategy` | 否    | string          | 知识库依赖链路限流处理策略，仅旗舰版和企业版使用。当前支持 `downgrade`（降级为轻量级链路检索），默认为 `downgrade`                                                                                                                                                                                                                                                              | —                                     |

<strong>`dataSources[]` 元素</strong>

| 字段           | 必填 | 类型     | 说明    | 示例值 |
| ------------ | -- | ------ | ----- | --- |
| `sourceType` | —  | string | 数据源类型 | —   |

### 切片与解析参数 <span id="h-ragapi-create-index-chunking" />

| 字段                   | 必填   | 类型              | 说明                                                                                                  | 示例值   |
| -------------------- | ---- | --------------- | --------------------------------------------------------------------------------------------------- | ----- |
| `chunkMode`          | 否    | string          | 切片模式，默认为 `auto`（智能切分）。可选 `length`（按长度）、`page`（按页）、`regex`（按正则）及 `h1`\~`h5`（按对应层级标题）                 | —     |
| `chunkSize`          | 否    | integer         | 切片大小（字符数），基础文档问答默认为 500，取值范围 1-6000。<br />建议值 300-800。<br />小于 100 时必须同时设置小于该值的 `overlapSize`       | `600` |
| `overlapSize`        | 否    | integer         | 相邻切片重叠长度（字符数），默认为 100，取值范围 0-1024，且必须小于 `chunkSize`。<br />控制台报文中的 `chunkOverlap` 与该字段等价，二者均可使用      | —     |
| `separator`          | 条件必填 | string          | 分句标识符，仅 `chunkMode=regex` 时生效且必填，如 `(?<=。)`；其他模式下无需传入                                               | —     |
| `enableHeaders`      | 否    | boolean         | 是否将 xlsx、xls 文件首行作为表头并拼接到每个数据切片中，默认为 `false`。仅建议表格含表头时开启                                            | —     |
| `metaExtractColumns` | 否    | `array<object>` | 元数据抽取配置，最多 5 个字段。仅在创建知识库时生效，创建后不能通过更新知识库补配。数组元素字段见 [Metadata 抽取配置](#h-ragapi-create-index-metadata) | —     |

### 检索与重排参数 <span id="h-ragapi-create-index-retrieval" />

| 字段                     | 必填 | 类型      | 说明                                                                                                                         | 示例值 |
| ---------------------- | -- | ------- | -------------------------------------------------------------------------------------------------------------------------- | --- |
| `enableRewrite`        | 否  | boolean | 是否开启多轮对话改写，基础文档问答默认为 `true`                                                                                                | —   |
| `rerankModelName`      | 否  | string  | 排序模型。<br />基础文档问答默认为 `qwen3-rerank`。<br />也支持 `qwen3-rerank-hybrid`、`gte-rerank`、`gte-rerank-hybrid`；<br />后两者后续停止更新，不建议使用 | —   |
| `rerankMinScore`       | 否  | number  | 相似度阈值，基础文档问答默认为 0.01，取值范围 0.01-1.00                                                                                        | —   |
| `rerankTopN`           | 否  | integer | 重排序后的默认返回条数，默认为 5，取值范围 1-20。<br />创建时设置会作为后续 Retrieve 的默认值，Retrieve 请求中的 `RerankTopN` 可覆盖它                                 | —   |
| `sparseSimilarityTopK` | 否  | integer | 关键词检索 TopK，默认为 100，取值范围 0-100。与 `denseSimilarityTopK` 之和不超过 200                                                            | —   |
| `denseSimilarityTopK`  | 否  | integer | 向量检索 TopK，默认为 100，取值范围 0-100。<br />与 `sparseSimilarityTopK` 之和不超过 200；<br />基础文档问答中，两者之和还必须不小于 `rerankTopN`，确保候选数量覆盖返回条数   | —   |
| `rerankMode`           | 否  | string  | 排序模型的指令干预模式取值：<br />1. `qa`（问答，默认）<br />2. `similar`（相似匹配）<br />3. `custom`（自定义）                                           | —   |
| `rerankInstruct`       | 否  | string  | 自定义排序指令，仅 `rerankMode=custom` 时生效                                                                                          | —   |

### 结构化数据与外部存储参数 <span id="h-ragapi-create-index-structured" />

| 字段               | 必填   | 类型              | 说明                                                                                                                                                                                                | 示例值 |
| ---------------- | ---- | --------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --- |
| `tableIds`       | 条件必填 | `array<string>` | `sourceType=DATA_CENTER_STRUCTURED_TABLE` 时必填的数据表 ID 列表；包含多个 ID 时仅取第一个。ID 在数据连接的表格列表中获取                                                                                                           | —   |
| `columns`        | 条件必填 | `array<object>` | `sourceType=DATA_CENTER_STRUCTURED_TABLE` 时必填的列配置。<br />每个元素包含 `name`（列名）、`type`（列类型：`string`、`double`、`long`、`datetime` 或 `image`）、`isSearch`（是否参与检索，默认 `true`）和 `isRecall`（是否参与模型回复，默认 `true`）。 | —   |
| `connectId`      | 否    | string          | 自定义数据库连接器 ID，替代旧字段 `datasourceCode`，与 `table` 配合使用。<br />通过数据中心已有 `tableIds` 导入时无需传入，且不能用 `connectId + table` 替代本接口要求的 `tableIds`                                                                 | —   |
| `datasourceCode` | 否    | string          | 旧版数据源 Code，建议改用 `connectId`。仅使用自定义数据库来源时需要，与 `database`、`table` 配合使用                                                                                                                              | —   |
| `database`       | 否    | string          | 自定义数据库名称，仅使用自定义数据库来源时需要，与 `datasourceCode` 或 `connectId`、`table` 配合使用                                                                                                                             | —   |
| `table`          | 否    | string          | 自定义数据表名称，仅使用自定义数据库来源时需要，与 `datasourceCode` 或 `connectId`、`database` 配合使用                                                                                                                          | —   |
| `sinkInstanceId` | 条件必填 | string          | AnalyticDB for PostgreSQL 实例 ID，`sinkType=ADB` 时必填，否则返回 `Required parameter(db_instance_id) missing or invalid`                                                                                   | —   |
| `sinkRegion`     | 条件必填 | string          | AnalyticDB for PostgreSQL 实例地域，`sinkType=ADB` 时必填                                                                                                                                                 | —   |

<Note>
  - 通过数据中心已有数据表创建数据查询知识库时，最小参数组合为 `sourceType=DATA_CENTER_STRUCTURED_TABLE`、`tableIds` 和 `columns`。`connectId`、`datasourceCode`、`database`、`table` 仅用于自定义数据库来源，不是该路径的必填项。
  - `createIndexType`、`channelType` 暂不开放，请勿传入。
  - 控制台浏览器中的网络请求使用控制台内部网关和专用参数，与公开 API 的鉴权、端点和参数契约不同。请以本页为准，不要直接照抄控制台报文调用公开 API。
  - 本接口不支持通过 `dataSync` 开启控制台的“自动同步知识索引”，额外传入 `dataSync:true` 不生效。类目新增文件后，需调用[提交导入任务](/zh/model-studio/rag-api-submit-sync-job)按类目追加导入；在数据集中同名重新上传可能生成新的文件 ID，不会自动替换知识库中的旧文档；该操作也不会删除知识库中已从数据集移除的文档，删除文件需在数据集和知识库中分别进行。
  - 控制台报文中的 `dataType` 对应 `structureType`，`cornerstoneParam` 为控制台内部字段，均不属于本接口的独立公开参数。
</Note>

### Wiki 配置参数 <span id="h-ragapi-create-index-wiki" />

旗舰版（`pipelineCommercialType=enterprise`）或企业版（`pipelineCommercialType=enterprise-pro`）知识库且知识场景为基础文档问答（`knowledgeScene=basic_document_qa`）时，可在创建知识库的同时开启 Wiki 与本体知识图谱。功能与计费说明见[Wiki 与本体知识图谱](/zh/model-studio/rag-wiki)。

此处的 `enterprise` 指旗舰版，`enterprise-pro` 指企业版。各版本的能力与价格见[知识库规格费用](/zh/model-studio/billing-for-knowledge-base#c8e0de82bfjdy)。

| 字段                                             | 必填   | 类型      | 说明                                                                                                                 | 示例值    |
| ---------------------------------------------- | ---- | ------- | ------------------------------------------------------------------------------------------------------------------ | ------ |
| `wikiEnabled`                                  | 否    | boolean | 是否在创建知识库的同时开启 Wiki。不传或传 `null` 按不开启处理；开启须设为 `true`                                                                 | `true` |
| `wikiAutoUpdate`                               | 条件必填 | boolean | Wiki 自动更新开关。<br />`wikiEnabled` 为 `true` 时必填；<br />当前仅支持自动更新模式，只能传 `true`。<br />开启后存量文档自动提交生成，新导入文档完成后自动提交         | `true` |
| `wikiConfig.extraction.synthesisModelId`       | 条件必填 | string  | Wiki 抽取模型。<br />开启 Wiki 时必传、不可取值：<br />1. 空白且区分大小写，可选 `qwen3.8-flash`<br />2. `qwen3.8-max`<br />3. `qwen3.7-plus` | —      |
| `wikiConfig.extraction.extractionGranularity`  | 条件必填 | string  | 提取粒度。开启 Wiki 时必传，无默认值，可选 `focused`（聚焦）、`standard`（标准）、`exhaustive`（详尽）                                             | —      |
| `wikiConfig.extraction.contentInstructions`    | 否    | string  | Wiki 内容生成要求，控制摘要、页面和首页的表达重点。长度按 Unicode 字符计，不超过 4000 字符                                                            | —      |
| `wikiConfig.extraction.extractionInstructions` | 否    | string  | Wiki 提取重点，指定优先识别的领域实体和概念。长度按 Unicode 字符计，不超过 4000 字符                                                               | —      |

<Note>
  `wikiEnabled` 为 `true` 时，`wikiConfig` 必填且必须提供 `extraction` 组。Wiki 配置校验不通过时创建请求直接失败，知识库不会创建；校验通过后知识库先创建成功，Wiki 开启随后异步完成，返回成功只代表开启请求已受理。配置校验失败时，`message` 中的字段名为 snake\_case。开启与生成均为异步：开启暂无状态查询接口，建议通过[查询 Agent 列表](/zh/model-studio/rag-api-agent-list)（`search_type=wiki`）确认服务已发布后再试检索；生成进度可用[查询生成进度](/zh/model-studio/rag-api-wiki-progress)查看。
</Note>

## 知识库类型与使用场景 <span id="h-ragapi-create-index-scene" />

`knowledgeType` 和 `knowledgeScene` 对应控制台创建知识库第 1 步的知识库类型和使用场景。两者必须**同时提供或同时省略**，只传一个会报 `knowledgeType and knowledgeScene cannot be empty`；同时省略时，系统按 `structureType` 采用默认配置。

控制台仅在文档搜索类型下提供使用场景选项，其余三种类型的场景由控制台自动填入。API 创建时可同时省略这两个字段，由系统按 `structureType` 采用默认配置；仅在需要指定非默认类型或场景时，才必须成对传入。

| knowledgeType | 控制台名称 | structureType                                  | 可用的 knowledgeScene                                                                                |
| ------------- | ----- | ---------------------------------------------- | ------------------------------------------------------------------------------------------------- |
| `document`    | 文档搜索  | `unstructured`                                 | `basic_document_qa`（基础文档问答）<br />`visual_perception_qa`（视觉理解，富文本文档）<br />`lite_document_qa`（极速问答） |
| `table`       | 数据查询  | `structured`                                   | `basic_table_qa`（固定）                                                                              |
| `image`       | 图片问答  | `unstructured`（导入图片文件）或 `structured`（导入结构化数据表） | `image_qa`（固定）                                                                                    |
| `multimedia`  | 音视频搜索 | `unstructured`                                 | `basic_multimedia_qa`（固定）                                                                         |

<Note>
  - `knowledgeType` 与 `structureType` 不匹配时会报 `knowledgeType and structureType do not match`；`knowledgeScene` 不属于该类型时会报 `knowledgeType and knowledgeScene do not match`。
  - `lite_document_qa`（极速问答）要求 `sinkType` 为 `BUILT_IN`，使用默认的 `DEFAULT` 会报 `Lite Rag only supports BUILT_IN sink type`。
  - `visual_perception_qa` 和 `image_qa` 必须通过 `multimodalEmbeddingModelName` 指定多模态向量模型（如 `qwen3-vl-embedding`），否则报 `invalid multi embedding model`。
  - `document` 类型下还有一个 `visual_document_qa`（图文并茂回复）场景，接口仍接受该取值，但控制台已不再提供该入口，不建议在新建知识库时使用。
</Note>

图片问答的请求体示例：

```json
{
  "name": "image-kb",
  "description": "图片问答知识库",
  "structureType": "unstructured",
  "knowledgeType": "image",
  "knowledgeScene": "image_qa",
  "sinkType": "BUILT_IN",
  "sourceType": "DATA_CENTER_FILE",
  "multimodalEmbeddingModelName": "qwen3-vl-embedding",
  "docIds": ["your-file-id"],
  "dataSources": [{ "sourceType": "DATA_CENTER_FILE" }]
}
```

## Metadata 抽取配置 <span id="h-ragapi-create-index-metadata" />

`metaExtractColumns` 用于在创建知识库、构建索引时为文档生成 Meta 信息。每个数组元素支持以下字段：

| 字段             | 必填 | 类型      | 说明                                                                                                                                        | 示例值 |
| -------------- | -- | ------- | ----------------------------------------------------------------------------------------------------------------------------------------- | --- |
| `key`          | 是  | string  | 元数据字段名，长度为 1-50 个字符，仅支持英文和下划线                                                                                                             | —   |
| `desc`         | 是  | string  | 元数据字段的中文描述，长度为 0-1000 个字符，默认为空。支持中文、英文、数字、下划线（\_）、短划线（-）、半角句号（.）和半角冒号（:）                                                                  | —   |
| `type`         | 是  | string  | 取值方法取值：<br />1. `constant`（常量）<br />2. `variable`（变量）<br />3. `custom_prompt`（大模型）<br />4. `regular`（正则）<br />5. `keyw<br />6. ds`（关键词搜索） | —   |
| `value`        | 是  | string  | 与 `type` 对应的取值规则，具体要求见下表                                                                                                                  | —   |
| `enableSearch` | 否  | boolean | 是否让元数据字段和值随文本切片参与知识库检索，默认为 `false`                                                                                                        | —   |
| `enableLlm`    | 否  | boolean | 是否将元数据字段和值作为大模型回答的输入，默认为 `false`                                                                                                          | —   |

| `type`          | `value` 说明                                     | 示例                      |
| --------------- | ---------------------------------------------- | ----------------------- |
| `constant`      | 为知识库中的所有文件设置相同的固定值                             | `meta_test`             |
| `variable`      | 文件变量：`file_name` 表示文件名称，`cat_name` 表示文件所在类目的名称 | `file_name`             |
| `custom_prompt` | 实体描述，大模型据此从每个文件中抽取相关信息                         | `文档主产品的产品名称，只提取一个完整产品名` |
| `regular`       | 用于匹配并提取文档内容的正则表达式                              | `星澜 X1`                 |
| `keywords`      | 预设关键词，多个关键词使用英文逗号分隔；仅返回文档中实际匹配的关键词             | `智能手机,续航,防水`            |

以下请求体片段与 `name`、`docIds` 等创建参数同级：

```json
{
  "metaExtractColumns": [
    {
      "key": "source_file_name",
      "desc": "源文件名",
      "type": "variable",
      "value": "file_name",
      "enableSearch": true,
      "enableLlm": true
    },
    {
      "key": "product_name",
      "desc": "产品名称",
      "type": "custom_prompt",
      "value": "文档主产品的产品名称，只提取一个完整产品名",
      "enableSearch": true,
      "enableLlm": true
    }
  ]
}
```

<Note>
  `enableSearch`、`enableLlm` 与查询时的 `metadata_filter` 作用不同。通过 API 调用应用时，如需按元数据过滤文档，应在 `rag_options` 中同时指定 `pipeline_ids` 和 `metadata_filter`，详见[应用调用参数](/zh/model-studio/agent-and-workflow-application-api-reference)。索引构建完成后，可通过[查询文件详情](/zh/model-studio/rag-api-list-file-details) API 的 `meta_extract_info` 检查实际抽取结果。
</Note>

## 请求示例 <span id="h-ragapi-create-index-eg" />

```bash
curl -X POST "$BASE_URL/api/v1/indices/rag/index/create_v2" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "your-kb-name",
    "description": "your-kb-description",
    "structureType": "unstructured",
    "sinkType": "DEFAULT",
    "sourceType": "DATA_CENTER_FILE",
    "embeddingModelName": "text-embedding-v4",
    "chunkSize": 600,
    "docIds": ["your-file-id-1", "your-file-id-2"],
    "dataSources": [{"sourceType": "DATA_CENTER_FILE"}]
  }'
```

按类目导入时，顶层 `sourceType` 必须改为 `DATA_CENTER_CATEGORY`，并传入 `categoryIds`。无需传 `docIds`，也可不传 `dataSources`：

```bash
curl -X POST "$BASE_URL/api/v1/indices/rag/index/create_v2" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "your-kb-name",
    "description": "your-kb-description",
    "structureType": "unstructured",
    "sinkType": "DEFAULT",
    "sourceType": "DATA_CENTER_CATEGORY",
    "embeddingModelName": "text-embedding-v4",
    "chunkSize": 600,
    "categoryIds": ["your-category-id"]
  }'
```

创建旗舰版（`enterprise`）或企业版（`enterprise-pro`）时，还需在请求体同级传入以下字段；不传 `pipelineCommercialType` 时默认为 `standard`：

```json
{
  "pipelineCommercialType": "enterprise",
  "pipelineCommercialCu": 1
}
```

创建图片问答知识库并导入图片文件（`knowledgeType=image`、`knowledgeScene=image_qa`，须 `sinkType=BUILT_IN` 并指定多模态向量模型）：

```bash
curl -X POST "$BASE_URL/api/v1/indices/rag/index/create_v2" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "image-kb",
    "description": "图片问答知识库",
    "structureType": "unstructured",
    "knowledgeType": "image",
    "knowledgeScene": "image_qa",
    "sinkType": "BUILT_IN",
    "sourceType": "DATA_CENTER_FILE",
    "multimodalEmbeddingModelName": "qwen3-vl-embedding",
    "docIds": ["your-file-id"],
    "dataSources": [{"sourceType": "DATA_CENTER_FILE"}]
  }'
```

创建旗舰版文档问答知识库并同时开启 Wiki（`wikiEnabled=true`，配置见[Wiki 配置参数](#h-ragapi-create-index-wiki)）：

```bash
curl -X POST "$BASE_URL/api/v1/indices/rag/index/create_v2" \
  -H "Authorization: Bearer $BAILIAN_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "wiki-kb",
    "description": "产品帮助文档库",
    "structureType": "unstructured",
    "knowledgeType": "document",
    "knowledgeScene": "basic_document_qa",
    "sourceType": "DATA_CENTER_FILE",
    "docIds": ["your-file-id"],
    "dataSources": [{"sourceType": "DATA_CENTER_FILE"}],
    "pipelineCommercialType": "enterprise",
    "pipelineCommercialCu": 1,
    "wikiEnabled": true,
    "wikiAutoUpdate": true,
    "wikiConfig": {
      "extraction": {
        "synthesisModelId": "qwen3.8-flash",
        "extractionGranularity": "standard"
      }
    }
  }'
```

其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com`（`{workspace_id}` 为业务空间 ID），`BAILIAN_API_KEY` 为阿里云百炼 API Key。

## 响应示例 <span id="h-ragapi-create-index-resp" />

创建成功返回 200。

```json
{
  "code": "Success",
  "status_code": 200,
  "success": true,
  "message": "success",
  "data": {
    "pipelineId": "h6a85zj8oc",
    "ingestionId": "7f90991a5ec24ad28c8d309ac37e6dd3",
    "status": "PENDING",
    "created_at": 1783657930436,
    "updated_at": 1783657930436
  },
  "request_id": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
  "status": "SUCCESS"
}
```

### 响应字段 <span id="h-ragapi-create-index-dto" />

| 字段            | 类型      | 说明                  |
| ------------- | ------- | ------------------- |
| `code`        | string  | 响应码，成功时为 `Success`  |
| `status_code` | integer | HTTP 状态码            |
| `success`     | boolean | 请求是否成功，成功时为 `true`  |
| `message`     | string  | 响应消息，成功时为 `success` |
| `request_id`  | string  | 请求唯一标识，排查问题时请提供此 ID |
| `status`      | string  | 请求状态，成功时为 `SUCCESS` |
| `data`        | object  | 子字段见下表。             |

<strong>`data` 子字段</strong>

| 字段            | 类型      | 说明                                                                            |
| ------------- | ------- | ----------------------------------------------------------------------------- |
| `pipelineId`  | string  | 知识库 ID，后续接口的知识库标识均使用该值                                                        |
| `ingestionId` | string  | 本次导入任务 ID，可通过[查询导入任务状态](/zh/model-studio/rag-api-get-sync-job-status)接口跟踪导入进度 |
| `status`      | string  | 导入任务状态，创建成功时为 `PENDING`                                                       |
| `created_at`  | integer | 知识库创建时间，Unix 毫秒时间戳                                                            |
| `updated_at`  | integer | 知识库最近更新时间，Unix 毫秒时间戳                                                          |

## 错误码 <span id="h-ragapi-create-index-err" />

| HTTP 状态码 | 错误码（`code`）                     | 说明                                                                                                                                                                                     |
| -------- | ------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 400      | `Index.InvalidParameter`        | `description` 超过 500 字符：`Required parameter(description length range[1-500]) missing or invalid, please check the request parameters.`                                                 |
| 400      | `Index.InvalidParameter`        | `sourceType=DATA_CENTER_FILE` 时未传 `docIds` 或传入空数组；仅传 `categoryIds` 仍会报此错：`Required parameter(file_ids) missing or invalid, please check the request parameters.`                       |
| 400      | `Index.InvalidParameter`        | `sourceType=DATA_CENTER_CATEGORY` 时未传 `categoryIds`；仅传 `docIds` 或将类目参数误写为 `source_ids` 均会报此错：`Required parameter(source_ids) missing or invalid, please check the request parameters.` |
| 400      | `Index.InvalidParameter`        | 未传顶层 `sourceType`，即使已传 `dataSources` 也会报此错：`Required parameter(data_sources) missing or invalid, please check the request parameters.`                                                 |
| 400      | `Index.FileEmptyError`          | `docIds` 中的文件 ID 不存在：`fetch empty file list from data center.`                                                                                                                         |
| 401      | `InvalidApiKey`                 | API Key 无效或缺失：`Invalid API-key provided.`                                                                                                                                              |
| 400      | `Index.WikiEditionNotSupported` | 开启 Wiki 时知识库不是旗舰版（未指定规格时按标准版处理）                                                                                                                                                        |
| 400      | `Index.WikiSceneNotSupported`   | 开启 Wiki 时 `knowledgeScene` 不是 `basic_document_qa`                                                                                                                                      |
| 400      | `Index.WikiConfigInvalid`       | Wiki 配置键非法，如缺少 `extraction` 组、`synthesisModelId` 缺失或不在候选清单、`extractionGranularity` 取值非法、指令超长，按 `message` 里的字段名定位                                                                       |
| 400      | `Index.InvalidParameter`        | 开启 Wiki 时 `wikiAutoUpdate` 缺失或不为 `true`                                                                                                                                                |

<Warning>
  缺少顶层 `sourceType` 导致的 400 可能同时留下同名空知识库。重试前请通过[查询知识库列表](/zh/model-studio/rag-api-list-indices)检查并清理，避免积累重复空库。
</Warning>
