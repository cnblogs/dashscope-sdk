> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Tripo-贴图

> Tripo贴图可为已有3D模型生成贴图，支持PBR材质和最高8K贴图质量。

<meta property="og:title" content="Tripo-贴图" />

<Tip>
  本文档仅适用于华北2（北京）地域，且必须使用该地域的[API Key](https://bailian.console.aliyun.com/model/settings/api-key)。
</Tip>

## 适用范围 <span id="ttx013h2scop" />

1. <strong>开通服务</strong>：前往[阿里云百炼控制台](https://bailian.console.aliyun.com/cn-beijing/model/market)，搜索“<strong>Tripo</strong>”，找到Tripo模型卡片，单击<strong>立即开通</strong>，在弹窗内确认开通及授权。
2. <strong>配置 API Key</strong>：选择地域并[获取与配置 API Key](/zh/model-studio/get-api-key)，再[配置API Key到环境变量](/zh/model-studio/configure-api-key-through-environment-variables)。
3. <strong>准备前序任务</strong>：先创建可产出3D模型的任务（如[Tripo-文生/图生3D模型](/zh/model-studio/tripo-3d-generation-api-reference)），待任务执行成功后，将其`task_id`传入`original_model_task_id`；也可不创建前序任务，通过`model_url`直接传入模型文件的公网URL。

## HTTP调用 <span id="ttx101h2http" />

API采用异步调用。整个流程包含 <strong>"创建任务 -> 轮询获取"</strong> 两个核心步骤，具体如下：

### 步骤1：创建任务获取任务ID <span id="ttx111h3stp1" />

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
        #### 请求参数 <span id="ttx123h4reqp" />

        ##### 请求头（Headers） <span id="ttx142h5hdr1" />

        <strong>Content-Type</strong>`string`<strong>（必选）</strong>

        请求内容类型。此参数必须设置为`application/json`。

        <strong>Authorization</strong>`string`<strong>（必选）</strong>

        请求身份认证。接口使用阿里云百炼API Key进行身份认证。示例值：Bearer sk-xxxx。

        <strong>X-DashScope-Async</strong>`string`<strong>（必选）</strong>

        异步处理配置参数。HTTP请求只支持异步，<strong>必须设置为</strong>`enable`。

        <Tip>
          缺少此请求头将报错：“current user api does not support synchronous calls”。
        </Tip>

        ##### 请求体（Request Body） <span id="ttx154h5body" />

        <strong>model</strong> `string` <strong>（必选）</strong>

        模型名称。固定值：`Tripo/Tripo-Texture`。

        <strong>input</strong> `object` <strong>（必选）</strong>

        输入信息。

        <Accordion title="属性" defaultOpen>
          <strong>original\_model\_task\_id</strong> `string` （条件必填）

          前序任务ID。传入前序任务创建时返回的`task_id`，系统会自动使用该任务输出的3D模型。与`model_url`二选一。

          前序任务可为任意产出3D模型文件（如GLB）的任务，例如[Tripo-文生/图生3D模型](/zh/model-studio/tripo-3d-generation-api-reference)。需满足以下条件：

          - 前序任务必须已执行成功。
          - 发起本次调用的账号须与前序任务的账号一致，引用其他账号创建的任务将返回400错误。
          - 前序任务不是Tripo-文生/图生3D模型任务时，须同时传入`texture_prompt`。
          - 使用`part_names`时，须传入[Tripo-网格分割](/zh/model-studio/tripo-segmentation-api-reference)任务的`task_id`。

          <strong>model\_url</strong> `string` （条件必填）

          可公开访问的3D模型文件URL。与`original_model_task_id`二选一。

          模型限制：

          - 支持格式：GLB、GLTF、FBX、OBJ、STL。
          - 文件大小：不超过150MB。
        </Accordion>

        <strong>parameters</strong> `object` （可选）

        贴图参数。

        <Accordion title="属性" defaultOpen>
          <strong>texture\_quality</strong> `string` （可选）

          贴图质量。可选值：

          - `standard`：默认值，标清贴图，兼顾质量与速度。
          - `detailed`：高清贴图，保真度更高，生成速度较慢。
          - `extreme`：8K贴图，保真度最高，相比`detailed`消耗更多积分。

          <strong>model\_version</strong> `string` （可选）

          贴图模型版本。请根据源3D模型的生成版本选择。可选值：

          - `v3.0-20250812`：默认值。推荐用于`v3.0-20250812`或`v3.1-20260211`版本生成的模型。
          - `v2.5-20250123`：推荐用于`v2.5-20250123`版本生成的模型。

          <strong>pbr</strong> `boolean` （可选）

          是否生成PBR材质。默认值为`true`。

          <strong>texture\_prompt</strong> `object` （可选）

          贴图引导输入，用于通过文本或参考图指导贴图生成。待贴图模型由Tripo生成时可不传，但前序任务不是Tripo-文生/图生3D模型任务（如网格分割任务）时必须传入，否则任务失败。`text`、`image`、`images`三者互斥，只能选择其一；`style_image`仅可与`text`搭配使用。

          - `text`：描述期望贴图风格的文本提示词。示例：

            ```json
            {"text": "磨损的皮革带划痕"}
            ```

          - `style_image`：风格参考图的公网URL，仅可与`text`搭配使用，建议分辨率不低于256×256像素。示例：

            ```json
            {"text": "赛博朋克风格", "style_image": "https://.../xx.png"}
            ```

          - `image`：单张参考图的公网URL。

          - `images`：多视角参考图，须传入正面视角，且至少提供2个视角。支持以下两种写法：
            - key-value写法（推荐）：传入一个对象，以视角名称为键、图片的公网URL为值。视角名称可选`front`（正面）、`left`（左侧）、`back`（背面）、`right`（右侧），没有的视角直接省略。

              ```json
              {
                  "images": {
                      "front": "https://.../front.png",
                      "left": "https://.../left.png"
                  }
              }
              ```

            - 数组写法：传入长度为4的数组，按正面、左侧、背面、右侧的顺序依次填入图片的公网URL，缺失的视角传`null`或`""`占位。

              ```json
              {
                  "images": [
                      "https://.../front.png",
                      "https://.../left.png",
                      null,
                      null
                  ]
              }
              ```

          参考图（`style_image`、`image`、`images`）须为公网URL，单张图片不超过20MB，建议使用JPG、PNG或WebP格式。

          <Note>
            若通过`original_model_task_id`发起贴图任务，建议在本次请求中重新传入参考图。
          </Note>

          <strong>texture\_alignment</strong> `string` （可选）

          贴图对齐优先级。可选值：

          - `original_image`：默认值，优先匹配输入图像的颜色。
          - `geometry`：优先匹配几何体。

          <strong>texture\_seed</strong> `integer` （可选）

          贴图生成的随机种子。取值范围：-2147483648\~2147483647。

          使用相同种子将生成相同的贴图。不设置时每次使用随机种子。

          <strong>bake</strong> `boolean` （可选）

          是否将高级材质效果烘焙到基础贴图中，以提高兼容性。默认值为`true`。

          <strong>part\_names</strong> `array[string]` （可选）

          需要贴图的部件名称列表。

          - 部件名取自前序网格分割任务结果模型（GLB）中的部件节点名，形如`tripo_part_0`、`tripo_part_1`；任务结果字段不单独返回部件名，且编号可能不连续，请读取 GLB 的节点名获取。
          - 仅当前序任务为[Tripo-网格分割](/zh/model-studio/tripo-segmentation-api-reference)任务（或[Tripo-智能分割](/zh/model-studio/tripo-smart-segmentation-api-reference)返回的`seg_task_id`）时有效。
          - 不传则处理全部部件。
          - 传入不存在的名称不报错、照常计费。

          <strong>compress</strong> `string` （可选）

          压缩模式。不传则不压缩。可选值：

          - `geometry`：使用 meshopt 压缩几何数据，减小文件体积。
        </Accordion>
      </td>

      <td style={{ verticalAlign: "top" }}>
        <Tabs>
          <Tab title="模型URL + 文本引导">
            ```bash
            # 以下为华北2（北京）地域的URL，调用时请将 {WorkspaceId} 替换为真实的业务空间ID，各地域的URL不同。
            curl --location 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/video-generation/3d-generation' \
                -H 'X-DashScope-Async: enable' \
                -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
                -H 'Content-Type: application/json' \
                -d '{
                "model": "Tripo/Tripo-Texture",
                "input": {
                    "model_url": "https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260507/ffaaxt/tripo-text-to-3d-result.glb"
                },
                "parameters": {
                    "texture_quality": "standard",
                    "texture_prompt": {
                        "text": "橘白相间的短毛猫"
                    }
                }
            }'
            ```
          </Tab>

          <Tab title="任务ID + 参考图引导">
            ```bash
            # 以下为华北2（北京）地域的URL，调用时请将 {WorkspaceId} 替换为真实的业务空间ID，各地域的URL不同。
            curl --location 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/video-generation/3d-generation' \
                -H 'X-DashScope-Async: enable' \
                -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
                -H 'Content-Type: application/json' \
                -d '{
                "model": "Tripo/Tripo-Texture",
                "input": {
                    "original_model_task_id": "57f62a73-a9f0-4846-9627-xxxxxx"
                },
                "parameters": {
                    "texture_quality": "detailed",
                    "pbr": false,
                    "bake": true,
                    "texture_alignment": "geometry",
                    "texture_prompt": {
                        "image": "https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260424/liafix/tripo-images-1.png"
                    }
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
        #### 响应参数 <span id="ttx285h4rsp1" />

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

### 步骤2：根据任务ID查询结果 <span id="ttx401h3stp2" />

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
        #### 请求参数 <span id="ttx424h4qr01" />

        ##### 请求头（Headers） <span id="ttx434h5qr01" />

        <strong>Authorization</strong>`string`<strong>（必选）</strong>

        请求身份认证。接口使用阿里云百炼API Key进行身份认证。示例值：Bearer sk-xxxx。

        ##### URL路径参数（Path parameters） <span id="ttx440h5qr02" />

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
        #### 响应参数 <span id="ttx448h4qrs1" />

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
          - 当状态变为 SUCCEEDED 时，响应中将包含贴图后的3D模型URL。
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

          贴图结果列表。仅在 task\_status 为 SUCCEEDED 时返回。各URL均为带签名的临时链接，有效期2小时，请及时下载。

          <Accordion title="属性" defaultOpen>
            <strong>model\_url</strong> `string`

            贴图后3D模型的URL。

            <strong>pbr\_model\_url</strong> `string`

            PBR材质模型的URL。按需返回。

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

          任务类型。贴图固定为`texture`。

          <strong>credits\_consumed</strong> `integer`

          本次任务消耗的积分，等于`texture_quality`。

          <strong>texture\_quality</strong> `integer`

          生成贴图消耗的积分，按贴图质量计算。
        </Accordion>
      </td>

      <td style={{ verticalAlign: "top" }}>
        <Tabs>
          <Tab title="任务执行成功">
            ```json
            {
                "request_id": "26070204-a08e-998e-9366-xxxxxx",
                "output": {
                    "task_id": "0cc7f681-4547-4183-af5e-xxxxxx",
                    "task_status": "SUCCEEDED",
                    "submit_time": "2026-10-19 09:20:29.666",
                    "scheduled_time": "2026-10-19 09:20:29.731",
                    "end_time": "2026-10-19 09:21:36.232",
                    "results": [
                        {
                            "rendered_image_url": "https://openapi.cdn.tripo3d.com/xxxx/legacy_mesh.webp?auth_key=xxxx",
                            "model_url": "https://openapi.cdn.tripo3d.com/xxxx/tripo_texture_xxxx.glb?auth_key=xxxx"
                        }
                    ]
                },
                "usage": {
                    "3d_task_type": "texture",
                    "credits_consumed": 10,
                    "texture_quality": 10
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

## 错误码 <span id="ttx901h2errc" />

如果模型调用失败并返回报错信息，请参见[错误信息](/zh/model-studio/error-code)进行解决。
