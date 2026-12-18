> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 File

> 分页列出工作空间下的文件，按 created_at 倒序返回。可通过 scope_id 仅列出某会话沙箱内的文件。

<meta property="og:title" content="列出 File" />

## 前提 <span id="h-fl-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-fl-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/files</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 查询参数 <span id="h-fl-q" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">int</span><span className="rkb-api-optional">默认 20</span></div>

          每页数量，最大 100
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">默认 —</span></div>

          首次不传，后续传上一次响应的 `next_page`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>scope\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">默认 —</span></div>

          传入会话 ID，仅返回该会话沙箱内的文件
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-fl-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/files?limit=20" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python SDK
        import os
        import dashscope

        client = dashscope.Client(api_key=os.getenv('DASHSCOPE_API_KEY'))

        # 列出已上传的文件（page_no 为页码，page_size 为每页数量）
        result = client.files.list(page_no=1, page_size=10)
        print(result.files)
        ```

        ```java Java
        CursorPage<AgentStudioFile> page = client.files().list(
            FileListParam.builder().limit(20).build());
        for (AgentStudioFile f : page.getData()) {
            System.out.println(f.getId() + " " + f.getFilename() + " " + f.getSizeBytes());
        }
        ```
      </CodeGroup>
    </div>
  </div>
</div>

## 响应示例 <span id="h-fl-resp" />

```json
{
  "data": [
    {
      "id": "file_xxx",
      "type": "file",
      "filename": "sales_2025.csv",
      "downloadable": false,
      "mime_type": "text/csv",
      "size_bytes": 524288,
      "status": "available",
      "created_at": "2026-06-16T14:51:39+08:00"
    },
    {
      "id": "file_xxx",
      "type": "file",
      "filename": "demo.png",
      "downloadable": false,
      "mime_type": "image/png",
      "size_bytes": 102400,
      "status": "checking",
      "created_at": "2026-06-16T14:48:02+08:00"
    }
  ],
  "next_page": "xxx",
  "requestId": "xxx"
}
```

响应包含 `data`（File 对象数组）与 `next_page`。File 对象字段如下：

<div className="rkb-api">
  <div className="rkb-api-fields">
    <div className="rkb-api-group">
      ## 响应字段 <span id="h-fl-resp-2" />

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array\<File></span></div>

        File 对象数组

        <Accordion title="data[] File 对象字段">
          <div className="rkb-api-children">
            <span id="h-fl-dto" />

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              文件 ID，格式 `file_<24位字母数字>`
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
              <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

              上传时间，ISO 8601
            </div>
          </div>
        </Accordion>
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>next\_page</code><span className="rkb-api-type">string / null</span></div>

        下一页游标；无更多数据时不返回或为 `null`
      </div>

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>requestId</code><span className="rkb-api-type">string</span></div>

        本次请求的唯一标识
      </div>
    </div>
  </div>
</div>
