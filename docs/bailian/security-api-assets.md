> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询 Agent 资产

> 按业务空间统计 Agent 及其挂载资源数量。以 Agent 为中心：各项为挂载到 Agent 上的资源数（去重）。

<meta property="og:title" content="查询 Agent 资产" />

## 前提 <span id="h-secapi-assets-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/security-api-overview)。

## 接口 <span id="h-secapi-assets-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/asset\_summary</code></div>

  按业务空间统计 Agent 及其挂载资源数量，无入参。以 Agent 为中心：各项为挂载到 Agent 上的资源数（去重）。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 响应字段 <span id="h-secapi-assets-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent\_count</code><span className="rkb-api-type">integer</span></div>

          Agent 总数（Managed Agent 与 Agent 1.0/2.0 之和）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">integer</span></div>

          挂载的模型数（去重）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>tool</code><span className="rkb-api-type">integer</span></div>

          挂载的 MCP 工具数（去重）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skill</code><span className="rkb-api-type">integer</span></div>

          挂载的技能数（去重，仅 Managed Agent 支持）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>knowledge\_base</code><span className="rkb-api-type">integer</span></div>

          挂载的知识库数（去重，仅 Agent 1.0/2.0）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory</code><span className="rkb-api-type">integer</span></div>

          挂载的记忆库数（去重，仅 Agent 1.0/2.0）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>channel</code><span className="rkb-api-type">integer</span></div>

          发布渠道数（排除已删除、已过期）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>network</code><span className="rkb-api-type">integer</span></div>

          联网搜索种类数（按模型去重，仅 `enable_web_search=true` 计入）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>identity</code><span className="rkb-api-type">integer</span></div>

          人设种类数（按名称去重）
        </div>
      </div>

      <Note>
        取不到的字段返回 `null`，不返回 0。
      </Note>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-secapi-assets-eg" />

      ```bash
      curl -X GET "$BASE_URL/asset_summary" \
        -H "Authorization: Bearer $BAILIAN_API_KEY"
      ```

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/security`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-secapi-assets-resp-eg" />

      ```json
      {
        "success": true,
        "data": {
          "agent_count": 42,
          "model": 7,
          "tool": 13,
          "skill": 5,
          "knowledge_base": 3,
          "memory": 2,
          "channel": 8,
          "network": 2,
          "identity": 4
        }
      }
      ```
    </div>
  </div>
</div>
