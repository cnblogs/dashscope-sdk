> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询模型限额

> 查询模型的账号级和业务空间级限流配额，包括请求频率、用量及异步任务排队和并发限制，支持按模型名称或模型 ID 筛选及分页查询。

<meta property="og:title" content="查询模型限额" />

<span id="前提条件" />

<span id="b1c2d3e4f5a010" />

## 请求说明 <span id="43f31e8630lzd" />

调用时请将 `{WorkspaceId}` 替换为业务空间 ID，并在请求 Header 中设置 `Authorization: Bearer YOUR_API_KEY`，其中 `YOUR_API_KEY` 需替换为在[百炼控制台](https://bailian.console.aliyun.com/cn-beijing/model/settings/api-key)获取的 API Key。

<div className="rkb-api">
  <Tabs>
    <Tab title="华北2（北京）">
      <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code><span>https</span>://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/models/limits</code></div>
    </Tab>

    <Tab title="新加坡">
      <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code><span>https</span>://\{WorkspaceId}.ap-southeast-1.maas.aliyuncs.com/api/v1/models/limits</code></div>
    </Tab>

    <Tab title="中国香港">
      <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code><span>https</span>://\{WorkspaceId}.cn-hongkong.maas.aliyuncs.com/api/v1/models/limits</code></div>
    </Tab>

    <Tab title="日本（东京）">
      <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code><span>https</span>://\{WorkspaceId}.ap-northeast-1.maas.aliyuncs.com/api/v1/models/limits</code></div>
    </Tab>

    <Tab title="德国（法兰克福）">
      <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code><span>https</span>://\{WorkspaceId}.eu-central-1.maas.aliyuncs.com/api/v1/models/limits</code></div>
    </Tab>

    <Tab title="美国（弗吉尼亚）">
      <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code><span>https</span>://dashscope-us.aliyuncs.com/api/v1/models/limits</code></div>
    </Tab>
  </Tabs>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        <span id="请求参数" />

        <span id="b1c2d3e4f5a100" />

        所有参数均通过 Query String 传递。

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">String</span><span className="rkb-api-optional">可选</span></div>

          <p>按模型名称进行模糊搜索。示例：<code>qwen</code></p>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">String</span><span className="rkb-api-optional">可选</span></div>

          <p>按模型 ID 进行精确查询。示例：<code>qwen3.8-max</code></p>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page\_no</code><span className="rkb-api-type">Integer</span><span className="rkb-api-optional">可选</span></div>

          <p>页码，从 1 开始。默认值：<code>1</code>。</p>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page\_size</code><span className="rkb-api-type">Integer</span><span className="rkb-api-optional">可选</span></div>

          <p>每页返回的模型数量。默认值：<code>20</code>。</p>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      <span id="请求示例" />

      <span id="b1c2d3e4f5a300" />

      <Tabs>
        <Tab title="所有模型">
          ```bash
          curl "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/models/limits?page_no=1&page_size=100" \
              --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
              --header "Content-Type: application/json"
          ```
        </Tab>

        <Tab title="指定模型">
          ```bash
          curl "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/models/limits?model=qwen3.8-max" \
              --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
              --header "Content-Type: application/json"
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## 返回说明 <span id="返回参数" /> <span id="b1c2d3e4f5a200" />

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>code</code><span className="rkb-api-type">String | null</span></div>

          <p>错误码。请求成功时为 <code>null</code>。</p>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>message</code><span className="rkb-api-type">String | null</span></div>

          <p>错误信息。请求成功时为 <code>null</code>。</p>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>success</code><span className="rkb-api-type">Boolean</span></div>

          <p>请求是否成功。</p>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">String</span></div>

          <p>请求 ID，用于问题排查。</p>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>output.total</code><span className="rkb-api-type">Number</span></div>

          <p>符合条件的模型总数。</p>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>output.page\_no</code><span className="rkb-api-type">Number</span></div>

          <p>当前页码。</p>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>output.page\_size</code><span className="rkb-api-type">Number</span></div>

          <p>每页条数。</p>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>output.quotas\[]</code><span className="rkb-api-type">Array\[Object]</span></div>

          模型限流配额列表，每个元素为一个模型的限流配额。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">String</span></div>

              <p>模型 ID。</p>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>workspace\_id</code><span className="rkb-api-type">String</span></div>

              <p>业务空间 ID。</p>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>model\_limit</code><span className="rkb-api-type">Object | null</span></div>

              账号级别限流，即该模型在当前账号下的总限流上限。值为 `null` 表示本接口未返回该模型的账号级限流配置，限流额度请参见[限流](/zh/model-studio/rate-limit)；非 `null` 时包含以下字段。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>request\_limit</code><span className="rkb-api-type">Number | null</span></div>

                  <p>请求频率限制值。值为 <code>null</code> 表示不限制请求频率，此时 <code>request\_limit\_period</code> 也为 <code>null</code>。</p>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>request\_limit\_period</code><span className="rkb-api-type">Number | null</span></div>

                  <p>请求限流的时间周期，单位秒。值为 <code>60</code> 表示每分钟（RPM），值为 <code>1</code> 表示每秒（QPS）。值为 <code>null</code> 表示不限制请求频率。</p>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>usage\_limit</code><span className="rkb-api-type">Number | null</span></div>

                  <p>用量限制数。值为 <code>null</code> 表示无用量限制。</p>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>usage\_limit\_field</code><span className="rkb-api-type">String | null</span></div>

                  <p>用量限制类型，如 <code>total\_tokens</code>。<code>usage\_limit</code> 为 <code>null</code> 时，本字段为 <code>null</code>。</p>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>usage\_limit\_period</code><span className="rkb-api-type">Number | null</span></div>

                  <p>用量限制的时间周期，单位秒。<code>usage\_limit</code> 为 <code>null</code> 时，本字段为 <code>null</code>。</p>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>async\_user\_queue\_limit</code><span className="rkb-api-type">Number | null</span></div>

                  <p>异步任务排队数上限。值为 <code>null</code> 表示未设置异步任务排队数上限。</p>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>async\_user\_concurrency\_limit</code><span className="rkb-api-type">Number | null</span></div>

                  <p>异步任务最大并发数。值为 <code>null</code> 表示未设置异步任务并发数上限。</p>
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>workspace\_limit</code><span className="rkb-api-type">Object | null</span></div>

              <p>业务空间级别限流。可以为每个业务空间单独设置限流，但所有业务空间的总限流不能超过 <code>model\_limit</code>。值为 <code>null</code> 表示未设置业务空间级别限制。包含的字段与 <code>model\_limit</code> 相同。</p>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      <span id="返回示例" />

      <span id="b1c2d3e4f5a400" />

      <div className="rkb-api-response-code" style={{ maxHeight: "300px", overflowY: "auto" }}>
        ```json height="300"
        {
            "code": null,
            "message": null,
            "success": true,
            "output": {
                "total": 453,
                "page_no": 1,
                "page_size": 10,
                "quotas": [
                    {
                        "model": "qwen3.8-max",
                        "workspace_id": "llm-8l75168qayuhsr3o",
                        "model_limit": {
                            "request_limit": 500,
                            "request_limit_period": 1,
                            "usage_limit": 500000,
                            "usage_limit_field": "total_tokens",
                            "usage_limit_period": 6,
                            "async_user_queue_limit": null,
                            "async_user_concurrency_limit": null
                        },
                        "workspace_limit": null
                    },
                    {
                        "model": "wan2.6-i2v-flash",
                        "workspace_id": "llm-8l75168qayuhsr3o",
                        "model_limit": {
                            "request_limit": 5,
                            "request_limit_period": 1,
                            "usage_limit": null,
                            "usage_limit_field": null,
                            "usage_limit_period": null,
                            "async_user_queue_limit": 500,
                            "async_user_concurrency_limit": 5
                        },
                        "workspace_limit": null
                    },
                    {
                        "model": "qwen-image-3.0-pro",
                        "workspace_id": "llm-8l75168qayuhsr3o",
                        "model_limit": {
                            "request_limit": 2,
                            "request_limit_period": 60,
                            "usage_limit": 1000000,
                            "usage_limit_field": "total_tokens",
                            "usage_limit_period": 60,
                            "async_user_queue_limit": null,
                            "async_user_concurrency_limit": null
                        },
                        "workspace_limit": null
                    }
                ]
            },
            "request_id": "2043b55f-f0d2-95ee-a449-234e1ee57042"
        }
        ```
      </div>

      以上示例中：

      - `qwen3.8-max`：每秒最多 500 次请求，每 6 秒最多使用 500,000 Token，未设置业务空间级别限制。
      - `wan2.6-i2v-flash`：每秒最多 5 次请求，无用量限制，异步任务最大排队数 500、最大并发数 5。
      - `qwen-image-3.0-pro`：每分钟最多 2 次请求，每分钟最多使用 1,000,000 Token，未设置业务空间级别限制。
    </div>
  </div>
</div>

## 错误码 <span id="b1c2d3e4f5a500" />

如果调用失败，会返回错误信息。更多错误码及解决方法，请参见[错误信息](/zh/model-studio/error-code)。
