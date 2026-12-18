> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 运行时挂载文件

> 在会话运行期间动态挂载一个文件。服务端会将文件复制一份内部副本，并把挂载路径加上 /mnt/session/uploads/ 前缀。此操作不产生会话事件。

<meta property="og:title" content="运行时挂载文件" />

## 前提 <span id="h-create-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

<Note>
  仅文件支持运行时挂载；Git 仓库和记忆库只能在创建会话时绑定。
</Note>

## 接口 <span id="h-create-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/sessions/{session_id}/resources</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-create-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          会话 ID，格式 sesn\_\<ULID>
        </div>
      </div>

      <div className="rkb-api-group">
        ## 请求体 <span id="h-create-req" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          资源类型，固定为 file
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>file\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          已上传的文件 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mount\_path</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          挂载路径，以 /uploads 开头
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-create-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/sessions/sesn_xxx/resources" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "type": "file",
            "file_id": "file_xxx",
            "mount_path": "/uploads/workspace/late.csv"
          }'
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-create-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          资源 ID，格式 sesrsc\_\<ULID>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          资源类型，固定为 file
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>file\_id</code><span className="rkb-api-type">string</span></div>

          内部副本的文件 ID，与请求中的 file\_id 不同
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mount\_path</code><span className="rkb-api-type">string</span></div>

          会话内的完整挂载路径
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

          创建时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">string</span></div>

          最近更新时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-create-resp" />

      ```json
      {
        "id": "sesrsc_xxx",
        "type": "file",
        "file_id": "file_xxx",
        "mount_path": "/mnt/session/uploads/workspace/late.csv",
        "created_at": "2026-05-28T08:25:00Z",
        "updated_at": "2026-05-28T08:25:00Z",
        "request_id": "xxx"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-create-err" />

错误码见 [Managed Agent API 错误码](/zh/model-studio/managed-agents-api-errors)。
