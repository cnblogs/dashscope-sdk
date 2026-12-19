> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询模型列表

> 查询百炼平台上可用的模型列表，支持按模型作者、模态类型、模型能力、部署模式等条件筛选，并获取模型的定价和上下文长度等信息。

<meta property="og:title" content="查询模型列表" />

<span id="a1b2c3d4e5f010" />

<span id="前提条件" />

<div className="rkb-api workspace-id-pilot">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <span id="a1b2c3d4e5f020" />

      <span id="请求说明" />

      <span id="请求地址" />

      <div className="api-host-regions">
        <div className="api-host-region-fallback">
          <Tabs>
            <Tab title="华北2（北京）">
              <div className="rkb-api-endpoint" role="group" aria-label="华北2（北京）"><span className="rkb-api-method">GET</span><code><span>https</span>://WorkspaceId.cn-beijing.maas.aliyuncs.com/api/v1/models</code></div>
            </Tab>

            <Tab title="新加坡">
              <div className="rkb-api-endpoint" role="group" aria-label="新加坡"><span className="rkb-api-method">GET</span><code><span>https</span>://WorkspaceId.ap-southeast-1.maas.aliyuncs.com/api/v1/models</code></div>
            </Tab>

            <Tab title="中国香港">
              <div className="rkb-api-endpoint" role="group" aria-label="中国香港"><span className="rkb-api-method">GET</span><code><span>https</span>://WorkspaceId.cn-hongkong.maas.aliyuncs.com/api/v1/models</code></div>
            </Tab>

            <Tab title="日本（东京）">
              <div className="rkb-api-endpoint" role="group" aria-label="日本（东京）"><span className="rkb-api-method">GET</span><code><span>https</span>://WorkspaceId.ap-northeast-1.maas.aliyuncs.com/api/v1/models</code></div>
            </Tab>

            <Tab title="德国（法兰克福）">
              <div className="rkb-api-endpoint" role="group" aria-label="德国（法兰克福）"><span className="rkb-api-method">GET</span><code><span>https</span>://WorkspaceId.eu-central-1.maas.aliyuncs.com/api/v1/models</code></div>
            </Tab>

            <Tab title="美国（弗吉尼亚）">
              <div className="rkb-api-endpoint" role="group" aria-label="美国（弗吉尼亚）"><span className="rkb-api-method">GET</span><code><span>https</span>://dashscope-us.aliyuncs.com/api/v1/models</code></div>
            </Tab>
          </Tabs>
        </div>
      </div>

      <p className="workspace-id-save-status" />

      <div className="rkb-api-group">
        ## 请求头

        <div className="rkb-api-field workspace-id-authorization">
          <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">String</span><span className="rkb-api-required">必填</span></div>

          格式为 `Bearer <API Key>`。在所选地域的 [API Key 管理](https://bailian.console.aliyun.com/cn-beijing/model/settings/api-key)页面选择业务空间并获取 API Key。
        </div>
      </div>

      <span id="a1b2c3d4e5f100" />

      <span id="请求参数" />

      <span id="查询参数-query-string" />

      <div className="rkb-api-group">
        ## 查询参数

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">String</span><span className="rkb-api-optional">可选</span></div>

          按模型名称进行模糊搜索。示例：`qwen`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">String</span><span className="rkb-api-optional">可选</span></div>

          按模型 ID 进行精确查询。示例：`qwen3.8-max`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>language</code><span className="rkb-api-type">String</span><span className="rkb-api-optional">可选</span></div>

          返回结果的语言。

          - `zh-CN`：中文
          - `en-US`：英文
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page\_no</code><span className="rkb-api-type">Integer</span><span className="rkb-api-optional">可选</span></div>

          页码，从 1 开始。默认值：`1`。查询后续页时递增 `page_no`，根据响应中 `output` 下的 `total` 字段判断是否读完。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page\_size</code><span className="rkb-api-type">Integer</span><span className="rkb-api-optional">可选</span></div>

          每页返回的模型数量。默认值：`20`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>providers</code><span className="rkb-api-type">Array\[String]</span><span className="rkb-api-optional">可选</span></div>

          按模型作者筛选。DashScope Python SDK 2.x 的 `provider` 参数只在客户端筛选当前页，返回对象的 `total_count` 仍为筛选前的总数。

          <span id="accordion-providers-可选值" />

          <Accordion title="点击查看可选值">
            - `qwen`：阿里巴巴-千问
            - `zhipu-ai`：智谱AI
            - `wan`：阿里巴巴-万相
            - `qwen-domain-model`：阿里巴巴-领域模型
            - `mini-max`：MiniMax
            - `moonshot-ai`：月之暗面
            - `deepseek`：DeepSeek
            - `happyhorse`：阿里巴巴-HappyHorse
            - `kling`：可灵AI
            - `pixverse`：PixVerse
            - `vidu`：Vidu
            - `tripo`：Tripo
            - `xiaomi`：小米MiMo
            - `happywan`：阿里巴巴-HappyWan
          </Accordion>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>inference\_providers</code><span className="rkb-api-type">Array\[String]</span><span className="rkb-api-optional">可选</span></div>

          按推理服务供应商筛选。

          <span id="accordion-inference-providers-可选值" />

          <Accordion title="点击查看可选值">
            - `aliyun-bailian`：阿里云百炼
            - `alibaba-cloud-modelstudio`：Alibaba Cloud Model Studio
            - `siliconflow`：硅基流动
            - `moonshot`：Kimi
            - `mini-max`：MiniMax
            - `kling`：Kling AI
            - `vidu`：Vidu
            - `pixverse`：PixVerse
            - `vanchin`：快手万擎
            - `xiaomi`：小米MiMo
            - `zhipu-ai`：Zhipu AI
            - `tripo`：Tripo
          </Accordion>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>capabilities</code><span className="rkb-api-type">Array\[String]</span><span className="rkb-api-optional">可选</span></div>

          按文本生成、深度思考等模型能力筛选。此参数需通过 HTTP API 使用。

          <span id="accordion-capabilities-可选值" />

          <Accordion title="点击查看可选值">
            - `Reasoning`：深度思考
            - `VU`：视觉理解
            - `IG`：图片生成
            - `VG`：视频生成
            - `ASR`：语音识别
            - `TTS`：语音合成
            - `ME`：多模态向量
            - `Realtime-Omni`：实时全模态
            - `Multimodal-Omni`：全模态
            - `Realtime-Text-to-Speech`：实时语音合成
            - `TG`：文本生成
            - `TR`：文本向量
            - `Realtime-ASR`：实时语音识别
            - `Realtime-Audio-Translate`：实时语音翻译
            - `3D-generation`：3D 生成
            - `Realtime-Chatting`：实时语音对话

            传入多个值时重复参数名，例如 `capabilities=TG&capabilities=Reasoning`，返回支持文本生成或深度思考的模型。
          </Accordion>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>features</code><span className="rkb-api-type">Array\[String]</span><span className="rkb-api-optional">可选</span></div>

          按模型特性筛选，如 function calling 和结构化输出。 此参数需通过 HTTP API 使用。

          <span id="accordion-features-可选值" />

          - `model-experience`：模型体验
          - `function-calling`：function calling
          - `structured-outputs`：结构化输出
          - `web-search`：联网搜索
          - `prefix-completion`：前缀续写
          - `cache`：cache缓存
          - `batch`：批量推理
          - `fine-tuning`：模型调优
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>context\_window</code><span className="rkb-api-type">Integer</span><span className="rkb-api-optional">可选</span></div>

          按上下文长度筛选，返回上下文长度严格小于该值的模型。示例：`20000`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>service\_site</code><span className="rkb-api-type">String</span><span className="rkb-api-optional">可选</span></div>

          按部署模式筛选。不传时返回所有部署模式的模型。

          <span id="accordion-service-site-可选值" />

          - `global`：全球
          - `international`：国际
          - `asia-pacific-china`：中国
          - `cn-hongkong`：中国香港
          - `european-union`：欧盟
          - `united-states`：美国
          - `japan`：日本
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>supports</code><span className="rkb-api-type">Array\[String]</span><span className="rkb-api-optional">可选</span></div>

          按模型支持的应用场景筛选。默认值：`inference`。

          <span id="accordion-supports-可选值" />

          - `inference`：支持推理的模型
          - `deploy`：支持部署的模型
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>deployment\_methods</code><span className="rkb-api-type">Array\[String]</span><span className="rkb-api-optional">可选</span></div>

          按部署方式筛选。

          <span id="accordion-deployment-methods-可选值" />

          - `ptu`：预置吞吐量（Provisioned Throughput Unit）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>deployment\_ptu\_service\_tiers</code><span className="rkb-api-type">Array\[String]</span><span className="rkb-api-optional">可选</span></div>

          按 PTU 类型筛选，使用时需同时设置 `deployment_methods` 包含 `ptu`。
        </div>
      </div>

      <span id="返回说明" />

      ## 返回参数 <span id="a1b2c3d4e5f300" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>code</code><span className="rkb-api-type">String | null</span></div>

          错误码。查询成功时为 `null`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>message</code><span className="rkb-api-type">String | null</span></div>

          错误信息。查询成功时为 `null`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>success</code><span className="rkb-api-type">Boolean</span></div>

          查询是否成功。
        </div>

        <div className="rkb-api-field">
          <span id="accordion-output-models" />

          <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">Object</span></div>

          模型列表及分页信息。

          <Accordion title="查看子字段">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>total</code><span className="rkb-api-type">Number</span></div>

              符合条件的模型总数。DashScope Python SDK 2.x 在返回对象的 `total_count` 字段中提供该值。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>page\_no</code><span className="rkb-api-type">Number</span></div>

              当前页码。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>page\_size</code><span className="rkb-api-type">Number</span></div>

              每页条数。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>models</code><span className="rkb-api-type">Array\[Object]</span></div>

              模型列表，每个元素为一个模型对象。分页响应示例仅保留一条模型记录。

              <Accordion title="查看子字段">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">String</span></div>

                  模型 ID，用于 API 调用时指定模型。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">String</span></div>

                  模型的名称。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">String</span></div>

                  模型的功能描述。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>provider</code><span className="rkb-api-type">String</span></div>

                  模型作者，如 `qwen`。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>capabilities</code><span className="rkb-api-type">Array\[String]</span></div>

                  模型支持的能力，取值与查询参数 `capabilities` 一致。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>inference\_provider</code><span className="rkb-api-type">String</span></div>

                  推理服务供应商，如 `aliyun-bailian`。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>features</code><span className="rkb-api-type">Array\[String]</span></div>

                  模型支持的特性，取值与查询参数 `features` 一致。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>prices</code><span className="rkb-api-type">Array\[Object]</span></div>

                  模型定价信息，按计费区间返回。

                  <Accordion title="查看子字段">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>prices</code><span className="rkb-api-type">Array\[Object]</span></div>

                      该计费区间的价格列表。

                      <Accordion title="查看子字段">
                        - `type`：计费项。
                        - `price`：单价。
                        - `price_unit`：单位，如“每百万tokens”。
                        - `price_name`：价格描述，如“输入”。
                        - `time_band`（String）：该价格条目的时段标识。示例值为 `standard`。
                      </Accordion>
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>range\_name</code><span className="rkb-api-type">String</span></div>

                      分段名称。无分段计费时为 `Default`，有分段计费时为具体区间，如 `32k<Input<=128k`。
                    </div>
                  </Accordion>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>published\_time</code><span className="rkb-api-type">String</span></div>

                  模型发布时间，格式：`yyyy-MM-dd HH:mm:ss`。可能为 `null`。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>inference\_metadata</code><span className="rkb-api-type">Object</span></div>

                  模型的输入输出模态信息。

                  <Accordion title="查看子字段">
                    - `response_modality`（Array\[String]）：输出模态。
                    - `request_modality`（Array\[String]）：输入模态。

                    输入和输出模态的可选值：

                    - `Text`
                    - `Image`
                    - `Audio`
                    - `Video`
                  </Accordion>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>model\_info</code><span className="rkb-api-type">Object</span></div>

                  模型的上下文长度信息。字段值为 `null` 表示无限制或不适用。

                  <Accordion title="查看子字段">
                    - `context_window`（Integer）：上下文窗口总长度
                    - `max_input_tokens`（Integer）：最大输入 Token 数
                    - `max_output_tokens`（Integer）：最大输出 Token 数
                    - `max_reasoning_tokens`（Integer）：最大推理 Token 数
                    - `reasoning_max_input_tokens`（Integer）：最大输入（思考）
                    - `reasoning_max_output_tokens`（Integer）：最大输出（思考）
                  </Accordion>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>equivalent\_snapshot</code><span className="rkb-api-type">String</span></div>

                  对应的快照模型
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>inference\_offline\_info</code><span className="rkb-api-type">Object</span></div>

                  推理场景下线信息。

                  <Accordion title="查看子字段">
                    下线信息条目（`$`）包含以下字段。

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>offline\_time</code><span className="rkb-api-type">Date</span></div>

                      预计下线时间。
                    </div>
                  </Accordion>
                </div>
              </Accordion>
            </div>
          </Accordion>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">String</span></div>

          请求 ID，用于问题排查。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      <span id="a1b2c3d4e5f400" />

      <span id="请求示例" />

      <span id="a1b2c3d4e5f500" />

      <span id="返回示例" />

      <Tabs>
        <Tab title="默认查询">
          <div className="workspace-id-request" role="group" aria-label="请求示例">
            <CodeGroup dropdown>
              ```bash title="curl"
              curl --get "https://WorkspaceId.cn-beijing.maas.aliyuncs.com/api/v1/models" \
                  -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
                  -d "page_no=1" \
                  -d "page_size=20"
              ```

              ```python title="Python SDK"
              import os
              import dashscope

              client = dashscope.Client(
                  api_key=os.getenv('DASHSCOPE_API_KEY'),
                  base_url="https://WorkspaceId.cn-beijing.maas.aliyuncs.com/api/v1",
              )

              resp = client.models.list(
                  page_no=1,
                  page_size=20,
              )
              # 返回分页对象：resp.models 为当前页模型列表，resp.total_count 为符合条件的模型总数
              print(resp.models)
              ```
            </CodeGroup>
          </div>

          <div className="workspace-id-response" role="group" aria-label="响应示例">
            ```json title="响应示例" height="240" expandable
            {
                "code": null,
                "message": null,
                "success": true,
                "output": {
                    "total": 373,
                    "page_no": 1,
                    "page_size": 20,
                    "models": [
                        {
                            "model": "qwen3.8-max",
                            "name": "Qwen3.8-Max",
                            "description": "2.4万亿参数MoE旗舰，编程与办公能力全面跃升，可自主编程十数天交付完整项目。胜任法律、金融、设计等数百种专业任务，一次对话端到端交付生产级成果。原生视觉理解贯穿规划、执行与验证全流程，支持超长文档与长视频的深度语义解析。长程任务中自主规划与闭环迭代，持续进化。",
                            "provider": "qwen",
                            "capabilities": ["Reasoning", "VU", "TG"],
                            "inference_provider": "aliyun-bailian",
                            "features": ["cache", "function-calling"],
                            "prices": [
                                {
                                    "prices": [
                                        {
                                            "type": "input_token",
                                            "price": "12",
                                            "price_unit": "每百万tokens",
                                            "price_name": "输入",
                                            "time_band": "standard"
                                        },
                                        {
                                            "type": "output_token",
                                            "price": "36",
                                            "price_unit": "每百万tokens",
                                            "price_name": "输出",
                                            "time_band": "standard"
                                        }
                                    ],
                                    "range_name": "Default"
                                }
                            ],
                            "published_time": "2026-08-02 12:14:32",
                            "inference_metadata": {
                                "response_modality": ["Text"],
                                "request_modality": ["Image", "Text", "Video"]
                            },
                            "model_info": {
                                "context_window": 1000000,
                                "max_input_tokens": 991808,
                                "max_output_tokens": 131072,
                                "max_reasoning_tokens": 262144,
                                "reasoning_max_input_tokens": 983616,
                                "reasoning_max_output_tokens": 131072
                            }
                        }
                    ]
                },
                "request_id": "实际请求 ID"
            }
            ```
          </div>
        </Tab>

        <Tab title="按模型 ID 查询">
          <div className="workspace-id-request" role="group" aria-label="请求示例">
            <CodeGroup dropdown>
              ```bash title="curl"
              curl --get "https://WorkspaceId.cn-beijing.maas.aliyuncs.com/api/v1/models" \
                  -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
                  -d "model=qwen3.8-max" \
                  -d "page_no=1" \
                  -d "page_size=20"
              ```

              ```python title="Python SDK"
              import os
              import dashscope

              client = dashscope.Client(
                  api_key=os.getenv("DASHSCOPE_API_KEY"),
                  base_url="https://WorkspaceId.cn-beijing.maas.aliyuncs.com/api/v1",
              )

              model = client.models.get("qwen3.8-max")
              print(model)
              ```
            </CodeGroup>
          </div>

          <div className="workspace-id-response" role="group" aria-label="响应示例">
            ```json title="响应示例" height="240" expandable
            {
                "code": null,
                "message": null,
                "success": true,
                "output": {
                    "total": 1,
                    "page_no": 1,
                    "page_size": 20,
                    "models": [
                        {
                            "model": "qwen3.8-max",
                            "name": "Qwen3.8-Max",
                            "description": "2.4万亿参数MoE旗舰，编程与办公能力全面跃升，可自主编程十数天交付完整项目。胜任法律、金融、设计等数百种专业任务，一次对话端到端交付生产级成果。原生视觉理解贯穿规划、执行与验证全流程，支持超长文档与长视频的深度语义解析。长程任务中自主规划与闭环迭代，持续进化。",
                            "provider": "qwen",
                            "capabilities": ["Reasoning", "VU", "TG"],
                            "inference_provider": "aliyun-bailian",
                            "features": ["cache", "function-calling"],
                            "prices": [
                                {
                                    "prices": [
                                        {
                                            "type": "input_token",
                                            "price": "12",
                                            "price_unit": "每百万tokens",
                                            "price_name": "输入",
                                            "time_band": "standard"
                                        },
                                        {
                                            "type": "output_token",
                                            "price": "36",
                                            "price_unit": "每百万tokens",
                                            "price_name": "输出",
                                            "time_band": "standard"
                                        }
                                    ],
                                    "range_name": "Default"
                                }
                            ],
                            "published_time": "2026-08-02 12:14:32",
                            "inference_metadata": {
                                "response_modality": ["Text"],
                                "request_modality": ["Image", "Text", "Video"]
                            },
                            "model_info": {
                                "context_window": 1000000,
                                "max_input_tokens": 991808,
                                "max_output_tokens": 131072,
                                "max_reasoning_tokens": 262144,
                                "reasoning_max_input_tokens": 983616,
                                "reasoning_max_output_tokens": 131072
                            }
                        }
                    ]
                },
                "request_id": "实际请求 ID"
            }
            ```
          </div>
        </Tab>

        <Tab title="按模型作者查询">
          <div className="workspace-id-request" role="group" aria-label="请求示例">
            ```bash title="请求示例"
            curl --get "https://WorkspaceId.cn-beijing.maas.aliyuncs.com/api/v1/models" \
                -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
                -d "providers=qwen" \
                -d "page_no=1" \
                -d "page_size=100"
            ```
          </div>

          <div className="workspace-id-response" role="group" aria-label="响应示例">
            ```json title="响应示例" height="240" expandable
            {
                "code": null,
                "message": null,
                "success": true,
                "output": {
                    "total": 147,
                    "page_no": 1,
                    "page_size": 100,
                    "models": [
                        {
                            "model": "qwen3.8-max",
                            "name": "Qwen3.8-Max",
                            "description": "2.4万亿参数MoE旗舰，编程与办公能力全面跃升，可自主编程十数天交付完整项目。胜任法律、金融、设计等数百种专业任务，一次对话端到端交付生产级成果。原生视觉理解贯穿规划、执行与验证全流程，支持超长文档与长视频的深度语义解析。长程任务中自主规划与闭环迭代，持续进化。",
                            "provider": "qwen",
                            "capabilities": ["Reasoning", "VU", "TG"],
                            "inference_provider": "aliyun-bailian",
                            "features": ["cache", "function-calling"],
                            "prices": [
                                {
                                    "prices": [
                                        {
                                            "type": "input_token",
                                            "price": "12",
                                            "price_unit": "每百万tokens",
                                            "price_name": "输入",
                                            "time_band": "standard"
                                        },
                                        {
                                            "type": "output_token",
                                            "price": "36",
                                            "price_unit": "每百万tokens",
                                            "price_name": "输出",
                                            "time_band": "standard"
                                        }
                                    ],
                                    "range_name": "Default"
                                }
                            ],
                            "published_time": "2026-08-02 12:14:32",
                            "inference_metadata": {
                                "response_modality": ["Text"],
                                "request_modality": ["Image", "Text", "Video"]
                            },
                            "model_info": {
                                "context_window": 1000000,
                                "max_input_tokens": 991808,
                                "max_output_tokens": 131072,
                                "max_reasoning_tokens": 262144,
                                "reasoning_max_input_tokens": 983616,
                                "reasoning_max_output_tokens": 131072
                            }
                        }
                    ]
                },
                "request_id": "实际请求 ID"
            }
            ```
          </div>
        </Tab>

        <Tab title="按能力查询">
          <div className="workspace-id-request" role="group" aria-label="请求示例">
            ```bash title="请求示例"
            curl --get "https://WorkspaceId.cn-beijing.maas.aliyuncs.com/api/v1/models" \
                -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
                -d "capabilities=TG" \
                -d "page_no=1" \
                -d "page_size=20"
            ```
          </div>

          <div className="workspace-id-response" role="group" aria-label="响应示例">
            ```json title="响应示例" height="240" expandable
            {
                "code": null,
                "message": null,
                "success": true,
                "output": {
                    "total": 108,
                    "page_no": 1,
                    "page_size": 20,
                    "models": [
                        {
                            "model": "qwen3.8-max",
                            "name": "Qwen3.8-Max",
                            "description": "2.4万亿参数MoE旗舰，编程与办公能力全面跃升，可自主编程十数天交付完整项目。胜任法律、金融、设计等数百种专业任务，一次对话端到端交付生产级成果。原生视觉理解贯穿规划、执行与验证全流程，支持超长文档与长视频的深度语义解析。长程任务中自主规划与闭环迭代，持续进化。",
                            "provider": "qwen",
                            "capabilities": ["Reasoning", "VU", "TG"],
                            "inference_provider": "aliyun-bailian",
                            "features": ["cache", "function-calling"],
                            "prices": [
                                {
                                    "prices": [
                                        {
                                            "type": "input_token",
                                            "price": "12",
                                            "price_unit": "每百万tokens",
                                            "price_name": "输入",
                                            "time_band": "standard"
                                        },
                                        {
                                            "type": "output_token",
                                            "price": "36",
                                            "price_unit": "每百万tokens",
                                            "price_name": "输出",
                                            "time_band": "standard"
                                        }
                                    ],
                                    "range_name": "Default"
                                }
                            ],
                            "published_time": "2026-08-02 12:14:32",
                            "inference_metadata": {
                                "response_modality": ["Text"],
                                "request_modality": ["Image", "Text", "Video"]
                            },
                            "model_info": {
                                "context_window": 1000000,
                                "max_input_tokens": 991808,
                                "max_output_tokens": 131072,
                                "max_reasoning_tokens": 262144,
                                "reasoning_max_input_tokens": 983616,
                                "reasoning_max_output_tokens": 131072
                            }
                        }
                    ]
                },
                "request_id": "实际请求 ID"
            }
            ```
          </div>
        </Tab>
      </Tabs>
    </div>
  </div>
</div>

## 错误码 <span id="a1b2c3d4e5f600" />

如果调用失败，会返回错误信息。更多错误码及解决方法，请参见[错误信息](/zh/model-studio/error-code)。

<div dangerouslySetInnerHTML={{__html: "<img class=\"api-host-bootstrap\" src=\"data:image/png;base64,\" alt=\"\" width=\"1\" height=\"1\" onerror=\"this.onerror=null;&#10;const content=this.closest(&#x27;.icms-help-docs-content&#x27;);&#10;if(!content)return;&#10;if(window.modelStudioAPIHost)&#123;window.modelStudioAPIHost.schedule();&#125;&#10;else if(!document.getElementById(&#x27;model-studio-api-host-script&#x27;))&#123;&#10;const script=document.createElement(&#x27;script&#x27;);&#10;script.id=&#x27;model-studio-api-host-script&#x27;;&#10;const origin=location.hostname===&#x27;pre-help.aliyun.com&#x27;?&#x27;https://pre-sfm-cn-doc.alibaba-inc.com&#x27;:location.hostname===&#x27;help.aliyun.com&#x27;?&#x27;https://docs.bailian.console.aliyun.com&#x27;:location.origin;&#10;script.src=origin+&#x27;/api-host.js?v=806f6085eea1&#x27;;&#10;script.onerror=()=>&#123;&#10;script.remove();&#10;if(content.querySelector(&#x27;.api-host-load-error&#x27;))return;&#10;const status=content.querySelector(&#x27;.workspace-id-save-status&#x27;)||document.createElement(&#x27;p&#x27;);&#10;status.classList.add(&#x27;api-host-load-error&#x27;);&#10;status.setAttribute(&#x27;role&#x27;,&#x27;status&#x27;);&#10;status.textContent="业务空间 ID 编辑未加载，请刷新页面重试。";&#10;if(!status.isConnected)content.prepend(status);&#10;&#125;;&#10;document.head.append(script);&#10;&#125;\">"}} />
