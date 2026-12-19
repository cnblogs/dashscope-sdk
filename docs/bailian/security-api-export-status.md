> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询导出状态

> 查询导出任务状态与下载链接。仅 export_status 为 success 且 link 非空时可下载。

<meta property="og:title" content="查询导出状态" />

## 前提 <span id="h-secapi-exportstatus-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/security-api-overview)。

## 接口 <span id="h-secapi-exportstatus-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/export\_status</code></div>

  查询导出任务状态与下载链接。仅 `export_status` 为 `success` 且 `link` 非空时可下载。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 查询参数 <span id="h-secapi-exportstatus-params" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>export\_id</code><span className="rkb-api-type">integer</span><span className="rkb-api-required">必填</span></div>

          导出任务 ID，取自导出告警接口返回值
        </div>
      </div>

      ## 响应字段 <span id="h-secapi-exportstatus-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>export\_status</code><span className="rkb-api-type">string</span></div>

          `init` / `exporting` / `success`。仅 `success` 且 `link` 非空时可下载
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>progress</code><span className="rkb-api-type">integer</span></div>

          导出进度百分比，0-100
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>current\_count</code><span className="rkb-api-type">integer</span></div>

          当前已导出条数
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>total\_count</code><span className="rkb-api-type">integer</span></div>

          导出任务记录总数
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>link</code><span className="rkb-api-type">string</span></div>

          Excel 下载链接，任务未完成或失败时为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>message</code><span className="rkb-api-type">string</span></div>

          结果提示，成功时固定为 `success`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-secapi-exportstatus-eg" />

      ```bash
      curl -X GET "$BASE_URL/export_status?export_id=131231" \
        -H "Authorization: Bearer $BAILIAN_API_KEY"
      ```

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/security`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-secapi-exportstatus-resp-eg" />

      ```json
      {
        "success": true,
        "data": {
          "export_status": "exporting",
          "progress": 20,
          "current_count": 20,
          "total_count": 100,
          "link": null,
          "message": null
        }
      }
      ```
    </div>
  </div>
</div>
