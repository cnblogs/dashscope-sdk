> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Tripo-网格分割

> Tripo网格分割可对3D模型进行语义分割，自动拆分为各个部件。支持基于几何拓扑的v1.0版本（默认）和基于语义标注与几何的v2.0版本。

<meta property="og:title" content="Tripo-网格分割" />

<Tip>
  本文档仅适用于华北2（北京）地域，且必须使用该地域的[API Key](https://bailian.console.aliyun.com/model/settings/api-key)。
</Tip>

## 适用范围 <span id="tsg013h2scop" />

1. <strong>开通服务</strong>：前往[阿里云百炼控制台](https://bailian.console.aliyun.com/cn-beijing/model/market)，搜索“<strong>Tripo</strong>”，找到Tripo模型卡片，单击<strong>立即开通</strong>，在弹窗内确认开通及授权。
2. <strong>配置 API Key</strong>：选择地域并[获取与配置 API Key](/zh/model-studio/get-api-key)，再[配置API Key到环境变量](/zh/model-studio/configure-api-key-through-environment-variables)。
3. <strong>准备前序任务</strong>：先创建可产出3D模型的任务（如[Tripo-文生/图生3D模型](/zh/model-studio/tripo-3d-generation-api-reference)），待任务执行成功后，将其`task_id`传入`original_model_task_id`；也可不创建前序任务，通过`model_url`直接传入模型文件的公网URL。

## HTTP调用 <span id="tsg101h2http" />

API采用异步调用。整个流程包含 <strong>"创建任务 -> 轮询获取"</strong> 两个核心步骤，具体如下：

### 步骤1：创建任务获取任务ID <span id="tsg111h3stp1" />

<strong>北京地域</strong>：`POST https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/video-generation/3d-generation`

调用时请将`{WorkspaceId}`替换为真实的[业务空间ID](/zh/model-studio/regions#h2_migrate_domain)。

<Note>
  - 创建成功后，使用接口返回的 `task_id` 查询结果，task\_id 有效期为 24 小时。<strong>请勿重复创建任务</strong>，轮询获取即可。
</Note>

<table bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "50%" }} />

    <col style={{ width: "50%" }} />
  </colgroup>

  <tbody>
    <tr>
      <td style={{ verticalAlign: "top" }}>
        #### 请求参数 <span id="tsg123h4reqp" />

        ##### 请求头（Headers） <span id="tsg142h5hdr1" />

        <strong>Content-Type</strong>`string`<strong>（必选）</strong>

        请求内容类型。此参数必须设置为`application/json`。

        <strong>Authorization</strong>`string`<strong>（必选）</strong>

        请求身份认证。接口使用阿里云百炼API Key进行身份认证。示例值：Bearer sk-xxxx。

        <strong>X-DashScope-Async</strong>`string`<strong>（必选）</strong>

        异步处理配置参数。HTTP请求只支持异步，<strong>必须设置为</strong>`enable`。

        <Tip>
          缺少此请求头将报错：“current user api does not support synchronous calls”。
        </Tip>

        ##### 请求体（Request Body） <span id="tsg154h5body" />

        <strong>model</strong> `string` <strong>（必选）</strong>

        模型名称。固定值：`Tripo/Tripo-Segmentation`。

        <strong>input</strong> `object` <strong>（必选）</strong>

        输入信息。

        <Accordion title="属性" defaultOpen>
          <strong>original\_model\_task\_id</strong> `string` （条件必填）

          前序任务ID。传入前序任务创建时返回的`task_id`，系统会自动使用该任务输出的3D模型。与`model_url`二选一。

          前序任务可为任意产出3D模型文件（如GLB）的任务，例如[Tripo-文生/图生3D模型](/zh/model-studio/tripo-3d-generation-api-reference)。需满足以下条件：

          - 前序任务必须已执行成功。
          - 发起本次调用的账号须与前序任务的账号一致，引用其他账号创建的任务将返回400错误。

          <strong>model\_url</strong> `string` （条件必填）

          模型文件的公网URL。与`original_model_task_id`二选一。

          模型限制：

          - 支持格式：GLB、GLTF、FBX、OBJ、STL。
          - 文件大小：不超过150MB。
        </Accordion>

        <strong>parameters</strong> `object` （可选）

        分割参数。

        <Accordion title="属性" defaultOpen>
          <strong>model\_version</strong> `string` （可选）

          分割算法版本。可选值：

          - `v1.0-20250506`：默认值，基于几何拓扑进行分割。
          - `v2.0-20260430`：Beta版本，基于语义标注与几何进行分割。

          <strong>segmentation\_granularity</strong> `string` （可选）

          分割精度，控制部件拆分的粗细。仅`model_version`为`v2.0-20260430`时生效。可选值：

          - `simple`：粗粒度，拆分出的部件少而大。
          - `balanced`：默认值。
          - `detailed`：细粒度，拆分出的部件多而细。

          <strong>split\_by\_connectivity</strong> `boolean` （可选）

          是否按连通域拆分。默认值为`true`。仅`model_version`为`v2.0-20260430`时生效。

          <strong>ref\_image</strong> `string` （可选）

          用于辅助语义分析的参考图的公网URL。仅`model_version`为`v2.0-20260430`时支持，`model_version`为`v1.0-20250506`时传入将返回400错误。

          参考图为与3D模型对应的颜色编码分割图，每种颜色代表一个部件。图片不超过20MB，建议使用PNG格式。

          <Note>
            传入此参数后，`segmentation_granularity`和`split_by_connectivity`不生效。
          </Note>

          <Image src="https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/images/6a4b3c2d1e0f925f.png" alt="3D模型与ref_image分割mask对照" width={480} />

          > 左：3D 模型 (.glb) | 右：作为 `ref_image` 传入的分割 mask
        </Accordion>
      </td>

      <td style={{ verticalAlign: "top" }}>
        <Tabs>
          <Tab title="v1.0">
            ```bash
            # 以下为华北2（北京）地域的URL，调用时请将 {WorkspaceId} 替换为真实的业务空间ID，各地域的URL不同。
            curl --location 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/video-generation/3d-generation' \
                -H 'X-DashScope-Async: enable' \
                -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
                -H 'Content-Type: application/json' \
                -d '{
                "model": "Tripo/Tripo-Segmentation",
                "input": {
                    "original_model_task_id": "ca51d54a-ffba-4ecc-8e42-xxxxxx"
                },
                "parameters": {
                    "model_version": "v1.0-20250506"
                }
            }'
            ```
          </Tab>

          <Tab title="v2.0（指定分割精度）">
            `segmentation_granularity`仅`model_version`为`v2.0-20260430`时生效。

            ```bash
            # 以下为华北2（北京）地域的URL，调用时请将 {WorkspaceId} 替换为真实的业务空间ID，各地域的URL不同。
            curl --location 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/video-generation/3d-generation' \
                -H 'X-DashScope-Async: enable' \
                -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
                -H 'Content-Type: application/json' \
                -d '{
                "model": "Tripo/Tripo-Segmentation",
                "input": {
                    "model_url": "https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260507/ffaaxt/tripo-text-to-3d-result.glb"
                },
                "parameters": {
                    "model_version": "v2.0-20260430",
                    "segmentation_granularity": "detailed"
                }
            }'
            ```
          </Tab>
        </Tabs>
      </td>
    </tr>
  </tbody>
</table>

<table bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "50%" }} />

    <col style={{ width: "50%" }} />
  </colgroup>

  <tbody>
    <tr>
      <td style={{ verticalAlign: "top" }}>
        #### 响应参数 <span id="tsg285h4rsp1" />

        <strong>output</strong> `object`

        任务输出信息。

        <Accordion title="属性" defaultOpen>
          <strong>task\_id</strong> `string`

          任务ID。查询有效期24小时。

          <strong>task\_status</strong> `string`

          任务状态。

          <Accordion title="枚举值" defaultOpen>
            - PENDING：任务排队中
            - RUNNING：任务处理中
            - SUCCEEDED：任务执行成功
            - FAILED：任务执行失败
            - CANCELED：任务已取消
            - UNKNOWN：任务不存在或状态未知
          </Accordion>
        </Accordion>

        <strong>request\_id</strong>`string`

        请求唯一标识。可用于请求明细溯源和问题排查。

        <strong>code</strong>`string`

        请求失败的错误码。请求成功时不会返回此参数，详情请参见[错误码](/zh/model-studio/error-code)。

        <strong>message</strong>`string`

        请求失败的详细信息。请求成功时不会返回此参数，详情请参见[错误码](/zh/model-studio/error-code)。
      </td>

      <td style={{ verticalAlign: "top" }}>
        <Tabs>
          <Tab title="成功响应">
            请保存 task\_id，用于查询任务状态与结果。

            ```json
            {
                "output": {
                    "task_status": "PENDING",
                    "task_id": "0385dc79-5ff8-4d82-bcb6-xxxxxx"
                },
                "request_id": "4909100c-7b5a-9f92-bfe5-xxxxxx"
            }
            ```
          </Tab>

          <Tab title="异常响应">
            创建任务失败，请参见[错误码](/zh/model-studio/error-code)进行解决。

            ```json
            {
                "code": "InvalidApiKey",
                "message": "No API-key provided.",
                "request_id": "7438d53d-6eb8-4596-8835-xxxxxx"
            }
            ```
          </Tab>
        </Tabs>
      </td>
    </tr>
  </tbody>
