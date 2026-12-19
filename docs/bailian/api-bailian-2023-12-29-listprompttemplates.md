> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# ListPromptTemplates - 获取Prompt模板列表

> 获取Prompt模板列表。

<meta property="og:title" content="ListPromptTemplates - 获取Prompt模板列表" />

## 调试 <span id="api-detail-23" />

您可以在OpenAPI Explorer中直接运行该接口，免去您计算签名的困扰。运行成功后，OpenAPI Explorer可以自动生成SDK代码示例。

[调试](https://api.aliyun.com/api/bailian/2023-12-29/ListPromptTemplates)

## 授权信息 <span id="api-detail-32" />

下表是API对应的授权信息，可以在RAM权限策略语句的`Action`元素中使用，用来给RAM用户或RAM角色授予调用此API的权限。具体说明如下：

- 操作：是指具体的权限点。
- 访问级别：是指每个操作的访问级别，取值为写入（Write）、读取（Read）或列出（List）。
- 资源类型：是指操作中支持授权的资源类型。具体说明如下：

  - 对于必选的资源类型，用前面加 \* 表示。
  - 对于不支持资源级授权的操作，用`全部资源`表示。
- 条件关键字：是指云产品自身定义的条件关键字。
- 关联操作：是指成功执行操作所需要的其他权限。操作者必须同时具备关联操作的权限，操作才能成功。

<table><thead><tr><th>操作</th><th>访问级别</th><th>资源类型</th><th>条件关键字</th><th>关联操作</th></tr></thead><tbody><tr><td><span>sfm:ListPromptTemplates</span></td><td><span>list</span></td><td><div><div><span>\*</span><span>全部资源</span></div><div><code>\*</code></div></div></td><td><ul>无</ul></td><td>无</td></tr></tbody></table>

## 接口 <span id="api-detail-53" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/\{workspaceId}/promptTemplates</code><span className="rkb-api-meta">HTTP/1.1</span></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="api-detail-36" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>workspaceId</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          <p>业务空间 Id</p>

          <div className="rkb-api-meta">示例值：<code>llm-xxxxxxxxxxxx</code></div>
        </div>
      </div>

      ## 查询参数 <span id="api-detail-36-query" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          <p>基于模板名称关键字搜索</p>

          <div className="rkb-api-meta">示例值：<code>小红书</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          <p>模板类型，可选值： · System：系统预置模板 · Custom：用户自定义模板</p>

          <div className="rkb-api-meta">示例值：<code>System</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>maxResults</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          <p>最大返回数量</p>

          <div className="rkb-api-meta">示例值：<code>10</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>nextToken</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          <p>由前一次的请求返回，传入时本次查询结果将基于前一次请求结果进行分页</p>

          <div className="rkb-api-meta">示例值：<code>dc270401186b433f975d7e1faaa34e0e</code></div>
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

          <p>最大返回数量</p>

          <div className="rkb-api-meta">示例值：<code>10</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>nextToken</code><span className="rkb-api-type">string</span></div>

          <p>用于实现基于令牌的分页</p>

          <div className="rkb-api-meta">示例值：<code>dc270401186b433f975d7e1faaa34e0e</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>promptTemplates</code><span className="rkb-api-type">array\<object></span></div>

          <p>模板列表</p>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>PromptTemplates</code><span className="rkb-api-type">object</span></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">string</span></div>

          <p>模板内容</p>

          <div className="rkb-api-meta">示例值：<code>请写一篇小红书种草笔记，增加丰富的emoji元素，结尾作总结，并加上相关标签。主题为：$\{theme}</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

          <p>模板名称</p>

          <div className="rkb-api-meta">示例值：<code>小红书文案</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>promptTemplateId</code><span className="rkb-api-type">string</span></div>

          <p>模板 Id</p>

          <div className="rkb-api-meta">示例值：<code>d6935b7efbe34d11b13df9307151cf8c</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          <p>模板类型</p>

          <div className="rkb-api-meta">示例值：<code>"System"</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>variables</code><span className="rkb-api-type">array</span></div>

          <p>模板变量列表</p>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Variables</code><span className="rkb-api-type">string</span></div>

          <p>模板变量</p>

          <div className="rkb-api-meta">示例值：<code>"theme"</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>requestId</code><span className="rkb-api-type">string</span></div>

          <p>请求 Id</p>

          <div className="rkb-api-meta">示例值：<code>FE9B6CBF-47E6-5D76-9C5D-B814DD5AB071</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>totalCount</code><span className="rkb-api-type">integer</span></div>

          <p>数据总数</p>

          <div className="rkb-api-meta">示例值：<code>15</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>workspaceId</code><span className="rkb-api-type">string</span></div>

          <p>业务空间 Id</p>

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
        "nextToken": "dc270401186b433f975d7e1faaa34e0e",
        "promptTemplates": [
          {
            "content": "请写一篇小红书种草笔记，增加丰富的emoji元素，结尾作总结，并加上相关标签。主题为：${theme}",
            "name": "小红书文案\n",
            "promptTemplateId": "d6935b7efbe34d11b13df9307151cf8c",
            "type": "System",
            "variables": [
              "theme"
            ]
          }
        ],
        "requestId": "FE9B6CBF-47E6-5D76-9C5D-B814DD5AB071",
        "totalCount": 15,
        "workspaceId": "llm-xxxxxxxxxxxx\n"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h2-url-6" />

<table><thead><tr><th>HTTP status code</th><th>错误码</th><th>错误信息</th><th>描述</th></tr></thead><tbody><tr><td><span>400</span></td><td><span>PromptTemplate.MaxResultsInvalid</span></td><td><span>Input parameter MaxResults is invalid.</span></td><td><span>输入参数maxResults格式无效。</span></td></tr><tr><td><span>400</span></td><td><span>PromptTemplate.NameInvalid</span></td><td><span>Input parameter Name is invalid.</span></td><td><span>输入参数Name的格式无效。</span></td></tr><tr><td><span>400</span></td><td><span>PromptTemplate.NextTokenInvalid</span></td><td><span>Input parameter NextToken is invalid.</span></td><td><span>入参nextToken是无效的。</span></td></tr><tr><td><span>400</span></td><td><span>PromptTemplate.TypeInvalid</span></td><td><span>Input parameter type is invalid.</span></td><td><span>入参type格式无效。</span></td></tr><tr><td><span>500</span></td><td><span>PromptTemplate.InternalError</span></td><td><span>Prompt template service inner exception.</span></td><td><span>prompt模板服务内部异常</span></td></tr></tbody></table>

访问[错误中心](https://api.aliyun.com/document/bailian/2023-12-29/errorCode)查看更多错误码。
