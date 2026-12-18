> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 删除 File

> 硬删除文件元数据与原始内容，不可恢复。已挂载到会话沙箱的内部拷贝不受影响；新会话无法再挂载该 file_id。

<meta property="og:title" content="删除 File" />

## 前提 <span id="h-fd-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-fd-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>/files/{file_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-fd-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>file\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          文件 ID，格式 `file_<24位字母数字>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 响应字段 <span id="h-fd-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-fd-eg" />

      <CodeGroup>
        ```bash curl
        curl -X DELETE "$AGENTSTUDIO_URL/files/file_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python SDK
        import os
        import dashscope

        client = dashscope.Client(api_key=os.getenv('DASHSCOPE_API_KEY'))

        # 删除文件
        result = client.files.delete('file-xxx')
        print(result.deleted)
        ```

        ```java Java
        client.files().delete("file_xxx");
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-fd-resp" />

      ```json
      {
        "request_id": "xxx"
      }
      ```
    </div>
  </div>
</div>
