> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 上传 File

> 使用 multipart/form-data 上传单个文件，最大 50 MB。上传后进入安全审核，available 状态才可挂载或作为消息内容。

<meta property="og:title" content="上传 File" />

## 前提 <span id="h-fu-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 配额与限制 <span id="h-fu-quota" />

- 单个工作空间下文件总容量上限为 <strong>100 GB</strong>。
- 文件保存时效为 <strong>30 天</strong>，超过 30 天的文件不保证可用，可能被自动清理。需要长期保留请定期重新上传。
- 通过该接口直传的单个文件最大 <strong>50 MB</strong>。

## 接口 <span id="h-fu-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/files</code></div>

  使用 `multipart/form-data` 编码。`filename` 自动从表单部分获取，`mime_type` 由服务端检测。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-fu-dto" />

        响应为 File 对象。字段如下：

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          文件 ID，格式 `file_<24位字母数字>`（如 `file_xxx`）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 `file`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>filename</code><span className="rkb-api-type">string</span></div>

          文件名（自上传时表单部分解析得到）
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

          是否支持下载。当前接口直传与会话沙箱拷贝均为 `false`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          安全审核状态：`available`（通过，可挂载） / `checking`（审核中） / `rejected`（内容未通过） / `type_rejected`（类型不支持）。新上传文件默认 `checking`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

          上传时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>requestId</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识。Python SDK 中对应属性为 `request_id`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-fu-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/files" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -F "file=@./sales_2025.csv"
        ```

        ```python Python SDK
        import os
        import dashscope

        client = dashscope.Client(api_key=os.getenv('DASHSCOPE_API_KEY'))

        # 上传文件（purpose='fine-tune' 用于微调训练文件，purpose='inference' 用于推理临时文件）
        result = client.files.upload(
            file_path='sales_2025.csv',
            purpose='fine-tune',
        )
        print(result.file_id, result.name)
        ```

        ```java Java
        AgentStudioFile file = client.files().upload(Paths.get("sales_2025.csv"), "text/csv");
        System.out.println(file.getId());
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-fu-resp" />

      ```json
      {
        "id": "file_xxx",
        "type": "file",
        "filename": "sales_2025.csv",
        "downloadable": false,
        "mime_type": "text/csv",
        "size_bytes": 524288,
        "status": "checking",
        "created_at": "2026-06-16T14:51:39+08:00",
        "requestId": "xxx"
      }
      ```
    </div>
  </div>
</div>

## 作用域 <span id="h-fu-scope" />

普通上传返回的文件无 `scope` 字段（默认工作空间共享）；当文件被挂载到会话沙箱时，服务端会做内部拷贝并生成新的 `file_id`，该副本的元数据中带 `scope: {"type": "session", "id": "sesn_..."}`，仅对应会话可见。
