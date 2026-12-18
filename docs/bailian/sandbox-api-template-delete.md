> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 删除模版

> 删除指定模版。若该模版仍存在运行中或暂停中的实例，接口返回 409 拒绝删除。

<meta property="og:title" content="删除模版" />

## 前提 <span id="h-sbxapi-tpl-delete-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-tpl-delete-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>/templates/\{templateCode}</code></div>

  删除指定模版。存在活跃实例时禁止删除：若该模版仍存在运行中或暂停中的实例，接口返回 409 拒绝删除，需先释放这些实例后再删除模版。删除成功无响应体。

  <Note>
    MANAGED 模版同样遵守关联实例校验，不会因为全托管而自动删除实例。全托管沙箱最长运行 7 天；7 天内未手动暂停或恢复实例时，到期自动释放。删除模版不能替代释放实例；不再使用时，可手动调用释放沙箱接口回收实例。
  </Note>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sbxapi-tpl-delete-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>templateCode</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          模版唯一 code
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-tpl-delete-resp" />

      删除成功返回 204，无响应体。

      模版仍存在活跃实例时返回 409，需先释放关联实例。错误响应体字段如下：

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>code</code><span className="rkb-api-type">integer</span></div>

          错误码
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>message</code><span className="rkb-api-type">string</span></div>

          错误信息，保留 `sandboxId` 与 `sandboxInstanceId`，例如 `template has running or paused sandbox instance, sandboxId=xxx, sandboxInstanceId=sbx-xxx`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>requestID</code><span className="rkb-api-type">string</span></div>

          请求 ID
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-tpl-delete-eg" />

      <CodeGroup>
        ```bash curl
        curl -X DELETE "$BASE_URL/templates/your-template-id" \
          -H "Authorization: Bearer $BAILIAN_API_KEY"
        ```

        ```java Java
        client.templates().delete("your-template-id");
        ```

        ```python Python
        client.templates.delete("your-template-id")
        ```
      </CodeGroup>

      客户端初始化见[SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/sandbox`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。
    </div>
  </div>
</div>
