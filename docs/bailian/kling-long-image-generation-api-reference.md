> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 可灵-长图生成 API 参考

> 可灵长图生成模型可生成电商详情页或网页设计长图。本文介绍异步创建任务、请求参数及查询生成结果的方法。

支持模型：kling/kling-v4-long-image-generation。每次任务生成一张完整长图；电商详情页中的多个内容模块不会分别返回为多张图片。

## 创建长图生成任务

### 请求地址

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/image-generation/generation</code></div>
</div>

### 调用准备

1. 在[百炼控制台](https://bailian.console.aliyun.com/cn-beijing/model/market)搜索可灵模型，并按页面提示开通模型服务。

2. 在[API Key 管理](https://bailian.console.aliyun.com/cn-beijing/model/settings/api-key)页面获取北京地域的 API Key。以下 curl 示例使用 Bash，先将 API Key 配置到环境变量：

   ```bash
   export DASHSCOPE_API_KEY="YOUR_API_KEY"
   ```

3. 在[业务空间管理](https://bailian.console.aliyun.com/cn-beijing/settings/workspace)页面获取业务空间 ID，将请求地址中的 `{WorkspaceId}` 替换为该值。

4. 准备符合下方规格的参考图，可使用 HTTP/HTTPS URL 或 Base64 编码数据。电商详情页必须提供商品图，网页设计可不提供参考图。以下请求示例已提供参考图 URL，也可替换为自己的图片。

长图生成采用异步调用，一般耗时 2～5 分钟。提交后保存 `output.task_id`，再[查询任务结果](#查询任务结果)。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ### 请求头

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Content-Type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          请求内容类型，固定为 `application/json`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          使用百炼 API Key 进行身份认证，格式为 `Bearer <API Key>`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>X-DashScope-Async</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          启用异步处理，固定为 `enable`。缺少此请求头会返回错误 `current user api does not support synchronous calls`。
        </div>
      </div>

      <div className="rkb-api-group">
        ### 请求体

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          模型 ID，固定为 kling/kling-v4-long-image-generation。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>input</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

          输入内容。

          <Accordion title="属性" defaultOpen>
            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>messages</code><span className="rkb-api-type">array</span><span className="rkb-api-required">必填</span></div>

                消息数组，仅支持单轮输入，数组中有且只有一个消息对象。

                <Accordion title="消息对象属性" defaultOpen>
                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

                      消息角色，设置为 `user`。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array</span><span className="rkb-api-required">必填</span></div>

                      消息内容，包含一段非空文本和按场景传入的参考图。

                      <Accordion title="内容对象属性" defaultOpen>
                        <div className="rkb-api-children">
                          <div className="rkb-api-field">
                            <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                            提示词，用于描述长图的内容、风格和排版。`content` 数组中有且只有一段非空文本。

                            - 纯英文：不超过 166,000 个字符。
                            - 纯非英文：不超过 71,000 个字符。
                            - 混合输入：英文字符数 ÷ 166,000 + 非英文字符数 ÷ 71,000 ≤ 1。

                            使用 `<<<image_1>>>`、`<<<image_2>>>` 引用参考图，序号对应参考图在 `content` 数组中出现的顺序。
                          </div>

                          <div className="rkb-api-field">
                            <div className="rkb-api-field-head"><code>image</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

                            参考图，支持 HTTP/HTTPS URL 或 Base64 编码数据。

                            - `skill=ecommerce`：必须提供 1～3 张商品参考图。
                            - `skill=webpage`：参考图可选，最多提供 1 张风格参考图和 1 张主体参考图，并通过 `image_type` 区分。

                            图像规格：

                            - 格式：JPG、JPEG、PNG。
                            - 文件大小：不超过 30 MB。
                            - 宽和高：均不小于 300 像素。
                            - 宽高比：2:5～5:2。
                          </div>

                          <div className="rkb-api-field">
                            <div className="rkb-api-field-head"><code>image\_type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

                            仅用于网页设计。`skill=webpage` 且传入参考图时，每张参考图都必须指定此字段：

                            - `style`：参考图的视觉风格与排版风格。
                            - `subject`：保留参考图中的主体元素，并围绕主体进行设计。

                            每种类型最多提供一张参考图。电商详情页不可传入此字段。
                          </div>
                        </div>
                      </Accordion>
                    </div>
                  </div>
                </Accordion>
              </div>
            </div>
          </Accordion>

          <Note>
            长图生成不支持 `input.element_list` 主体列表。传入该参数会返回 `InvalidParameter`。网页设计的主体参考图通过 `content` 中的 `image` 和 `image_type=subject` 指定。
          </Note>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>parameters</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

          长图生成参数。

          <Accordion title="属性" defaultOpen>
            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>skill</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                长图生成场景：

                - `ecommerce`：生成电商详情页。
                - `webpage`：生成网页设计长图。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>length</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

                电商详情页的长度，仅 `skill=ecommerce` 时生效：

                - `short`：约 2～5 个内容模块。
                - `medium`：默认值，约 6～10 个内容模块。
                - `long`：约 11～18 个内容模块。

                内容模块是长图中的功能页，最终仍返回一张完整长图。网页设计传入此参数不生效。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>resolution</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

                输出长图的清晰度档位：

                - `1k`：默认值。
                - `2k`。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>watermark</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

                是否额外生成含水印的图片：

                - `false`：默认值，不额外生成含水印图片。
                - `true`：额外生成含水印图片。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>n</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

                长图生成固定输出一张图片，此参数只能设为 `1` 或不传。
              </div>

              <Note>
                长图的尺寸由模型按内容决定。传入 `parameters.aspect_ratio` 或 `parameters.result_type` 不生效。
              </Note>
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples" style={{ "--rkb-api-code-max-height": "none" }}>
      ### 请求示例

      <Tabs>
        <Tab title="电商详情页">
          此示例使用一张陶瓷兔子商品图，生成包含约 11～18 个内容模块的完整长图。

          ```bash title="请求示例"
          curl --location 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/image-generation/generation' \
            --header 'X-DashScope-Async: enable' \
            --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
            --header 'Content-Type: application/json' \
            --data '{
              "model": "kling/kling-v4-long-image-generation",
              "input": {
                "messages": [
                  {
                    "role": "user",
                    "content": [
                      {"text": "为<<<image_1>>>中的商品制作电商详情页，展示商品外观、功能细节和使用场景"},
                      {"image": "https://wanx.alicdn.com/material/20250318/description_edit_with_mask_3.jpeg"}
                    ]
                  }
                ]
              },
              "parameters": {
                "skill": "ecommerce",
                "length": "long",
                "resolution": "1k",
                "watermark": false
              }
            }'
          ```
        </Tab>

        <Tab title="网页设计">
          此示例使用城市照片作为风格参考图、陶瓷兔子商品图作为主体参考图。也可以不传参考图，仅通过提示词生成网页设计长图。

          ```bash title="请求示例"
          curl --location 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/aigc/image-generation/generation' \
            --header 'X-DashScope-Async: enable' \
            --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
            --header 'Content-Type: application/json' \
            --data '{
              "model": "kling/kling-v4-long-image-generation",
              "input": {
                "messages": [
                  {
                    "role": "user",
                    "content": [
                      {"text": "参考<<<image_1>>>中的建筑线条与冷色调，设计陶瓷摆件品牌官网首页，商品主体参考<<<image_2>>>"},
                      {"image": "https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260310/rdsgaa/image+%2815%29.png", "image_type": "style"},
                      {"image": "https://wanx.alicdn.com/material/20250318/description_edit_with_mask_3.jpeg", "image_type": "subject"}
                    ]
                  }
                ]
              },
              "parameters": {
                "skill": "webpage",
                "resolution": "1k"
              }
            }'
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ### 返回参数

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">object</span></div>

          任务信息。

          <Accordion title="属性" defaultOpen>
            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>task\_status</code><span className="rkb-api-type">string</span></div>

                任务状态，提交成功后为 `PENDING`，表示任务排队中。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span></div>

                任务 ID，用于查询任务状态与结果。查询有效期为 24 小时。
              </div>
            </div>
          </Accordion>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          请求唯一标识，用于请求溯源和问题排查。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>code</code><span className="rkb-api-type">string</span></div>

          请求失败时返回的错误码。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>message</code><span className="rkb-api-type">string</span></div>

          请求失败时返回的错误描述。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples" style={{ "--rkb-api-code-max-height": "none" }}>
      ### 响应示例

      <Tabs>
        <Tab title="提交成功">
          保存 `output.task_id`，用于后续查询。

          ```json title="响应示例"
          {
            "output": {
              "task_status": "PENDING",
              "task_id": "0385dc79-5ff8-4d82-bcb6-xxxxxx"
            },
            "request_id": "4909100c-7b5a-9f92-bfe5-xxxxxx"
          }
          ```
        </Tab>

        <Tab title="提交失败">
          以下为参数校验失败的响应结构示例。电商详情页必须提供 1～3 张商品参考图。

          ```json title="响应示例"
          {
            "request_id": "a4d78a5f-655f-9639-8437-xxxxxx",
            "code": "InvalidParameter",
            "message": "ecommerce long image requires 1 to 3 reference images"
          }
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## 查询任务结果

### 请求地址

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/tasks/\{task\_id}</code></div>
</div>

将 `{WorkspaceId}` 替换为真实业务空间 ID，将 `{task_id}` 替换为提交任务时返回的 `output.task_id`。

<Note>
  - 建议每 5 秒查询一次任务状态。`PENDING` 和 `RUNNING` 表示尚未完成，`SUCCEEDED` 表示成功，`FAILED` 表示失败。
  - 任务 ID 的查询有效期为 24 小时，过期后返回 `UNKNOWN`。
  - 查询接口默认 RPS 为 20。异步任务的批量查询、取消和回调配置，请参见[管理异步任务](/zh/model-studio/manage-asynchronous-tasks)及[异步任务事件通知](/zh/model-studio/async-task-api)。
</Note>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ### 请求头

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          使用百炼 API Key 进行身份认证，格式为 `Bearer <API Key>`。
        </div>
      </div>

      <div className="rkb-api-group">
        ### 路径参数

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          提交任务时返回的任务 ID。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples" style={{ "--rkb-api-code-max-height": "none" }}>
      ### 请求示例

      ```bash title="请求示例"
      curl --request GET 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/tasks/{task_id}' \
        --header "Authorization: Bearer $DASHSCOPE_API_KEY"
      ```
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ### 返回参数

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">object</span></div>

          任务状态及生成结果。

          <Accordion title="属性" defaultOpen>
            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>task\_id</code><span className="rkb-api-type">string</span></div>

                任务 ID。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>task\_status</code><span className="rkb-api-type">string</span></div>

                任务状态：

                - `PENDING`：排队中。
                - `RUNNING`：处理中。
                - `SUCCEEDED`：执行成功。
                - `FAILED`：执行失败。
                - `CANCELED`：已取消。
                - `UNKNOWN`：任务不存在或状态未知。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>submit\_time</code><span className="rkb-api-type">string</span></div>

                任务提交时间。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>scheduled\_time</code><span className="rkb-api-type">string</span></div>

                任务开始执行的时间。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>end\_time</code><span className="rkb-api-type">string</span></div>

                任务结束时间。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>finished</code><span className="rkb-api-type">boolean</span></div>

                任务是否已完成。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>code</code><span className="rkb-api-type">string</span></div>

                任务执行失败时返回的错误码。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>message</code><span className="rkb-api-type">string</span></div>

                任务执行失败时返回的错误描述。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>choices</code><span className="rkb-api-type">array</span></div>

                模型输出，数组中包含一个结果对象。

                <Accordion title="结果对象属性" defaultOpen>
                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>finish\_reason</code><span className="rkb-api-type">string</span></div>

                      生成停止的原因，正常完成时为 `stop`。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>message</code><span className="rkb-api-type">object</span></div>

                      模型返回的消息。

                      <Accordion title="属性" defaultOpen>
                        <div className="rkb-api-children">
                          <div className="rkb-api-field">
                            <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span></div>

                            消息角色，固定为 `assistant`。
                          </div>

                          <div className="rkb-api-field">
                            <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array</span></div>

                            生成的长图内容。

                            <Accordion title="内容对象属性" defaultOpen>
                              <div className="rkb-api-children">
                                <div className="rkb-api-field">
                                  <div className="rkb-api-field-head"><code>image</code><span className="rkb-api-type">string</span></div>

                                  生成长图的 URL，默认生成 PNG 格式的图像。有效期为 30 天，请及时下载并保存。
                                </div>

                                <div className="rkb-api-field">
                                  <div className="rkb-api-field-head"><code>watermark\_image</code><span className="rkb-api-type">string</span></div>

                                  含水印长图的 URL。仅在开启水印且生成对应资源时返回此字段，否则字段不存在。
                                </div>

                                <div className="rkb-api-field">
                                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                                  输出内容类型，固定为 `image`。
                                </div>
                              </div>
                            </Accordion>
                          </div>
                        </div>
                      </Accordion>
                    </div>
                  </div>
                </Accordion>
              </div>
            </div>
          </Accordion>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object</span></div>

          生成结果的用量统计，仅统计成功的结果。

          <Accordion title="属性" defaultOpen>
            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>size</code><span className="rkb-api-type">string</span></div>

                长图尺寸，格式为 `宽*高`，由模型按内容决定。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>image\_count</code><span className="rkb-api-type">integer</span></div>

                生成成功的图片数量，长图生成成功时为 `1`。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>SR</code><span className="rkb-api-type">string</span></div>

                生成长图的清晰度档位，取值为 `1k` 或 `2k`。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>input\_image\_count</code><span className="rkb-api-type">integer</span></div>

                输入参考图的数量。网页设计未传参考图时为 `0`。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>skill</code><span className="rkb-api-type">string</span></div>

                长图生成场景：

                - `ecommerce`：电商详情页。
                - `webpage`：网页设计。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>length</code><span className="rkb-api-type">string</span></div>

                电商详情页的长度，仅 `skill=ecommerce` 时返回：

                - `short`：短。
                - `medium`：中。
                - `long`：长。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>credits\_consumed</code><span className="rkb-api-type">number</span></div>

                本任务消耗的积分数，最多包含 3 位小数。积分口径与可灵官网一致。

                示例值：222.4。
              </div>
            </div>
          </Accordion>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          请求唯一标识，用于请求溯源和问题排查。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>code</code><span className="rkb-api-type">string</span></div>

          请求失败时返回的错误码。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>message</code><span className="rkb-api-type">string</span></div>

          请求失败时返回的错误描述。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples" style={{ "--rkb-api-code-max-height": "none" }}>
      ### 响应示例

      <Tabs>
        <Tab title="任务执行成功">
          以下为电商详情页使用 3 张参考图、`2k` 清晰度和 `long` 长度的成功响应结构示例。生成 URL、尺寸及时间以实际返回为准。

          ```json title="响应示例"
          {
            "output": {
              "task_id": "2c502d25-12a9-4517-8972-xxxxxx",
              "task_status": "SUCCEEDED",
              "submit_time": "2026-12-03 10:00:00.000",
              "scheduled_time": "2026-12-03 10:00:01.000",
              "end_time": "2026-12-03 10:03:00.000",
              "finished": true,
              "choices": [
                {
                  "finish_reason": "stop",
                  "message": {
                    "role": "assistant",
                    "content": [
                      {
                        "image": "https://YOUR_RESULT_HOST/long-image.png",
                        "type": "image"
                      }
                    ]
                  }
                }
              ]
            },
            "usage": {
              "size": "2048*47565",
              "image_count": 1,
              "SR": "2k",
              "input_image_count": 3,
              "skill": "ecommerce",
              "length": "long",
              "credits_consumed": 222.4
            },
            "request_id": "95146d89-9d70-481a-8c16-xxxxxx"
          }
          ```
        </Tab>

        <Tab title="任务执行失败">
          以下为任务执行失败的响应结构示例，失败原因通过 `output.code` 和 `output.message` 返回。

          ```json title="响应示例"
          {
            "output": {
              "task_id": "2c502d25-12a9-4517-8972-xxxxxx",
              "task_status": "FAILED",
              "code": "DataInspectionFailed",
              "message": "Output data may contain inappropriate content."
            },
            "request_id": "95146d89-9d70-481a-8c16-xxxxxx"
          }
          ```
        </Tab>

        <Tab title="查询请求失败">
          以下为查询请求失败的响应结构示例，可根据 `code` 和 `message` 排查错误。此类请求错误不代表任务执行结果；任务是否执行失败以 `output.task_status` 为准。

          ```json title="响应示例"
          {
            "code": "InvalidApiKey",
            "message": "No API-key provided.",
            "request_id": "7438d53d-6eb8-4596-8835-xxxxxx"
          }
          ```
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## 错误码 <span id="OajFO" />

如果模型调用失败并返回报错信息，请参见[错误码](/zh/model-studio/error-code)进行解决。
