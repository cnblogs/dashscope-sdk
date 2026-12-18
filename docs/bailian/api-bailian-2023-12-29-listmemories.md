> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# ListMemories - 获取长期记忆体列表

> 获取指定业务空间下一个或多个长期记忆体的详细信息。

<meta property="og:title" content="ListMemories - 获取长期记忆体列表" />

## 接口说明 <span id="api-detail-51" />

- 分页查询首页时，仅需设置MaxResults以限制返回信息的条目数，返回结果中的NextToken将作为查询后续页的凭证。查询后续页时，将NextToken参数设置为上一次返回结果中获取到的NextToken作为查询凭证（如果NextToken为空，表示结果已经完全返回，不需要再请求），并设置MaxResults限制返回条目数。
- 本接口具有幂等性。

<strong>限流说明：</strong> 请确保两次请求间隔至少 1 秒，否则可能触发系统限流。如遇限流，请稍后重试。

## 调试 <span id="api-detail-23" />

您可以在OpenAPI Explorer中直接运行该接口，免去您计算签名的困扰。运行成功后，OpenAPI Explorer可以自动生成SDK代码示例。

[调试](https://api.aliyun.com/api/bailian/2023-12-29/ListMemories)

## 授权信息 <span id="api-detail-32" />

下表是API对应的授权信息，可以在RAM权限策略语句的`Action`元素中使用，用来给RAM用户或RAM角色授予调用此API的权限。具体说明如下：

- 操作：是指具体的权限点。
- 访问级别：是指每个操作的访问级别，取值为写入（Write）、读取（Read）或列出（List）。
- 资源类型：是指操作中支持授权的资源类型。具体说明如下：

  - 对于必选的资源类型，用前面加 \* 表示。
  - 对于不支持资源级授权的操作，用`全部资源`表示。
- 条件关键字：是指云产品自身定义的条件关键字。
- 关联操作：是指成功执行操作所需要的其他权限。操作者必须同时具备关联操作的权限，操作才能成功。

<table><thead><tr><th>操作</th><th>访问级别</th><th>资源类型</th><th>条件关键字</th><th>关联操作</th></tr></thead><tbody><tr><td><span>sfm:ListMemories</span></td><td><span>list</span></td><td><div><div><span>\*</span><span>全部资源</span></div><div><code>\*</code></div></div></td><td><ul>无</ul></td><td>无</td></tr></tbody></table>

## 接口 <span id="api-detail-53" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/\{workspaceId}/memories</code><span className="rkb-api-meta">HTTP/1.1</span></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="api-detail-36" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>workspaceId</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          <p>长期记忆体所属的业务空间 ID。获取方式请参见<a href="/zh/model-studio/use-workspace">如何使用业务空间</a>。</p>

          <div className="rkb-api-meta">示例值：<code>llm-xxxxxxxxxxxx</code></div>
        </div>
      </div>

      ## 查询参数 <span id="api-detail-36-query" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>maxResults</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          <p>分页查询时每页行数。取值范围\[1-50]。</p> <p>默认值： 当不设置值时，默认值为 10。</p>

          <div className="rkb-api-meta">示例值：<code>10</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>nextToken</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          <p>查询凭证（Token），取值为上一次 API 调用返回的 NextToken 参数值。</p>

          <div className="rkb-api-meta">示例值：<code>dc270401186b433f975d7e1faaa3xxxx</code></div>
        </div>
      </div>

      ## 响应字段 <span id="api-detail-41" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><span className="rkb-api-type">object</span></div>

          <p>Schema of Response</p>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>maxResults</code><span className="rkb-api-type">integer</span></div>

          <p>分页查询时每页长期记忆体的数量。</p>

          <div className="rkb-api-meta">示例值：<code>10</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memories</code><span className="rkb-api-type">array\<object></span></div>

          <p>长期记忆体列表。</p>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>MemoryList</code><span className="rkb-api-type">object</span></div>

          <p>长期记忆体对象。</p>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span></div>

          <p>长期记忆体的描述信息。</p>

          <div className="rkb-api-meta">示例值：<code>我的大模型应用\$APP\_ID关于A用户的长期记忆体</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memoryId</code><span className="rkb-api-type">string</span></div>

          <p>长期记忆体 ID。</p>

          <div className="rkb-api-meta">示例值：<code>3fc531f4519444beaafffa4538f6xxxx</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>nextToken</code><span className="rkb-api-type">string</span></div>

          <p>本次调用返回的查询凭证值。</p>

          <div className="rkb-api-meta">示例值：<code>dc270401186b433f975d7e1faaa3xxxx</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>requestId</code><span className="rkb-api-type">string</span></div>

          <p>请求 ID。</p>

          <div className="rkb-api-meta">示例值：<code>6a71f2d9-f1c9-913b-818b-11402910xxxx</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>totalCount</code><span className="rkb-api-type">integer</span></div>

          <p>返回结果的总条数。</p>

          <div className="rkb-api-meta">示例值：<code>105</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>workspaceId</code><span className="rkb-api-type">string</span></div>

          <p>长期记忆体列表所属的业务空间 ID。</p>

          <div className="rkb-api-meta">示例值：<code>llm-xxxxxxxxxxxx</code></div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="api-detail-1" />

      正常返回示例

      `JSON`格式

      ```
      {
        "maxResults": 10,
        "memories": [
          {
            "description": "我的大模型应用$APP_ID关于A用户的长期记忆体",
            "memoryId": "3fc531f4519444beaafffa4538f6xxxx"
          }
        ],
        "nextToken": "dc270401186b433f975d7e1faaa3xxxx",
        "requestId": "6a71f2d9-f1c9-913b-818b-11402910xxxx\n",
        "totalCount": 105,
        "workspaceId": "llm-xxxxxxxxxxxx\n"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h2-url-6" />

<table><thead><tr><th>HTTP status code</th><th>错误码</th><th>错误信息</th><th>描述</th></tr></thead><tbody><tr><td><span>400</span></td><td><span>Memory.MaxResultsInvalid</span></td><td><span>Input parameter maxResults is invalid.</span></td><td><span>入参maxResults是无效的</span></td></tr><tr><td><span>400</span></td><td><span>Memory.NextTokenInvalid</span></td><td><span>Input parameter nextToken is invalid.</span></td><td><span>入参nextToken是无效的。</span></td></tr><tr><td><span>404</span></td><td><span>Memory.MemoryIdNotFound</span></td><td><span>Memory Id not exist or is not authorized.</span></td><td><span>memoryId 未找到</span></td></tr><tr><td><span>500</span></td><td><span>Memory.InternalError</span></td><td><span>Memory service inner exception.</span></td><td><span>长期记忆服务内部异常。</span></td></tr></tbody></table>

访问[错误中心](https://api.aliyun.com/document/bailian/2023-12-29/errorCode)查看更多错误码。
