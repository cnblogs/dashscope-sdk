> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# Vidu-图像生成API参考

> Vidu-参考生图模型支持 文生图 、 图片编辑、参考图生图等 任务。

<meta property="og:title" content="Vidu-图像生成API参考" />

<Tip>
  本文档仅适用于华北2（北京）地域，且必须使用该地域的[API Key](https://bailian.console.aliyun.com/model/settings/api-key)。
</Tip>

## 模型概览 <span id="vidu_overview_h2" />

<table style={{ display: "table", tableLayout: "fixed", width: "100%" }}><colgroup><col style={{ width: "25%" }} /><col style={{ width: "25%" }} /><col style={{ width: "15%" }} /><col style={{ width: "35%" }} /></colgroup><thead><tr><th><p><strong>模型名称</strong></p></th><th><p><strong>能力支持</strong></p></th><th><p><strong>输入模态</strong></p></th><th><p><strong>输出图像规格</strong></p></th></tr></thead><tbody><tr><td><p>vidu/vidu-i2.5-fos\_reference2image</p><p>vidu/vidu-i2.5-solis\_reference2image</p></td><td><p>支持参考生图、文生图、图片编辑，可自定义输出尺寸，一次生成多张图片，支持多种输出格式与透明背景。</p></td><td><p>文本、图像</p></td><td><p>图像尺寸：自定义，最长边不超过3840像素</p><p>图像张数：1～10</p><p>图像格式：PNG、JPEG、WebP</p></td></tr><tr><td><p>vidu/vidu-image\_reference2image</p><p>vidu/vidu-image-pro\_reference2image</p><p>vidu/vidu-image-lite\_reference2image</p></td><td><p>支持参考生图、文生图、图片编辑，对中英文字的精准渲染、UI/图表等设计细节的像素级还原，适合制作海报、信息图等。</p></td><td><p>文本、图像</p></td><td><p>图像分辨率：1K、2K、4K</p><p>图像张数：1</p><p>图像格式：PNG</p></td></tr><tr><td><p>vidu/viduq3-fast\_reference2image</p></td><td><p>支持参考生图、文生图、图片编辑，主打高速高质与低成本，成本比Pro降低约50%。</p></td><td><p>文本、图像</p></td><td><p>图像分辨率：1K、2K、4K</p><p>图像张数：1</p><p>图像格式：PNG</p></td></tr><tr><td><p>vidu/viduq3.1-fast\_reference2image</p></td><td><p>支持参考生图、文生图、图片编辑，可通过分辨率与画幅比例指定输出尺寸。</p></td><td><p>文本、图像</p></td><td><p>图像分辨率：1K、2K、4K</p><p>图像张数：1</p><p>图像格式：PNG</p></td></tr><tr><td><p>vidu/viduq2-pro\_reference2image</p></td><td><p>支持参考生图、文生图、图片编辑，擅长处理复杂逻辑，具备超强上下文一致性和工业级稳定性。适合专业设计、漫剧制作等。</p></td><td><p>文本、图像</p></td><td><p>图像分辨率：1K、2K、4K</p><p>图像张数：1</p><p>图像格式：PNG</p></td></tr><tr><td><p>vidu/viduq2-fast\_reference2image</p></td><td><p>支持参考生图、文生图、图片编辑，语义理解能力大幅提升，支持更多风格。</p></td><td><p>文本、图像</p></td><td><p>图像分辨率：1K</p><p>图像张数：1</p><p>图像格式：PNG</p></td></tr></tbody></table>

## 前提条件 <span id="vidu_prereq_h2" />

1. <strong>开通服务</strong>：前往[阿里云百炼控制台](https://bailian.console.aliyun.com/cn-beijing/model/market)，搜索"Vidu"，找到对应模型卡片，单击<strong>立即开通</strong>，在弹窗内确认开通及授权。
2. <strong>配置API Key</strong>：选择地域并[获取与配置 API Key](/zh/model-studio/get-api-key)。

## HTTP调用 <span id="vidu_http_h2" />

图像生成任务有一定耗时，API采用异步调用。整个流程包含 <strong>"创建任务 -> 轮询获取"</strong> 两个核心步骤，具体如下：

### 步骤一：提交图像生成任务 <span id="vidu_step1_h3" />

<strong>北京地域</strong>：`POST https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/image-generation/generation`

<table bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%" }}>
  <colgroup>
    <col style={{ width: "50%" }} />

    <col style={{ width: "50%" }} />
  </colgroup>

  <tbody>
    <tr>
      <td>
        #### 请求参数 <span id="vidu_req_hdr_h4" />

        ##### 请求头（Headers） <span id="vidu_headers_h5" />

        <strong>Content-Type</strong>`string`<strong>（必选）</strong>

        请求内容类型。此参数必须设置为`application/json`。

        <strong>Authorization</strong>`string`<strong>（必选）</strong>

        请求身份认证。接口使用阿里云百炼API Key进行身份认证。示例值：Bearer sk-xxxx。

        <strong>X-DashScope-Async</strong>`string`<strong>（必选）</strong>

        异步处理配置参数。HTTP请求只支持异步，<strong>必须设置为</strong>`enable`。

        <Tip>
          缺少此请求头将报错：“current user api does not support synchronous calls”。
        </Tip>

        ##### 请求体（Request Body） <span id="vidu_body_h5" />

        <strong>model</strong> `string` <strong>（必选）</strong>

        模型名称。可选值：

        - `vidu/vidu-i2.5-fos_reference2image`
        - `vidu/vidu-i2.5-solis_reference2image`
        - `vidu/vidu-image_reference2image`
        - `vidu/vidu-image-pro_reference2image`
        - `vidu/vidu-image-lite_reference2image`
        - `vidu/viduq3-fast_reference2image`
        - `vidu/viduq3.1-fast_reference2image`
        - `vidu/viduq2-pro_reference2image`
        - `vidu/viduq2-fast_reference2image`

        <strong>input</strong> `object` <strong>（必选）</strong>

        输入参数对象，包含以下字段：

        <Accordion title="属性" defaultOpen>
          <strong>messages</strong> `array` <strong>（必选）</strong>

          多轮消息列表。服务端会提取第一个非空`text`作为提示词，并提取全部`image`作为参考图。数组内<strong>有且只有一个对象</strong>，该对象包含`role`和`content`两个属性。

          <Accordion title="属性" defaultOpen>
            <strong>role</strong>`string` （可选）

            消息的角色，建议设置为`user`。

            <strong>content</strong>`array` <strong>（必选）</strong>

            消息内容，包含文本提示词（text）和可选的参考图像（image，支持多张）。

            <Accordion title="属性" defaultOpen>
              <strong>text</strong>`string`<strong>（条件必选）</strong>

              正向提示词，用于描述期望生成的图像内容、风格和构图。

              支持中英文，长度不超过5000个字符，每个汉字、字母、数字或符号计为一个字符。使用vidu/vidu-i2.5-fos\_reference2image或vidu/vidu-i2.5-solis\_reference2image时，长度不超过32000个字符。

              示例值：一只坐着的橘黄色的猫，表情愉悦，活泼可爱，逼真准确。

              <strong>注意</strong>：整个messages中至少需要一个非空文本。

              <strong>image</strong> `string` （可选）

              参考图像的URL。支持传多张，最多支持输入14张；使用vidu/vidu-i2.5-fos\_reference2image或vidu/vidu-i2.5-solis\_reference2image时最多支持输入16张。

              - 支持 HTTP 或 HTTPS 协议。
              - 示例值：<a href="https://cdn.wanx.aliyuncs.com/tmp/pressure/umbrella1.png">[https://cdn.wanx.aliyuncs.com/tmp/pressure/umbrella1.png](https://cdn.wanx.aliyuncs.com/tmp/pressure/umbrella1.png)</a>。

              图像限制：

              - 格式：PNG、JPG、WEBP。
              - 宽高比：在1:4 \~ 4:1之间。
              - 文件大小：所有图片总和不超过50MB。
              - 数量限制：最多14张参考图片；使用vidu/vidu-i2.5-fos\_reference2image或vidu/vidu-i2.5-solis\_reference2image时最多16张。
            </Accordion>
          </Accordion>
        </Accordion>

        <strong>parameters</strong> `object` （可选）

        控制图像生成参数。

        <Accordion title="属性" defaultOpen>
          <strong>size</strong> `string` （可选）

          图片尺寸，格式为`宽*高`（如`2048*2048`）。不传时默认`1024*1024`。

          不同模型支持的尺寸列表请参见下方[可用尺寸列表](/zh/model-studio/vidu-image-generation-api-reference#vidu_sizes_h2)。

          使用vidu/viduq3.1-fast\_reference2image时，`size`须从可用尺寸列表中选择，不支持`auto`，并与`resolution`二选一：两者都不传返回参数错误，同时传入时以`resolution`为准。

          使用vidu/vidu-i2.5-fos\_reference2image或vidu/vidu-i2.5-solis\_reference2image时，支持自定义尺寸：不传或传`auto`（不区分大小写）时由模型决定尺寸，不固定为`1024*1024`；显式传入时须同时满足以下约束，否则返回参数错误：

          - 宽、高均为正整数，且都是16的倍数。
          - 最长边不超过3840像素。
          - 宽高比在1:3～3:1之间（含两端）。
          - 总像素数在655360～8294400之间（含两端）。

          有效示例：`1088*720`、`1024*1024`、`1536*1024`、`1024*1536`、`2048*2048`、`3840*2160`。无效示例：`512*512`（总像素数不足）、`4096*4096`（最长边及总像素数超限）。分隔符`*`、`x`、`×`等价，空格会被忽略。

          <strong>resolution</strong> `string` （可选）

          <strong>支持模型</strong>：vidu/viduq3.1-fast\_reference2image。

          生成图像的分辨率档位，与`size`二选一；传入该参数时忽略`size`。

          - `1K`
          - `2K`
          - `4K`

          不支持`auto`和`512`。

          <strong>aspect\_ratio</strong> `string` （可选）

          <strong>支持模型</strong>：vidu/viduq3.1-fast\_reference2image。

          生成图像的画幅比例，仅在设置`resolution`时生效。

          - `auto`：默认值，由模型根据提示词决定画幅比例，不固定为`1:1`。
          - `1:1`
          - `2:3`
          - `3:2`
          - `3:4`
          - `4:3`
          - `4:5`
          - `5:4`
          - `9:16`
          - `16:9`
          - `21:9`
          - `1:4`
          - `4:1`
          - `1:8`
          - `8:1`

          仅传`aspect_ratio`而不传`resolution`时，返回缺少`resolution`的参数错误。

          <strong>n</strong> `integer` （可选）

          生成图片数量。

          - 使用vidu/vidu-i2.5-fos\_reference2image或vidu/vidu-i2.5-solis\_reference2image时，取值范围为1～10，不传或传`0`时按`1`处理。
          - 其他模型当前仅支持`1`，传其他值会返回参数错误。

          <strong>quality</strong> `string` （可选）

          <strong>支持模型</strong>：vidu/vidu-i2.5-fos\_reference2image、vidu/vidu-i2.5-solis\_reference2image。

          图片质量档位，不传默认`auto`，取值不区分大小写：

          - `auto`
          - `Lite`
          - `Std`
          - `Pro`
          - `Prime`
          - `Ultra`

          <strong>background</strong> `string` （可选）

          <strong>支持模型</strong>：vidu/vidu-i2.5-fos\_reference2image、vidu/vidu-i2.5-solis\_reference2image。

          输出图片背景的透明性，不传默认`auto`，取值不区分大小写：

          - `auto`：由模型自动决定背景。
          - `opaque`：输出不透明背景。
          - `transparent`：输出带透明背景的图片。使用此取值时建议将`output_format`设置为`png`或`webp`，`jpeg`不支持透明通道。

          此参数仅控制背景透明性，背景的颜色、场景和内容请在提示词中描述。

          <strong>output\_format</strong> `string` （可选）

          <strong>支持模型</strong>：vidu/vidu-i2.5-fos\_reference2image、vidu/vidu-i2.5-solis\_reference2image。

          输出图片格式，不传默认`png`：

          - `png`
          - `jpeg`
          - `webp`

          <strong>mask</strong> `object` （可选）

          <strong>支持模型</strong>：vidu/vidu-i2.5-fos\_reference2image、vidu/vidu-i2.5-solis\_reference2image。

          遮罩图配置，仅在传入参考图的图片编辑任务中可用，用于指定参考图中需要编辑的区域。

          <Accordion title="属性" defaultOpen>
            <strong>image</strong> `string` （可选）

            遮罩图片的URL。
          </Accordion>

          <strong>seed</strong> `integer` （可选）

          随机数种子，取值范围`[0,2147483647]`，`0`表示随机。

          使用相同的`seed`参数值可使生成内容保持相对稳定。若不提供，算法将自动使用随机数种子。

          使用vidu/viduq3.1-fast\_reference2image时不生效。使用vidu/vidu-i2.5-fos\_reference2image或vidu/vidu-i2.5-solis\_reference2image时，`0`表示不指定随机数种子。

          <strong>watermark</strong> `bool` （可选）

          是否添加水印标识。

          - `false`：默认值，不添加水印。
          - `true`：添加水印。

          使用vidu/vidu-i2.5-fos\_reference2image或vidu/vidu-i2.5-solis\_reference2image时，实际水印效果还受租户策略影响。
        </Accordion>
      </td>

      <td>
        <Tabs>
          <Tab title="文生图">
            支持所有Vidu模型。

            ```bash
            # 以下为华北2（北京）地域的URL，调用时请将 {WorkspaceId} 替换为真实的业务空间ID，各地域的URL不同。
            curl --location 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/image-generation/generation' \
            --header 'X-DashScope-Async: enable' \
            --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
            --header 'Content-Type: application/json' \
            --data '{
                "model": "vidu/vidu-image_reference2image",
                "input": {
                    "messages": [
                        {
                            "role": "user",
                            "content": [
                                {
                                    "text": "一间有着精致窗户的花店,漂亮的木质门,摆放着花朵"
                                }
                            ]
                        }
                    ]
                },
                "parameters": {
                    "size": "1024*1024",
                    "n": 1,
                    "watermark": false
                }
            }'
            ```
          </Tab>

          <Tab title="参考图生图">
            支持所有Vidu模型，最多可传入14张参考图（vidu-i2.5系列最多16张）。

            ```bash
            # 以下为华北2（北京）地域的URL，调用时请将 {WorkspaceId} 替换为真实的业务空间ID，各地域的URL不同。
            curl --location 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/image-generation/generation' \
            --header 'X-DashScope-Async: enable' \
            --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
            --header 'Content-Type: application/json' \
            --data '{
                "model": "vidu/vidu-image_reference2image",
                "input": {
                    "messages": [
                        {
                            "role": "user",
                            "content": [
                                {
                                    "text": "参考图片的风格，生成一只坐着的橘黄色的猫"
                                },
                                {
                                    "image": "https://cdn.wanx.aliyuncs.com/tmp/pressure/umbrella1.png"
                                }
                            ]
                        }
                    ]
                },
                "parameters": {
                    "size": "2048*2048",
                    "n": 1,
                    "watermark": false
                }
            }'
            ```
          </Tab>

          <Tab title="指定分辨率（viduq3.1-fast）">
            传入`resolution`时，`size`会被忽略。

            ```bash
            # 以下为华北2（北京）地域的URL，调用时请将 {WorkspaceId} 替换为真实的业务空间ID，各地域的URL不同。
            curl --location 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/image-generation/generation' \
            --header 'X-DashScope-Async: enable' \
            --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
            --header 'Content-Type: application/json' \
            --data '{
                "model": "vidu/viduq3.1-fast_reference2image",
                "input": {
                    "messages": [
                        {
                            "role": "user",
                            "content": [
                                {
                                    "text": "把背景改成海边日落"
                                },
                                {
                                    "image": "https://cdn.wanx.aliyuncs.com/tmp/pressure/umbrella1.png"
                                }
                            ]
                        }
                    ]
                },
                "parameters": {
                    "resolution": "1K",
                    "aspect_ratio": "16:9",
                    "n": 1
                }
            }'
            ```
          </Tab>

          <Tab title="文生图（vidu-i2.5-fos）">
            vidu-i2.5系列支持自定义尺寸、质量档位与输出格式，不传`size`时由模型决定尺寸。

            ```bash
            # 以下为华北2（北京）地域的URL，调用时请将 {WorkspaceId} 替换为真实的业务空间ID，各地域的URL不同。
            curl --location 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/image-generation/generation' \
            --header 'X-DashScope-Async: enable' \
            --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
            --header 'Content-Type: application/json' \
            --data '{
                "model": "vidu/vidu-i2.5-fos_reference2image",
                "input": {
                    "messages": [
                        {
                            "role": "user",
                            "content": [
                                {
                                    "text": "雨后街角的花店，水彩插画风格"
                                }
                            ]
                        }
                    ]
                },
                "parameters": {
                    "size": "1024*1024",
                    "n": 1,
                    "quality": "Std",
                    "output_format": "png"
                }
            }'
            ```
          </Tab>

          <Tab title="图片编辑（vidu-i2.5-solis）">
            传入参考图即为图片编辑任务，可通过`mask`指定需要编辑的区域。

            ```bash
            # 以下为华北2（北京）地域的URL，调用时请将 {WorkspaceId} 替换为真实的业务空间ID，各地域的URL不同。
            curl --location 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/image-generation/generation' \
            --header 'X-DashScope-Async: enable' \
            --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
            --header 'Content-Type: application/json' \
            --data '{
                "model": "vidu/vidu-i2.5-solis_reference2image",
                "input": {
                    "messages": [
                        {
                            "role": "user",
                            "content": [
                                {
                                    "text": "把陶瓷兔子改成一只陶瓷猫"
                                },
                                {
                                    "image": "http://wanx.alicdn.com/material/20250318/description_edit_with_mask_1.jpeg"
                                }
                            ]
                        }
                    ]
                },
                "parameters": {
                    "size": "2048*2048",
                    "quality": "Ultra",
                    "mask": {
                        "image": "http://wanx.alicdn.com/material/20250318/description_edit_with_mask_1_mask.png"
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

<table bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%" }}>
  <colgroup>
    <col style={{ width: "50%" }} />

    <col style={{ width: "50%" }} />
  </colgroup>

  <tbody>
    <tr>
      <td>
        #### 响应参数 <span id="vidu_resp1_hdr_h4" />

        <strong>request\_id</strong>`string`

        请求唯一标识。可用于请求明细溯源和问题排查。

        <strong>code</strong>`string`

        请求失败的错误码。请求成功时不会返回此参数，详情请参见[错误码](/zh/model-studio/error-code)。

        <strong>message</strong>`string`

        请求失败的详细信息。请求成功时不会返回此参数，详情请参见[错误码](/zh/model-studio/error-code)。
      </td>

      <td>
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

### 步骤二：查询任务结果 <span id="vidu_step2_h3" />

<strong>北京地域</strong>：`GET https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/tasks/{task_id}`

<Note>
  - <strong>轮询建议</strong>：图像生成过程需一定时间，建议采用<strong>轮询</strong>机制，并设置合理的查询间隔（如5秒）来获取结果。
  - <strong>任务状态流转</strong>：PENDING（等待中）→ RUNNING（处理中）→ SUCCEEDED（成功）/ FAILED（失败）。
  - <strong>图片链接有效期</strong>：生成图像的下载链接<strong>24小时</strong>内有效，请及时下载并保存图像。
</Note>

<table bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%" }}>
  <colgroup>
    <col style={{ width: "50%" }} />

    <col style={{ width: "50%" }} />
  </colgroup>

  <tbody>
    <tr>
      <td>
        #### 请求参数 <span id="vidu_qry_hdr_h4" />

        ##### 请求头（Headers） <span id="vidu_qry_headers_h5" />

        <strong>Authorization</strong>`string`<strong>（必选）</strong>

        请求身份认证。接口使用阿里云百炼API Key进行身份认证。示例值：Bearer sk-xxxx。

        <strong>task\_id</strong> `string`<strong>（必选）</strong>

        任务ID。
      </td>

      <td>
        <Tabs>
          <Tab title="查询任务结果">
            ```bash
            # 以下为华北2（北京）地域的URL，调用时请将 {WorkspaceId} 替换为真实的业务空间ID，各地域的URL不同。
            curl --location --request GET 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/tasks/{task_id}' \
            --header "Authorization: Bearer $DASHSCOPE_API_KEY"
            ```
          </Tab>
        </Tabs>
      </td>
    </tr>
  </tbody>
</table>

<table bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%" }}>
  <colgroup>
    <col style={{ width: "50%" }} />

    <col style={{ width: "50%" }} />
  </colgroup>

  <tbody>
    <tr>
      <td>
        #### 响应参数 <span id="vidu_resp2_hdr_h4" />

        <strong>output</strong> `object`

        任务输出信息。

        <Accordion title="属性" defaultOpen>
          <strong>task\_id</strong> `string`

          任务ID。

          <strong>choices</strong> `array`

          图片输出候选列表，仅在task\_status=SUCCEEDED时返回。

          <Accordion title="属性" defaultOpen>
            <strong>finish\_reason</strong> `string`

            结束原因，成功时通常为`stop`。

            <strong>message</strong> `object`

            模型返回的消息。

            <Accordion title="属性" defaultOpen>
              <strong>role</strong>`string`

              消息的角色，固定为`assistant`。

              <strong>content</strong>`array`

              <Accordion title="属性" defaultOpen>
                <strong>type</strong> `string`

                输出内容的类型，固定为`image`。

                <strong>image</strong> `string`

                生成图像的下载链接。图像格式默认为PNG，vidu-i2.5系列可通过`output_format`指定PNG、JPEG或WebP。<strong>链接有效期为24小时</strong>，请及时下载并保存图像。
              </Accordion>
            </Accordion>
          </Accordion>

          <strong>finished</strong> `bool`

          是否完成，仅在task\_status=SUCCEEDED时返回。
        </Accordion>

        <strong>usage</strong> `object`

        资源用量信息。只对成功的结果计数。

        <Accordion title="属性" defaultOpen>
          <strong>image\_count</strong> `integer`

          生成图像的数量。

          <strong>size</strong> `string`

          生成图片的分辨率，格式为`宽*高`。示例值：2048\*2048。

          <strong>SR</strong> `string`

          生成图像的分辨率档位。示例值：2K。

          使用vidu/vidu-i2.5-fos\_reference2image或vidu/vidu-i2.5-solis\_reference2image时，`SR`按像素数（宽×高）分档，与`parameters.resolution`无关：

| 像素数                  | SR     |
| -------------------- | ------ |
| 小于2359296            | `1080` |
| 2359296～4194304（含两端） | `2K`   |
| 大于4194304            | `4K`   |

          传入`size`时按请求的尺寸计算；不传`size`或传`auto`时按实际生成图片的像素数计算，多张图片取各张像素数的平均值再分档，此时`usage.size`返回`auto`；无法确定尺寸时返回空字符串。

          <strong>input\_tokens</strong> `integer`

          输入Token数量。仅vidu-i2.5系列返回。

          <strong>input\_tokens\_details</strong> `object`

          输入Token明细。仅vidu-i2.5系列返回。

          <Accordion title="属性" defaultOpen>
            <strong>image\_tokens</strong> `integer`

            输入图片消耗的Token数量。

            <strong>text\_tokens</strong> `integer`

            输入文本消耗的Token数量。
          </Accordion>

          <strong>output\_tokens</strong> `integer`

          输出Token数量。仅vidu-i2.5系列返回。

          <strong>output\_tokens\_details</strong> `object`

          输出Token明细，包含`image_tokens`（输出图片Token数量）和`text_tokens`（输出文本Token数量）。仅vidu-i2.5系列返回。

          <strong>total\_tokens</strong> `integer`

          总Token数量。仅vidu-i2.5系列返回。

          <strong>credits\_consumed</strong> `number`

          本次任务消耗的积分数量（数值类型的消耗量），仅vidu-i2.5系列返回，由`usage`中的Token用量计算：

          `积分 = （input_tokens_details.image_tokens × 54 + input_tokens_details.text_tokens × 34 + output_tokens × 200） / 31250`

          按小数点后两位向上取整。Token用量全部为0时，分子按625000计，积分 = 625000 / 31250 = 20，即`credits_consumed`为20。

          示例：积分 =（0 × 54 + 120 × 34 + 180 × 200） / 31250 = 1.28256，按小数点后两位向上取整得1.29。
        </Accordion>

        <strong>request\_id</strong>`string`

        请求唯一标识。可用于请求明细溯源和问题排查。

        <strong>code</strong>`string`

        请求失败的错误码。请求成功时不会返回此参数，详情请参见[错误码](/zh/model-studio/error-code)。

        <strong>message</strong>`string`

        请求失败的详细信息。请求成功时不会返回此参数，详情请参见[错误码](/zh/model-studio/error-code)。
      </td>

      <td>
        <Tabs>
          <Tab title="任务执行成功">
            ```json
            {
                "request_id": "f584a817-6e00-9841-961a-49f7382a03d4",
                "output": {
                    "task_id": "6404d4ec-4cdf-45b5-8d7d-3d429c6baed5",
                    "task_status": "SUCCEEDED",
                    "submit_time": "2026-07-13 20:27:41.291",
                    "scheduled_time": "2026-07-13 20:27:41.320",
                    "end_time": "2026-07-13 20:28:39.767",
                    "finished": true,
                    "choices": [
                        {
                            "finish_reason": "stop",
                            "message": {
                                "role": "assistant",
                                "content": [
                                    {
                                        "image": "https://example.com/generated-image.png",
                                        "type": "image"
                                    }
                                ]
                            }
                        }
                    ]
                },
                "usage": {
                    "SR": "2K",
                    "size": "2048*2048",
                    "image_count": 1
                }
            }
            ```
          </Tab>

          <Tab title="任务执行成功（vidu-i2.5系列）">
            ```json
            {
                "request_id": "f584a817-6e00-9841-961a-49f7382a03d4",
                "output": {
                    "task_id": "6404d4ec-4cdf-45b5-8d7d-3d429c6baed5",
                    "task_status": "SUCCEEDED",
                    "submit_time": "2026-12-02 10:27:41.291",
                    "scheduled_time": "2026-12-02 10:27:41.320",
                    "end_time": "2026-12-02 10:28:39.767",
                    "finished": true,
                    "choices": [
                        {
                            "finish_reason": "stop",
                            "message": {
                                "role": "assistant",
                                "content": [
                                    {
                                        "image": "https://example.com/generated-image.png",
                                        "type": "image"
                                    }
                                ]
                            }
                        }
                    ]
                },
                "usage": {
                    "SR": "1080",
                    "size": "1024*1024",
                    "image_count": 1,
                    "input_tokens": 120,
                    "input_tokens_details": {
                        "image_tokens": 0,
                        "text_tokens": 120
                    },
                    "output_tokens": 180,
                    "output_tokens_details": {
                        "image_tokens": 180,
                        "text_tokens": 0
                    },
                    "total_tokens": 300,
                    "credits_consumed": 1.29
                }
            }
            ```
          </Tab>

          <Tab title="任务执行异常">
            如果因为某种原因导致任务执行失败，将返回相关信息，可以通过code和message字段明确指示错误原因。请参见[错误码](/zh/model-studio/error-code)进行解决。

            ```json
            {
                "request_id": "1f015514-b04c-9190-b4dd-8ba11bb15708",
                "output": {
                    "task_id": "ccae6c03-fe9f-48fd-b3d6-a524c4707f17",
                    "task_status": "FAILED",
                    "submit_time": "2026-07-13 20:27:50.654",
                    "scheduled_time": "2026-07-13 20:27:50.689",
                    "end_time": "2026-07-13 20:27:51.090",
                    "code": "InvalidParameter",
                    "message": "Missing required field 'parameters.n' in request body"
                }
            }
            ```
          </Tab>
        </Tabs>
      </td>
    </tr>
  </tbody>
</table>

## 错误码 <span id="OajFO" />

如果模型调用失败并返回报错信息，请参见[错误码](/zh/model-studio/error-code)进行解决。

## 可用尺寸列表 <span id="vidu_sizes_h2" />

### vidu-image、vidu-image-pro、vidu-image-lite <span id="vidu_sizes_m1_h3" />

<table style={{ display: "table", tableLayout: "fixed", width: "100%" }}><colgroup><col style={{ width: "15%" }} /><col style={{ width: "85%" }} /></colgroup><thead><tr><th><p><strong>分辨率</strong></p></th><th><p><strong>支持尺寸</strong></p></th></tr></thead><tbody><tr><td><p>1K</p></td><td><p>1024\*1024、720\*1440、1440\*720、1024\*768、768\*1024、1920\*1088、1088\*1920、1536\*1024、1024\*1536、1920\*816、816\*1920</p></td></tr><tr><td><p>2K</p></td><td><p>2048\*2048、1088\*2160、2160\*1088、2736\*2048、2048\*2736、2560\*1440、1440\*2560、3072\*2048、2048\*3072、2560\*1104、1104\*2560</p></td></tr><tr><td><p>4K</p></td><td><p>2880\*2880、1440\*2880、2880\*1440、3312\*2480、2480\*3312、3840\*2160、2160\*3840、3520\*2352、2352\*3520、3840\*1648、1648\*3840</p></td></tr></tbody></table>

### viduq3-fast、viduq3.1-fast <span id="vidu_sizes_m2_h3" />

vidu/viduq3-fast\_reference2image和vidu/viduq3.1-fast\_reference2image支持的尺寸相同。传入`size`时，服务端会将其映射为分辨率与画幅比例，此时请求中的`aspect_ratio`会被忽略。

<table style={{ display: "table", tableLayout: "fixed", width: "100%" }}><colgroup><col style={{ width: "15%" }} /><col style={{ width: "85%" }} /></colgroup><thead><tr><th><p><strong>分辨率</strong></p></th><th><p><strong>支持尺寸</strong></p></th></tr></thead><tbody><tr><td><p>1K</p></td><td><p>1024\*1024、768\*1376、848\*1264、896\*1200、928\*1152、1152\*928、1200\*896、1264\*848、1376\*768、1584\*672、512\*2064、2064\*512、352\*2928、2928\*352</p></td></tr><tr><td><p>2K</p></td><td><p>2048\*2048、1536\*2752、1696\*2528、1792\*2400、1856\*2304、2304\*1856、2400\*1792、2528\*1696、2752\*1536、3168\*1344、1024\*4128、4128\*1024、704\*5856、5856\*704</p></td></tr><tr><td><p>4K</p></td><td><p>4096\*4096、3072\*5504、3392\*5056、3584\*4800、3712\*4608、4608\*3712、4800\*3584、5056\*3392、5504\*3072、6336\*2688、2048\*8256、8256\*2048、1408\*11712、11712\*1408</p></td></tr></tbody></table>

### viduq2-pro <span id="vidu_sizes_m3_h3" />

<table style={{ display: "table", tableLayout: "fixed", width: "100%" }}><colgroup><col style={{ width: "15%" }} /><col style={{ width: "85%" }} /></colgroup><thead><tr><th><p><strong>分辨率</strong></p></th><th><p><strong>支持尺寸</strong></p></th></tr></thead><tbody><tr><td><p>1K</p></td><td><p>1024\*1024、768\*1376、848\*1264、896\*1200、928\*1152、1152\*928、1200\*896、1264\*848、1376\*768、1584\*672</p></td></tr><tr><td><p>2K</p></td><td><p>2048\*2048、1536\*2752、1696\*2528、1792\*2400、1856\*2304、2304\*1856、2400\*1792、2528\*1696、2752\*1536、3168\*1344</p></td></tr><tr><td><p>4K</p></td><td><p>4096\*4096、3072\*5504、3392\*5056、3584\*4800、3712\*4608、4608\*3712、4800\*3584、5056\*3392、5504\*3072、6336\*2688</p></td></tr></tbody></table>

### viduq2-fast <span id="vidu_sizes_m4_h3" />

<table style={{ display: "table", tableLayout: "fixed", width: "100%" }}><colgroup><col style={{ width: "15%" }} /><col style={{ width: "85%" }} /></colgroup><thead><tr><th><p><strong>分辨率</strong></p></th><th><p><strong>支持尺寸</strong></p></th></tr></thead><tbody><tr><td><p>1K</p></td><td><p>1024\*1024、768\*1376、848\*1264、896\*1200、928\*1152、1152\*928、1200\*896、1264\*848、1376\*768、1584\*672</p></td></tr></tbody></table>

### vidu-i2.5-fos、vidu-i2.5-solis <span id="vidu_sizes_m5_h3" />

vidu/vidu-i2.5-fos\_reference2image和vidu/vidu-i2.5-solis\_reference2image不使用固定尺寸表，支持满足约束的自定义尺寸：不传`size`或传`auto`（不区分大小写）时由模型决定尺寸；显式传入时须同时满足以下约束，否则返回参数错误：

- 宽、高均为正整数，且都是16的倍数。
- 最长边不超过3840像素。
- 宽高比在1:3～3:1之间（含两端）。
- 总像素数在655360～8294400之间（含两端）；满足最长边限制不代表满足总像素限制。

有效示例：`1088*720`、`1024*1024`、`1536*1024`、`1024*1536`、`2048*2048`、`3840*2160`。无效示例：`512*512`（总像素数不足）、`4096*4096`（最长边及总像素数超限）。
