> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 智能路由 API 参考

> 本文介绍智能路由服务的 OpenAPI，包括查询路由模型版本、创建、列举、查询详情、编辑路由配置与删除智能路由服务。

<meta property="og:title" content="智能路由 API 参考" />

<Tip>
  智能路由 API 支持华北2（北京）与新加坡地域；仅支持后付费（`charge_type="post_paid"`）。智能路由的业务说明（路由策略、备选模型、调用方式与使用限制）请参见[智能路由](/zh/model-studio/model-routing)。
</Tip>

## 前提条件 <span id="mr-api-prereq" />

- 已阅读[智能路由](/zh/model-studio/model-routing)，了解路由模型版本、路由策略与备选模型等概念。
- 已配置百炼的 API Key，请参考[获取与配置 API Key](/zh/model-studio/get-api-key)。
- 请求域名因地域而异：北京地域使用 `dashscope.aliyuncs.com`，新加坡地域使用 `dashscope-intl.aliyuncs.com`；业务空间专属域名（`{WorkspaceId}.{region}.maas.aliyuncs.com`）各地域均可用。各地域完整域名信息请参见[各地域接入信息](/zh/model-studio/regions#h2_cc92e61c)。

## 接口概览 <span id="mr-api-overview" />

智能路由服务复用模型部署的 `/api/v1/deployments` 系列接口，请求中以 `plan="mr"` 区分部署类型：

| 功能         | 接口                                                |
| ---------- | ------------------------------------------------- |
| 获取模型路由版本列表 | `GET /api/v1/deployments/model-routing/versions`  |
| 创建智能路由服务   | `POST /api/v1/deployments`                        |
| 列举智能路由服务   | `GET /api/v1/deployments?plan=mr`                 |
| 查询智能路由服务详情 | `GET /api/v1/deployments/{deployed_model}`        |
| 编辑路由配置     | `PUT /api/v1/deployments/{deployed_model}/update` |
| 删除智能路由服务   | `DELETE /api/v1/deployments/{deployed_model}`     |

## 获取模型路由版本列表 <span id="h2-mr-versions" />

创建或编辑智能路由服务前，先通过本接口查询可选的路由模型版本，以及每个版本支持的策略与备选模型。无请求体，不传 `plan`。

```bash
GET https://dashscope.aliyuncs.com/api/v1/deployments/model-routing/versions
```

### 请求示例 <span id="h2-mr-versions-req" />

```bash
curl "https://dashscope.aliyuncs.com/api/v1/deployments/model-routing/versions?page_no=1&page_size=50" \
    --header "Authorization: Bearer ${DASHSCOPE_API_KEY}" \
    --header 'Content-Type: application/json'
```

### 请求参数 <span id="h2-mr-versions-params" />

<table style={{ display: "table", tableLayout: "fixed", width: "100%" }}><colgroup><col style={{ width: "15.98%" }} /><col style={{ width: "7.99%" }} /><col style={{ width: "12.03%" }} /><col style={{ width: "9.96%" }} /><col style={{ width: "54.04%" }} /></colgroup><thead><tr><th><p><strong>参数</strong></p></th><th><p><strong>类型</strong></p></th><th><p><strong>传参方式</strong></p></th><th><p><strong>必选</strong></p></th><th><p><strong>说明</strong></p></th></tr></thead><tbody><tr><td><p>page\_no</p></td><td><p>Number</p></td><td><p>query</p></td><td><p>否</p></td><td><p>页码，默认值为1，须大于 0。</p></td></tr><tr><td><p>page\_size</p></td><td><p>Number</p></td><td><p>query</p></td><td><p>否</p></td><td><p>页大小，默认值为50，范围为 1-1000。</p></td></tr></tbody></table>

### 响应示例&参数 <span id="h2-mr-versions-resp" />

<Accordion title="点击此处查看">
  命令执行完成后，获得以下结果（以实际查询结果为准）：

  ```json expandable
  {
      "request_id": "<request-id>",
      "output": {
          "total": 2,
          "page_no": 1,
          "page_size": 50,
          "total_page": 1,
          "route_model_versions": [
              {
                  "route_model_version": "model-router-20261210",
                  "supported_strategies": ["EFFECT_FIRST", "COST_FIRST"],
                  "supported_candidate_model_ids": ["qwen4-max", "qwen3.8-flash", "deepseek-v4-pro-0813", "deepseek-v4.1-flash-1017", "glm-5.3", "kimi-k3.1-pro"],
                  "offline_model_ids": []
              },
              {
                  "route_model_version": "model-router-20260908",
                  "supported_strategies": ["EFFECT_FIRST", "COST_FIRST"],
                  "supported_candidate_model_ids": ["qwen3.8-max", "qwen3.8-flash", "qwen3.7-plus", "qwen3.7-flash", "qwen3.7-max", "deepseek-v4-pro-0813", "deepseek-v4-flash-0731", "kimi-k3", "glm-5.2"],
                  "offline_model_ids": []
              }
          ]
      }
  }
  ```

  <table style={{ display: "table", tableLayout: "fixed", width: "100%" }}><colgroup><col style={{ width: "28.01%" }} /><col style={{ width: "14.99%" }} /><col style={{ width: "57%" }} /></colgroup><thead><tr><th><p><strong>参数</strong></p></th><th><p><strong>类型</strong></p></th><th><p><strong>说明</strong></p></th></tr></thead><tbody><tr><td><p>total</p></td><td><p>Long</p></td><td><p>可选路由版本总数。</p></td></tr><tr><td><p>total\_page</p></td><td><p>Number</p></td><td><p>总页数。</p></td></tr><tr><td><p>page\_no</p></td><td><p>Number</p></td><td><p>当前页码。</p></td></tr><tr><td><p>page\_size</p></td><td><p>Number</p></td><td><p>当前页大小。</p></td></tr><tr><td><p>route\_model\_versions</p></td><td><p>Array</p></td><td><p>当前页的路由版本列表。</p></td></tr><tr><td><p>route\_model\_versions\[].route\_model\_version</p></td><td><p>String</p></td><td><p>路由版本标识，创建或编辑部署时提交。</p></td></tr><tr><td><p>route\_model\_versions\[].supported\_strategies</p></td><td><p>Array</p></td><td><p>该版本支持的策略：<code>EFFECT\_FIRST</code>（效果优先）、<code>COST\_FIRST</code>（成本优先）；不同版本支持的策略可能不同，创建或编辑时提交的 <code>strategy</code> 须属于所选路由模型版本的支持范围。</p></td></tr><tr><td><p>route\_model\_versions\[].supported\_candidate\_model\_ids</p></td><td><p>Array</p></td><td><p>该版本支持且未下线的备选模型 ID 集合。</p></td></tr><tr><td><p>route\_model\_versions\[].offline\_model\_ids</p></td><td><p>Array</p></td><td><p>该版本已下线的模型 ID 集合，无下线模型时为空数组。</p></td></tr></tbody></table>

  - 本接口不返回备选模型的推理权限信息：模型出现在 `supported_candidate_model_ids` 中不代表当前业务空间已获该模型的调用授权，无权限的模型会在调用时被路由服务实时过滤。
  - 服务端先过滤可选版本再分页；查询页码超过总页数时返回空 `route_model_versions` 并保留总数，请按 `total_page` 翻页取全。
</Accordion>

## 创建智能路由服务 <span id="h2-mr-create" />

```bash
POST https://dashscope.aliyuncs.com/api/v1/deployments
```

创建智能路由服务仅需服务名称与路由配置三字段（`routing_config` 必填，取值通过[获取模型路由版本列表](#h2-mr-versions)接口查询），不传 `model_name`：

### 请求示例 <span id="h2-mr-create-req" />

```bash
curl "https://dashscope.aliyuncs.com/api/v1/deployments" \
--header "Authorization: Bearer $DASHSCOPE_API_KEY" \
--header 'Content-Type: application/json' \
--data '{
    "name": "my-router",
    "plan": "mr",
    "charge_type": "post_paid",
    "routing_config": {
        "route_model_version": "model-router-20261210",
        "strategy": "EFFECT_FIRST",
        "candidate_model_ids": ["qwen4-max", "qwen3.8-flash"]
    }
}'
```

### 请求参数 <span id="h2-mr-create-params" />

<table style={{ display: "table", tableLayout: "fixed", width: "100%" }}><colgroup><col style={{ width: "15.98%" }} /><col style={{ width: "7.99%" }} /><col style={{ width: "12.03%" }} /><col style={{ width: "9.96%" }} /><col style={{ width: "54.04%" }} /></colgroup><thead><tr><th><p><strong>参数</strong></p></th><th><p><strong>类型</strong></p></th><th><p><strong>传参方式</strong></p></th><th><p><strong>必选</strong></p></th><th><p><strong>说明</strong></p></th></tr></thead><tbody><tr><td><p>name</p></td><td><p>String</p></td><td><p>body</p></td><td><p>是</p></td><td><p>服务名称：1-64 位，仅允许字母、数字和短横线。</p></td></tr><tr><td><p>plan</p></td><td><p>String</p></td><td><p>body</p></td><td><p>是</p></td><td><p>部署方案，创建智能路由固定传 <code>mr</code>。</p></td></tr><tr><td><p>charge\_type</p></td><td><p>String</p></td><td><p>body</p></td><td><p>否</p></td><td><p>付费方式，智能路由仅支持 <code>post\_paid</code>（后付费，默认）。</p></td></tr><tr><td><p>routing\_config</p></td><td><p>Object</p></td><td><p>body</p></td><td><p>是</p></td><td><p>智能路由配置，包含以下字段。</p></td></tr><tr><td><p>routing\_config.route\_model\_version</p></td><td><p>String</p></td><td><p>body</p></td><td><p>是</p></td><td><p>路由模型版本，通过[获取模型路由版本列表](#h2-mr-versions)接口查询。</p></td></tr><tr><td><p>routing\_config.strategy</p></td><td><p>String</p></td><td><p>body</p></td><td><p>是</p></td><td><p>路由策略：<code>EFFECT\_FIRST</code>（效果优先）、<code>COST\_FIRST</code>（成本优先），须属于所选路由模型版本的支持范围。</p></td></tr><tr><td><p>routing\_config.candidate\_model\_ids</p></td><td><p>Array</p></td><td><p>body</p></td><td><p>是</p></td><td><p>备选模型 ID 列表，至少 2 个，须属于所选路由模型版本的支持范围；重复值合并（数量按去重后计），顺序无路由含义。</p></td></tr></tbody></table>

<Note>
  `plan` 为 `mr` 时不传 `model_name`，也不支持 `suffix`、`display_name`、`deploy_spec`、SKU、模板、容量、限流与思考/上下文等参数。备选模型已下线或元数据不可用时不可提交。
</Note>

### 响应示例&参数 <span id="h2-mr-create-resp" />

创建成功后部署即为 `RUNNING` 状态，`deployed_model` 为部署实例 ID（形如 `auto-model-Ab12Cd34`），客户端以该 `deployed_model` 作为 `model` 参数发起调用；`model_name` 为固定值 `auto-model`，不代表路由模型版本：

```json expandable
{
    "request_id": "<request-id>",
    "output": {
        "name": "my-router",
        "deployed_model": "auto-model-Ab12Cd34",
        "model_name": "auto-model",
        "status": "RUNNING",
        "workspace_id": "llm-8v53e*******",
        "charge_type": "post_paid",
        "creator": "16542902******",
        "modifier": "16542902******",
        "gmt_create": "2026-01-15T10:00:00",
        "gmt_modified": "2026-01-15T10:00:00",
        "plan": "mr",
        "routing_config": {
            "route_model_version": "model-router-20261210",
            "strategy": "EFFECT_FIRST",
            "candidate_model_ids": ["qwen4-max", "qwen3.8-flash"]
        }
    }
}
```

<table style={{ display: "table", tableLayout: "fixed", width: "100%" }}><colgroup><col style={{ width: "28.01%" }} /><col style={{ width: "14.99%" }} /><col style={{ width: "57%" }} /></colgroup><thead><tr><th><p><strong>参数</strong></p></th><th><p><strong>类型</strong></p></th><th><p><strong>说明</strong></p></th></tr></thead><tbody><tr><td><p>request\_id</p></td><td><p>String</p></td><td><p>本次请求的 ID。</p></td></tr><tr><td><p>name</p></td><td><p>String</p></td><td><p>服务名称。</p></td></tr><tr><td><p>deployed\_model</p></td><td><p>String</p></td><td><p>部署实例 ID（<code>auto-model-</code> 前缀加 8 位字符），调用时作为 <code>model</code> 参数传入。</p></td></tr><tr><td><p>model\_name</p></td><td><p>String</p></td><td><p>固定值 <code>auto-model</code>，不代表路由模型版本。</p></td></tr><tr><td><p>status</p></td><td><p>String</p></td><td><p>部署状态：<code>RUNNING</code>（运行中）、<code>UPDATING</code>（更新中）、<code>FAILED</code>（失败）、<code>DELETED</code>（已删除）。</p></td></tr><tr><td><p>workspace\_id</p></td><td><p>String</p></td><td><p>部署所属的业务空间 ID。</p></td></tr><tr><td><p>charge\_type</p></td><td><p>String</p></td><td><p>固定为 <code>post\_paid</code>。</p></td></tr><tr><td><p>plan</p></td><td><p>String</p></td><td><p>固定为 <code>mr</code>。</p></td></tr><tr><td><p>creator</p></td><td><p>String</p></td><td><p>创建人 UID。</p></td></tr><tr><td><p>modifier</p></td><td><p>String</p></td><td><p>最后操作账号 UID。</p></td></tr><tr><td><p>gmt\_create</p></td><td><p>String</p></td><td><p>创建时间。</p></td></tr><tr><td><p>gmt\_modified</p></td><td><p>String</p></td><td><p>最后修改时间。</p></td></tr><tr><td><p>routing\_config</p></td><td><p>Object</p></td><td><p>当前路由配置，字段与请求参数相同。</p></td></tr></tbody></table>

## 列举智能路由服务 <span id="h2-mr-list" />

```bash
GET https://dashscope.aliyuncs.com/api/v1/deployments
```

### 请求示例 <span id="h2-mr-list-req" />

传 `plan=mr` 只查询智能路由服务；不传时返回普通部署与智能路由的混合列表，`total` 与分页只统计查询命中的部分：

```bash
curl "https://dashscope.aliyuncs.com/api/v1/deployments?page_no=1&page_size=10&plan=mr" \
    --header "Authorization: Bearer ${DASHSCOPE_API_KEY}" \
    --header 'Content-Type: application/json'
```

### 请求参数 <span id="h2-mr-list-params" />

<table style={{ display: "table", tableLayout: "fixed", width: "100%" }}><colgroup><col style={{ width: "15.98%" }} /><col style={{ width: "7.99%" }} /><col style={{ width: "12.03%" }} /><col style={{ width: "9.96%" }} /><col style={{ width: "54.04%" }} /></colgroup><thead><tr><th><p><strong>参数</strong></p></th><th><p><strong>类型</strong></p></th><th><p><strong>传参方式</strong></p></th><th><p><strong>必选</strong></p></th><th><p><strong>说明</strong></p></th></tr></thead><tbody><tr><td><p>page\_no</p></td><td><p>Number</p></td><td><p>query</p></td><td><p>否</p></td><td><p>页码，默认值为1。</p></td></tr><tr><td><p>page\_size</p></td><td><p>Number</p></td><td><p>query</p></td><td><p>否</p></td><td><p>页大小，默认为10，范围为 1-100。</p></td></tr><tr><td><p>plan</p></td><td><p>String</p></td><td><p>query</p></td><td><p>否</p></td><td><p>只查询智能路由时传 <code>mr</code>；省略时返回混合列表。</p></td></tr></tbody></table>

### 响应示例&参数 <span id="h2-mr-list-resp" />

`deployments` 数组内每个元素的字段与创建智能路由服务的响应参数一致。

```json expandable
{
    "request_id": "<request-id>",
    "output": {
        "page_no": 1,
        "page_size": 10,
        "total": 1,
        "deployments": [
            {
                "name": "my-router",
                "deployed_model": "auto-model-Ab12Cd34",
                "model_name": "auto-model",
                "status": "RUNNING",
                "workspace_id": "llm-8v53e*******",
                "charge_type": "post_paid",
                "creator": "16542902******",
                "modifier": "16542902******",
                "gmt_create": "2026-01-15T10:00:00",
                "gmt_modified": "2026-01-15T10:30:00",
                "plan": "mr",
                "routing_config": {
                    "route_model_version": "model-router-20261210",
                    "strategy": "EFFECT_FIRST",
                    "candidate_model_ids": ["qwen4-max", "qwen3.8-flash"]
                }
            }
        ]
    }
}
```

## 查询智能路由服务详情 <span id="h2-mr-detail" />

```bash
GET https://dashscope.aliyuncs.com/api/v1/deployments/{deployed_model}
```

### 请求示例 <span id="h2-mr-detail-req" />

```bash
curl "https://dashscope.aliyuncs.com/api/v1/deployments/auto-model-Ab12Cd34" \
    --header "Authorization: Bearer ${DASHSCOPE_API_KEY}" \
    --header 'Content-Type: application/json'
```

### 请求参数 <span id="h2-mr-detail-params" />

<table style={{ display: "table", tableLayout: "fixed", width: "100%" }}><colgroup><col style={{ width: "15.98%" }} /><col style={{ width: "7.99%" }} /><col style={{ width: "12.03%" }} /><col style={{ width: "9.96%" }} /><col style={{ width: "54.04%" }} /></colgroup><thead><tr><th><p><strong>参数</strong></p></th><th><p><strong>类型</strong></p></th><th><p><strong>传参方式</strong></p></th><th><p><strong>必选</strong></p></th><th><p><strong>说明</strong></p></th></tr></thead><tbody><tr><td><p>deployed\_model</p></td><td><p>String</p></td><td><p>path</p></td><td><p>是</p></td><td><p>部署实例 ID，可通过创建智能路由服务或列举智能路由服务获取。</p></td></tr></tbody></table>

### 响应示例&参数 <span id="h2-mr-detail-resp" />

响应参数与创建智能路由服务一致，另在 `routing_config` 中额外返回 `offline_model_ids`（当前路由版本的已下线模型 ID 集合，仅详情接口返回）：

```json expandable
{
    "request_id": "<request-id>",
    "output": {
        "name": "my-router",
        "deployed_model": "auto-model-Ab12Cd34",
        "model_name": "auto-model",
        "status": "RUNNING",
        "workspace_id": "llm-8v53e*******",
        "charge_type": "post_paid",
        "creator": "16542902******",
        "modifier": "16542902******",
        "gmt_create": "2026-01-15T10:00:00",
        "gmt_modified": "2026-01-15T10:30:00",
        "plan": "mr",
        "routing_config": {
            "route_model_version": "model-router-20261210",
            "strategy": "EFFECT_FIRST",
            "candidate_model_ids": ["qwen4-max", "qwen3.8-flash"],
            "offline_model_ids": []
        }
    }
}
```

## 编辑路由配置 <span id="h2-mr-update" />

```bash
PUT https://dashscope.aliyuncs.com/api/v1/deployments/{deployed_model}/update
```

<Note>
  仅当服务状态为 `RUNNING` 时可调用，其他状态返回 OperationDenied 错误。`routing_config` 三个字段必填，为完整替换而非局部更新；切换 `route_model_version` 时版本与其路由由服务端原子切换，保存成功后详情与线上推理同步使用新版本，保存失败时原配置整体保持不变。
</Note>

### 请求示例 <span id="h2-mr-update-req" />

```bash
curl -X PUT "https://dashscope.aliyuncs.com/api/v1/deployments/auto-model-Ab12Cd34/update" \
    --header "Authorization: Bearer ${DASHSCOPE_API_KEY}" \
    --header 'Content-Type: application/json' \
    --data '{
    "routing_config": {
        "route_model_version": "model-router-20261210",
        "strategy": "COST_FIRST",
        "candidate_model_ids": ["qwen4-max", "qwen3.8-flash"]
    }
}'
```

### 请求参数 <span id="h2-mr-update-params" />

<table style={{ display: "table", tableLayout: "fixed", width: "100%" }}><colgroup><col style={{ width: "20.74%" }} /><col style={{ width: "11.13%" }} /><col style={{ width: "13.73%" }} /><col style={{ width: "10.77%" }} /><col style={{ width: "43.63%" }} /></colgroup><thead><tr><th><p><strong>参数</strong></p></th><th><p><strong>类型</strong></p></th><th><p><strong>传参方式</strong></p></th><th><p><strong>必选</strong></p></th><th><p><strong>说明</strong></p></th></tr></thead><tbody><tr><td><p>deployed\_model</p></td><td><p>String</p></td><td><p>path</p></td><td><p>是</p></td><td><p>部署实例 ID。</p></td></tr><tr><td><p>routing\_config</p></td><td><p>Object</p></td><td><p>body</p></td><td><p>是</p></td><td><p>完整替换后的路由配置，字段与创建智能路由服务相同：<code>route\_model\_version</code>、<code>strategy</code>、<code>candidate\_model\_ids</code>，三个字段全部必填。</p></td></tr></tbody></table>

本接口只编辑路由配置，不修改服务名称（智能路由暂不支持改名），不支持同时修改其他字段。更新成功后可重新查询详情确认配置。

### 响应示例&参数 <span id="h2-mr-update-resp" />

响应为更新后的部署详情，参数与查询智能路由服务详情一致。

## 删除智能路由服务 <span id="h2-mr-delete" />

```bash
DELETE https://dashscope.aliyuncs.com/api/v1/deployments/{deployed_model}
```

智能路由服务可从 `RUNNING` 状态直接删除（删除响应中 `status` 为 `DELETED`），删除后列表与详情不再返回该资源，`deployed_model` 不复用，需重新创建。

### 请求示例 <span id="h2-mr-delete-req" />

```bash
curl -X DELETE "https://dashscope.aliyuncs.com/api/v1/deployments/auto-model-Ab12Cd34" \
    --header "Authorization: Bearer ${DASHSCOPE_API_KEY}" \
    --header 'Content-Type: application/json'
```

### 请求参数 <span id="h2-mr-delete-params" />

<table style={{ display: "table", tableLayout: "fixed", width: "100%" }}><colgroup><col style={{ width: "20.29%" }} /><col style={{ width: "9.96%" }} /><col style={{ width: "14.36%" }} /><col style={{ width: "11.94%" }} /><col style={{ width: "43.45%" }} /></colgroup><thead><tr><th><p><strong>参数</strong></p></th><th><p><strong>类型</strong></p></th><th><p><strong>传参方式</strong></p></th><th><p><strong>必选</strong></p></th><th><p><strong>说明</strong></p></th></tr></thead><tbody><tr><td><p>deployed\_model</p></td><td><p>String</p></td><td><p>path</p></td><td><p>是</p></td><td><p>部署实例 ID。</p></td></tr></tbody></table>

### 响应示例&参数 <span id="h2-mr-delete-resp" />

响应为删除前的部署详情（`status` 为 `DELETED`），参数与查询智能路由服务详情一致。

## 异常响应 <span id="h2-mr-errors" />

```json
{
    "request_id": "<request-id>",
    "code": "InvalidParameter",
    "message": "<message>"
}
```

### 响应参数 <span id="h2-mr-errors-params" />

<table style={{ display: "table", tableLayout: "fixed", width: "100%" }}><colgroup><col style={{ width: "32.41%" }} /><col style={{ width: "21.45%" }} /><col style={{ width: "46.14%" }} /></colgroup><thead><tr><th><p><strong>参数</strong></p></th><th><p><strong>类型</strong></p></th><th><p><strong>说明</strong></p></th></tr></thead><tbody><tr><td><p>request\_id</p></td><td><p>String</p></td><td><p>本次请求的系统生成 ID。</p></td></tr><tr><td><p>code</p></td><td><p>String</p></td><td><p>错误码，标识错误类型。</p></td></tr><tr><td><p>message</p></td><td><p>String</p></td><td><p>错误详情，用于问题排查，请勿依赖其文本做业务分支。</p></td></tr></tbody></table>

### 常见错误 <span id="h2-mr-errors-codes" />

<table style={{ display: "table", tableLayout: "fixed", width: "100%" }}><colgroup><col style={{ width: "25.04%" }} /><col style={{ width: "74.96%" }} /></colgroup><thead><tr><th><p><strong>错误码</strong></p></th><th><p><strong>场景</strong></p></th></tr></thead><tbody><tr><td><p>InvalidParameter</p></td><td><p>参数错误，如缺少必填字段、候选模型为空或不属于所选版本、策略不属于所选路由模型版本的支持范围、服务名称非法。</p></td></tr><tr><td><p>AccessDenied</p></td><td><p>无权限或缺少有效用户身份。</p></td></tr><tr><td><p>NotFound</p></td><td><p>指定的部署不存在。</p></td></tr><tr><td><p>Conflict</p></td><td><p>服务名称重复或并发冲突。</p></td></tr><tr><td><p>QuotaLimit</p></td><td><p>配额限制。</p></td></tr><tr><td><p>OperationDenied</p></td><td><p>当前状态不允许操作，如非 RUNNING 状态编辑路由配置。</p></td></tr><tr><td><p>UnsupportedOperation</p></td><td><p>不支持的操作，如扩缩容、启停、限流配置等算力类操作。</p></td></tr><tr><td><p>InternalError</p></td><td><p>内部错误。</p></td></tr><tr><td><p>ResponseTimeout</p></td><td><p>响应超时。</p></td></tr></tbody></table>
