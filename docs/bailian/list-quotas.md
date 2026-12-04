> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询模型限额

> 查询模型的账号级和业务空间级限流配额，包括请求频率、用量及异步任务排队和并发限制，支持按模型名称或模型 ID 筛选及分页查询。

<meta property="og:title" content="查询模型限额" />

<style>/\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   font-size: 14px;   line-height: 1.75;   color: inherit; } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start;   scrollbar-gutter: stable;   overscroll-behavior: contain; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } .rkb-api .rkb-api-examples pre \{ max-height: none; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } .rkb-api .rkb-api-examples \[data-component-part="code-block-root"] \{   height: auto !important;   max-height: none !important; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);     max-height: calc(100vh - var(--rkb-api-top) - 24px);     max-height: calc(100dvh - var(--rkb-api-top) - 24px);     overflow: auto;   } } @media (max-height: 500px) \{   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } } @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; } }</style>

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

              账号级别限流，即该模型在当前账号下的总限流上限。可能为 `null`；非 `null` 时包含以下字段。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>request\_limit</code><span className="rkb-api-type">Number</span></div>

                  <p>请求频率限制值。</p>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>request\_limit\_period</code><span className="rkb-api-type">Number</span></div>

                  <p>请求限流的时间周期，单位秒。值为 <code>60</code> 表示每分钟（RPM），值为 <code>1</code> 表示每秒（QPS）。</p>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>usage\_limit</code><span className="rkb-api-type">Number</span></div>

                  <p>用量限制数。值为 <code>null</code> 表示无用量限制。</p>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>usage\_limit\_field</code><span className="rkb-api-type">String</span></div>

                  <p>用量限制类型，如 <code>total\_tokens</code>。</p>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>usage\_limit\_period</code><span className="rkb-api-type">Number</span></div>

                  <p>用量限制的时间周期，单位秒。</p>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>async\_user\_queue\_limit</code><span className="rkb-api-type">Number</span></div>

                  <p>异步任务排队数上限。</p>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>async\_user\_concurrency\_limit</code><span className="rkb-api-type">Number</span></div>

                  <p>异步任务最大并发数。</p>
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>workspace\_limit</code><span className="rkb-api-type">Object</span></div>

              <p>业务空间级别限流。您可以为每个业务空间单独设置限流，但所有业务空间的总限流不能超过 <code>model\_limit</code>。值为 <code>null</code> 表示未设置业务空间级别限制。包含的字段与 <code>model\_limit</code> 相同。</p>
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
