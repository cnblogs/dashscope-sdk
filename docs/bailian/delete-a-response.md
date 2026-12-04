> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 删除响应

> 根据 Response ID 删除一个已存储的模型响应。

<meta property="og:title" content="删除响应" />

<style>/\* The native site keeps its existing table adaptation. \*/ .markdown-body:has(.text-api-table) \{   overflow: clip; }  .markdown-body table.text-api-table .text-api-example \{   position: static;   min-width: 0;   max-width: 100%; }  @media (min-width: 1024px) and (min-height: 501px) \{   .markdown-body table.text-api-table \{     overflow: visible;   }    .markdown-body table.text-api-table .text-api-example \{     position: sticky;     top: calc(var(--default-head-height, 122px) + 6px);     max-height: calc(100vh - var(--default-head-height, 122px) - 30px);     max-height: calc(100dvh - var(--default-head-height, 122px) - 30px);     overflow: auto;     overscroll-behavior: contain;     scrollbar-gutter: stable;   } }  @media print \{   .markdown-body table.text-api-table .text-api-example \{     position: static;     max-height: none;     overflow: visible;   } }</style>

<Tabs>
  <Tab title="华北2（北京）">
    SDK 调用配置的`base_url`：`https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1`

    HTTP 请求地址：`DELETE https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1/responses/{response_id}`
  </Tab>
</Tabs>

调用时请将`{WorkspaceId}`替换为真实的[业务空间ID](/zh/model-studio/regions#h2_migrate_domain)。

<table className="text-api-table" bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "50%" }} />

    <col style={{ width: "50%" }} />
  </colgroup>

  <tbody>
    <tr>
      <td style={{ verticalAlign: "top" }}>
        ## 路径参数 <span id="delete-req-h2" />

        <strong>response\_id</strong>`string`（必选）

        要删除的 Response ID，格式为 `resp_xxx`。仅当原创建请求中 `store=true` 时返回的 Response ID 可被删除。
      </td>

      <td style={{ verticalAlign: "top" }}>
        <div className="text-api-example stick-top">
          <CodeGroup dropdown>
            ```python Python
            import os
            from openai import OpenAI

            client = OpenAI(
                # 若没有配置环境变量，请用百炼API Key将下行替换为：api_key="sk-xxx"
                api_key=os.getenv("DASHSCOPE_API_KEY"),
                base_url="https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1",
            )

            response = client.responses.delete("resp_xxx")
            print(response)
            ```

            ```javascript Node.js
            import OpenAI from "openai";

            const openai = new OpenAI({
                // 若没有配置环境变量，请用百炼API Key将下行替换为：apiKey: "sk-xxx"
                apiKey: process.env.DASHSCOPE_API_KEY,
                baseURL: "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1"
            });

            async function main() {
                const response = await openai.responses.del("resp_xxx");
                console.log(response);
            }

            main();
            ```

            ```bash curl
            curl -X DELETE https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1/responses/resp_xxx \
              -H "Authorization: Bearer $DASHSCOPE_API_KEY"
            ```
          </CodeGroup>
        </div>
      </td>
    </tr>
  </tbody>
</table>

<table className="text-api-table" bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "50%" }} />

    <col style={{ width: "50%" }} />
  </colgroup>

  <tbody>
    <tr>
      <td style={{ verticalAlign: "top" }}>
        ## 返回结果 <span id="delete-resp-h2" />

        <strong>id</strong> `string`

        被删除的 Response ID。

        <strong>deleted</strong> `boolean`

        是否删除成功，成功为 `true`。
      </td>

      <td style={{ verticalAlign: "top" }}>
        <div className="text-api-example stick-top">
          ```json
          {
              "deleted": true,
              "id": "resp_4ca7fa5e-6ff5-9787-bc18-af6ca5eff36c"
          }
          ```
        </div>
      </td>
    </tr>
  </tbody>
</table>

## 错误响应 <span id="delete-error-h2" />

当指定的 Response ID 不存在时，返回以下错误：

```json
{
    "error": {
        "message": "Response with id 'resp_xxx' not found.",
        "type": "InvalidParameter"
    }
}
```