</table>

### 步骤2：根据任务ID查询结果 <span id="tsg401h3stp2" />

<strong>北京地域</strong>：`GET https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/tasks/{task_id}`

<Note>
  - <strong>轮询建议</strong>：建议采用<strong>轮询</strong>机制获取结果：首次在提交任务10秒后查询，之后每15\~30秒查询一次。
  - <strong>任务状态流转</strong>：PENDING（排队中）→ RUNNING（处理中）→ SUCCEEDED（成功）/ FAILED（失败）。
  - <strong>task\_id 有效期</strong>：<strong>24小时</strong>，超时后将无法查询结果，接口将返回任务状态为`UNKNOWN`。
  - <strong>RPS 限制</strong>：查询接口默认RPS为20。如需更高频查询或事件通知，建议[配置异步任务回调](/zh/model-studio/async-task-api)。
  - <strong>更多操作</strong>：如需批量查询、取消任务等操作，请参见[管理异步任务](/zh/model-studio/manage-asynchronous-tasks)。
</Note>

<table bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "50%" }} />

    <col style={{ width: "50%" }} />
  </colgroup>

  <tbody>
    <tr>
      <td style={{ verticalAlign: "top" }}>
        #### 请求参数 <span id="tsg424h4qr01" />

        ##### 请求头（Headers） <span id="tsg434h5qr01" />

        <strong>Authorization</strong>`string`<strong>（必选）</strong>

        请求身份认证。接口使用阿里云百炼API Key进行身份认证。示例值：Bearer sk-xxxx。

        ##### URL路径参数（Path parameters） <span id="tsg440h5qr02" />

        <strong>task\_id</strong> `string`<strong>（必选）</strong>

        任务ID。
      </td>

      <td style={{ verticalAlign: "top" }}>
        <Tabs>
          <Tab title="查询任务结果">
            将`{task_id}`完整替换为上一步接口返回的`task_id`的值。`task_id`查询有效期为24小时，并请将`{WorkspaceId}`替换为真实的[业务空间ID](/zh/model-studio/regions#h2_migrate_domain)。

            ```bash
            curl -X GET https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/tasks/{task_id} \
            --header "Authorization: Bearer $DASHSCOPE_API_KEY"
            ```
          </Tab>
        </Tabs>
      </td>
    </tr>
  </tbody>
</table>

<table bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "50%" }} />

    <col style={{ width: "50%" }} />
  </colgroup>

  <tbody>
    <tr>
      <td style={{ verticalAlign: "top" }}>
        #### 响应参数 <span id="tsg448h4qrs1" />

        <strong>output</strong>`object`

        任务输出信息。

        <Accordion title="属性" defaultOpen>
          <strong>task\_id</strong> `string`

          任务ID。查询有效期24小时。

          <strong>task\_status</strong> `string`

          任务状态。

          <Accordion title="枚举值" defaultOpen>
            - PENDING：任务排队中
            - RUNNING：任务处理中
            - SUCCEEDED：任务执行成功
            - FAILED：任务执行失败
            - CANCELED：任务已取消
            - UNKNOWN：任务不存在或状态未知
          </Accordion>

          <strong>轮询过程中的状态流转：</strong>

          - PENDING（排队中） → RUNNING（处理中）→ SUCCEEDED（成功）/ FAILED（失败）。
          - 初次查询状态通常为 PENDING（排队中）或 RUNNING（处理中）。
          - 当状态变为 SUCCEEDED 时，响应中将包含分割后的3D模型URL。
          - 若状态为 FAILED，请检查错误信息并重试。
          - 若状态为 CANCELED，表示任务已取消，如需继续请重新提交任务。
          - 若状态为 UNKNOWN，表示任务不存在或状态未知，可能在 task\_id 不存在或超过 24 小时有效期后出现。

          <strong>submit\_time</strong> `string`

          任务提交时间。格式为 YYYY-MM-DD HH:mm:ss.SSS。

          <strong>scheduled\_time</strong> `string`

          任务执行时间。格式为 YYYY-MM-DD HH:mm:ss.SSS。

          <strong>end\_time</strong> `string`

          任务完成时间。格式为 YYYY-MM-DD HH:mm:ss.SSS。

          <strong>results</strong>`array`

          分割结果列表。仅在 task\_status 为 SUCCEEDED 时返回。各URL均为带签名的临时链接，有效期2小时，请及时下载。

          <Accordion title="属性" defaultOpen>
            <strong>model\_url</strong> `string`

            3D模型的URL。

            <strong>seg\_model\_url</strong> `string`

            分割后模型的URL。

            <strong>rendered\_image\_url</strong> `string`

            3D模型预览渲染图的URL。
          </Accordion>

          <strong>code</strong>`string`

          请求失败的错误码。请求成功时不会返回此参数，详情请参见[错误码](/zh/model-studio/error-code)。

          <strong>message</strong>`string`

          请求失败的详细信息。请求成功时不会返回此参数，详情请参见[错误码](/zh/model-studio/error-code)。
        </Accordion>

        <strong>usage</strong> `object`

        输出信息统计。仅在任务成功时返回，任务失败时不返回。

        <Accordion title="属性" defaultOpen>
          <strong>3d\_task\_type</strong> `string`

          任务类型。网格分割固定为`mesh-segmentation`。

          <strong>credits\_consumed</strong> `integer`

          本次任务消耗的积分。网格分割按次计费，无额外计费参数。
        </Accordion>
      </td>

      <td style={{ verticalAlign: "top" }}>
        <Tabs>
          <Tab title="任务执行成功">
            ```json
            {
                "request_id": "187211b1-f86e-99b4-955f-xxxxxx",
                "output": {
                    "task_id": "d3ccfd45-e2ba-4fce-9b20-xxxxxx",
                    "task_status": "SUCCEEDED",
                    "submit_time": "2026-10-19 09:48:34.962",
                    "scheduled_time": "2026-10-19 09:48:35.031",
                    "end_time": "2026-10-19 09:52:08.491",
                    "results": [
                        {
                            "rendered_image_url": "https://openapi.cdn.tripo3d.com/xxxx/legacy_mesh.webp?auth_key=xxxx",
                            "model_url": "https://openapi.cdn.tripo3d.com/xxxx/tripo_mesh_seg_xxxx.glb?auth_key=xxxx",
                            "seg_model_url": "https://openapi.cdn.tripo3d.com/xxxx/tripo_mesh_seg_xxxx.glb?auth_key=xxxx"
                        }
                    ]
                },
                "usage": {
                    "3d_task_type": "mesh-segmentation",
                    "credits_consumed": 40
                }
            }
            ```
          </Tab>

          <Tab title="任务执行失败">
            若任务执行失败，task\_status将置为 FAILED，并提供错误码和信息。请参见[错误码](/zh/model-studio/error-code)进行解决。

            ```json
            {
                "request_id": "e5d70b02-ebd3-98ce-9fe8-xxxxxx",
                "output": {
                    "task_id": "86ecf553-d340-4e21-af6e-xxxxxx",
                    "task_status": "FAILED",
                    "code": "InvalidParameter",
                    "message": "The parameter is invalid xxxxxx"
                }
            }
            ```
          </Tab>

          <Tab title="任务查询过期">
            task\_id查询有效期为 24 小时，超时后将无法查询，返回以下报错信息。

            ```json
            {
                "request_id": "a4de7c32-7057-9f82-8581-xxxxxx",
                "output": {
                    "task_id": "502a00b1-19d9-4839-a82f-xxxxxx",
                    "task_status": "UNKNOWN"
                }
            }
            ```
          </Tab>
        </Tabs>
      </td>
    </tr>
  </tbody>
</table>

## 错误码 <span id="tsg901h2errc" />

如果模型调用失败并返回报错信息，请参见[错误信息](/zh/model-studio/error-code)进行解决。
