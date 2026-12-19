> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询 File

> 返回文件元数据（不含内容），常用于确认上传后的安全审核 status 是否已转为 available。

<meta property="og:title" content="查询 File" />

## 前提 <span id="h-fg-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-fg-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/files/{file_id}</code></div>

  返回文件元数据（`filename`、`size_bytes`、`mime_type`、`created_at`、`status`），不含内容。`scope` 字段仅在会话沙箱内部拷贝上返回。

  ## 状态说明 <span id="h-fg-status" />

  `status` 表示安全审核结果，取值：`available`（审核通过，可挂载到会话）、`checking`（审核中）、`rejected`（内容未通过审核）、`type_rejected`（文件类型不支持）。仅 `available` 状态的文件可被挂载到会话或作为消息内容引用。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-fg-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>file\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          文件 ID，格式 `file_<24位字母数字>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 响应字段 <span id="h-fg-dto" />

        响应为 File 对象。字段如下：

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          文件 ID，格式如 `file_kyu8k8lut4d4x47ii7qf92yk`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 `file`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>filename</code><span className="rkb-api-type">string</span></div>

          文件名
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mime\_type</code><span className="rkb-api-type">string</span></div>

          服务端检测的 MIME 类型
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>size\_bytes</code><span className="rkb-api-type">int</span></div>

          文件大小，单位字节
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>downloadable</code><span className="rkb-api-type">bool</span></div>

          是否支持下载，当前接口直传与会话沙箱拷贝均为 `false`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          安全审核状态：`available` / `checking` / `rejected` / `type_rejected`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>scope</code><span className="rkb-api-type">object</span></div>

          仅会话沙箱内部拷贝返回，结构 `{"type": "session", "id": "sesn_..."}`；普通上传文件不返回该字段
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

          上传时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>requestId</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-fg-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/files/file_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python SDK
        import os
        import dashscope

        client = dashscope.Client(api_key=os.getenv('DASHSCOPE_API_KEY'))

        # 查询文件信息（返回文件元数据，不含内容）
        result = client.files.get('file-xxx')
        print(result.file_id, result.name, result.size)
        ```

        ```java Java
        AgentStudioFile f = client.files().retrieve("file_xxx");
        System.out.println(f.getFilename() + " " + f.getSizeBytes());
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-fg-resp" />

      ```json
      {
        "id": "file_xxx",
        "type": "file",
        "filename": "sales_2025.csv",
        "downloadable": false,
        "mime_type": "text/csv",
        "size_bytes": 524288,
        "status": "available",
        "created_at": "2026-06-16T14:51:39+08:00",
        "requestId": "xxx"
      }
      ```
    </div>
  </div>
</div>
