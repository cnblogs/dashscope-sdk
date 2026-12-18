> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Skill

> 分页查询自定义和官方 Skill，支持按来源和关键词筛选。

<meta property="og:title" content="列出 Skill" />

## 接口 <span id="h-skill-list-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/api/v1/skills</code></div>

  分页查询自定义和官方 Skill。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 查询参数 <span id="h-skill-list-params" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          `OFFICIAL` 或 `CUSTOMER`，区分大小写；不传时同时查询两类
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>keywords</code><span className="rkb-api-type">string</span></div>

          关键词，去除首尾空白后为空则忽略
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>pageNo</code><span className="rkb-api-type">integer</span></div>

          页码，最小 1

          <div className="rkb-api-meta">默认值：<code>1</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>pageSize</code><span className="rkb-api-type">integer</span></div>

          单页条数，取值范围 1 到 100

          <div className="rkb-api-meta">默认值：<code>20</code></div>
        </div>
      </div>

      - `type=OFFICIAL`：仅返回未删除且 `active` 的官方 Skill。
      - `type=CUSTOMER`：返回主账号和工作空间下未删除的自定义 Skill，包含 `checking` 和 `rejected` 状态。
      - 不传 `type`：一次返回官方和自定义两类 Skill，`total` 为两类合计。

      ## 响应字段 <span id="h-skill-list-response" />

      `data` 为分页对象，`items` 每项为 `SkillDTO`。

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>items</code><span className="rkb-api-type">array\<SkillDTO></span></div>

          当前页 Skill 列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>total</code><span className="rkb-api-type">long</span></div>

          命中总数
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page\_no</code><span className="rkb-api-type">integer</span></div>

          当前页码
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page\_size</code><span className="rkb-api-type">integer</span></div>

          单页条数
        </div>
      </div>

      无数据时 `items` 为空数组，`total` 为 0。
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-skill-list-example" />

      ```bash curl
      # 官方和自定义混合
      curl "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/skills?pageNo=1&pageSize=20" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY"

      # 仅自定义，按关键词搜索
      curl "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/skills?type=CUSTOMER&keywords=pdf&pageNo=1&pageSize=20" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY"
      ```

      ## 响应示例

      ```json JSON
      {
        "success": true,
        "error_code": null,
        "error_msg": null,
        "data": {
          "items": [
            {
              "id": "skill_abc123",
              "display_name": "My Custom Skill",
              "display_description": "描述",
              "source": "customer",
              "status": "active",
              "latest_version": "1.2",
              "classification": null,
              "meta_info": null,
              "created_at": "2026-06-15T08:23:11Z",
              "updated_at": "2026-06-15T08:23:11Z"
            }
          ],
          "total": 35,
          "page_no": 1,
          "page_size": 20
        },
        "request_id": "15a89d4c-f142-4e00-a9f7-b088442417c9"
      }
      ```

      <Note>
        列表数据异步更新。新建、删除或状态变化后，列表可能短暂未反映最新状态；以[获取 Skill](/zh/model-studio/skill-api/skill/get)的结果为准。
      </Note>
    </div>
  </div>
</div>

## 错误码 <span id="h-skill-list-errors" />

| HTTP 状态码 | error\_code            | 说明                                                                    |
| -------- | ---------------------- | --------------------------------------------------------------------- |
| 401      | WORKSPACE\_ID\_ILLEGAL | 身份信息缺失或无效                                                             |
| 400      | INVALID\_PARAMETER     | `type` 不是 `OFFICIAL` 或 `CUSTOMER`；`pageNo` 或 `pageSize` 非整数、越界或超出分页范围 |
| 500      | SYSTEM\_ERROR          | 查询失败或服务内部错误                                                           |
