> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# CreateMemoryNode - 创建记忆片段

> 创建记忆片段。

<meta property="og:title" content="CreateMemoryNode - 创建记忆片段" />

## 调试 <span id="api-detail-23" />

您可以在OpenAPI Explorer中直接运行该接口，免去您计算签名的困扰。运行成功后，OpenAPI Explorer可以自动生成SDK代码示例。

[调试](https://api.aliyun.com/api/bailian/2023-12-29/CreateMemoryNode)

## 授权信息 <span id="api-detail-32" />

下表是API对应的授权信息，可以在RAM权限策略语句的`Action`元素中使用，用来给RAM用户或RAM角色授予调用此API的权限。具体说明如下：

- 操作：是指具体的权限点。
- 访问级别：是指每个操作的访问级别，取值为写入（Write）、读取（Read）或列出（List）。
- 资源类型：是指操作中支持授权的资源类型。具体说明如下：

  - 对于必选的资源类型，用前面加 \* 表示。
  - 对于不支持资源级授权的操作，用`全部资源`表示。
- 条件关键字：是指云产品自身定义的条件关键字。
- 关联操作：是指成功执行操作所需要的其他权限。操作者必须同时具备关联操作的权限，操作才能成功。

<table><thead><tr><th>操作</th><th>访问级别</th><th>资源类型</th><th>条件关键字</th><th>关联操作</th></tr></thead><tbody><tr><td><span>sfm:CreateMemoryNode</span></td><td><span>create</span></td><td><div><div><span>\*</span><span>全部资源</span></div><div><code>\*</code></div></div></td><td><ul>无</ul></td><td>无</td></tr></tbody></table>

## 接口 <span id="api-detail-53" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/\{workspaceId}/memories/\{memoryId}/memoryNodes</code><span className="rkb-api-meta">HTTP/1.1</span></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="api-detail-36" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>workspaceId</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          <p>长期记忆体所属的业务空间 ID。获取方式请参见<a href="/zh/model-studio/use-workspace">如何使用业务空间</a>。</p>

          <div className="rkb-api-meta">示例值：<code>llm-xxxxxxxxxxxx</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memoryId</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          <p>长期记忆体 ID。即 <strong>CreateMemory</strong> 接口返回的<code>memoryId</code>。</p>

          <div className="rkb-api-meta">示例值：<code>6bff4f317a14442fbc9f73d29dbd5fc3</code></div>
        </div>
      </div>

      ## 请求体 <span id="api-detail-36-body" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          <p>记忆片段内容。长度为 1\~200 个字符，支持中文、英文、数字、下划线（\_）、短划线（-）、半角句号（.）和半角冒号（:）。</p>

          <div className="rkb-api-meta">示例值：<code>用户喜欢吃西红柿炒鸡蛋</code></div>
        </div>
      </div>

      ## 响应字段 <span id="api-detail-41" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><span className="rkb-api-type">object</span></div>

          <p>Schema of Response</p>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memoryNodeId</code><span className="rkb-api-type">string</span></div>

          <p>记忆片段 ID。</p>

          <div className="rkb-api-meta">示例值：<code>68de06c95368463a8be4a84efcxxxxxx</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>requestId</code><span className="rkb-api-type">string</span></div>

          <p>请求 ID。</p>

          <div className="rkb-api-meta">示例值：<code>8C56C7AF-xxxx-19CE-B018-E05E1EDCF4C5</code></div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="api-detail-1" />

      正常返回示例

      `JSON`格式

      ```
      {
        "memoryNodeId": "68de06c95368463a8be4a84efcxxxxxx",
        "requestId": "8C56C7AF-xxxx-19CE-B018-E05E1EDCF4C5"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h2-url-6" />

<table><thead><tr><th>HTTP status code</th><th>错误码</th><th>错误信息</th><th>描述</th></tr></thead><tbody><tr><td><span>400</span></td><td><span>Memory.MemoryNodeContentInvalid</span></td><td><span>Memory node content is invalid.</span></td><td><span>长期记忆节点的内容无效</span></td></tr><tr><td><span>404</span></td><td><span>Memory.MemoryIdNotFound</span></td><td><span>Memory Id not exist or is not authorized.</span></td><td><span>memoryId 未找到</span></td></tr><tr><td><span>404</span></td><td><span>Memory.MemoryNodeNotFound</span></td><td><span>MemoryNode not found.</span></td><td><span>长期记忆节点未找到</span></td></tr><tr><td><span>500</span></td><td><span>Memory.InternalError</span></td><td><span>Memory service inner exception.</span></td><td><span>长期记忆服务内部异常。</span></td></tr></tbody></table>

访问[错误中心](https://api.aliyun.com/document/bailian/2023-12-29/errorCode)查看更多错误码。
