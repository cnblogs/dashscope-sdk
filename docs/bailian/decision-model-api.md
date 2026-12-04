> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 决策模型 API

> 调用 POST /compatible-mode/v1/systemone 接口使用百炼决策模型（decision-model / decision-model-preview），一次前向返回分类、评分、是非判断及其概率分布与置信度，不生成文本。适用于工单分流、内容审核、智能体路由与结果校验等高频结构化决策场景。

<meta property="og:title" content="决策模型 API" />

## 前提条件 <span id="dm-010" />

已创建 API Key 并配置为环境变量 `DASHSCOPE_API_KEY`。配置方法请参见[配置 API Key 到环境变量](/zh/model-studio/configure-api-key-through-environment-variables)。

<Tip>
  **预览版在线体验**：在编写代码前，可先通过 [Playground](https://bailian.console.aliyun.com/systemone_playground) 在线体验决策模型。选择预设场景（客服对话判断、Agent 完成度核验、工单分流、内容审核、Agent 任务路由、医疗导诊辅助），输入业务内容并运行模型，查看判断结果、概率分布与 Token 用量，再修改条件观察结果变化。
</Tip>

## 请求说明 <span id="dm-020" />

<strong>协议</strong>：TypeSafe System One（`POST /compatible-mode/v1/systemone`）

一次请求携带业务 `state` 与若干 typed 问题（`choice` / `noul` / `score`），模型一次前向返回每个问题的判定结果与概率分布，其中 `choice` 与 `score` 额外返回置信度，**不生成文本**，因此延迟与成本与输出长度无关。

<strong>请求地址</strong>

调用时请将 `{WorkspaceId}` 替换为业务空间 ID，详见[地域与域名](/zh/model-studio/regions#h2_migrate_domain)。

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}><colgroup><col style={{ width: "30%" }} /><col style={{ width: "70%" }} /></colgroup><thead><tr><th style={{ verticalAlign: "top" }}><p><strong>地域</strong></p></th><th style={{ verticalAlign: "top" }}><p><strong>Endpoint</strong></p></th></tr></thead><tbody><tr><td style={{ verticalAlign: "top" }}><p>华北2（北京）</p></td><td style={{ verticalAlign: "top" }}><p><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1/systemone</code></p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>新加坡</p></td><td style={{ verticalAlign: "top" }}><p><code>https\://\{WorkspaceId}.ap-southeast-1.maas.aliyuncs.com/compatible-mode/v1/systemone</code></p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>美国（弗吉尼亚）<br /><code>decision-model</code></p></td><td style={{ verticalAlign: "top" }}><p><code>https\://\{WorkspaceId}.us-east-1.maas.aliyuncs.com/compatible-mode/v1/systemone</code></p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>德国（法兰克福）<br /><code>decision-model</code></p></td><td style={{ verticalAlign: "top" }}><p><code>https\://\{WorkspaceId}.eu-central-1.maas.aliyuncs.com/compatible-mode/v1/systemone</code></p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>日本（东京）<br /><code>decision-model</code></p></td><td style={{ verticalAlign: "top" }}><p><code>https\://\{WorkspaceId}.ap-northeast-1.maas.aliyuncs.com/compatible-mode/v1/systemone</code></p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>中国香港<br /><code>decision-model</code></p></td><td style={{ verticalAlign: "top" }}><p><code>https\://\{WorkspaceId}.cn-hongkong.maas.aliyuncs.com/compatible-mode/v1/systemone</code></p></td></tr></tbody></table>

<Columns cols={2}>
  <Column>
    ## 请求参数 <span id="dm-100" />

    <strong>Content-Type</strong> · `String` · Header · 必选

    请求类型：`application/json`。

    <strong>Authorization</strong> · `String` · Header · 必选

    API-Key，格式：`Bearer $DASHSCOPE_API_KEY`。

    <strong>model</strong> · `String` · Body · 必选

    模型名，取值：

    - `decision-model`：正式版。[模型详情](/zh/model-studio/decision-model-stable)。
    - `decision-model-preview`（[2026 年 12 月 14 日下线](/zh/model-studio/product-announcements#announcement-118907)）

    <strong>state</strong> · `String / Object / Array` · Body · 必选

    待决策的业务状态：工单文本、对话或结构化对象（对象会被序列化后送模型）。

    以下图像输入参数用于正式版 `decision-model`。

    <strong>image</strong> · `Object` · Body · 可选

    单图输入，图片对全部问题可见，题目无需再引用。与 `images`、`assets` 互斥。

    <Accordion title="image 对象属性" defaultOpen>
      <strong>image.url</strong> · `String` · Body · 二选一

      可公开访问的 HTTP/HTTPS 图像 URL，或 `data:image/png;base64,...` 格式的 Base64 Data URL（MIME 类型应与图像文件一致）。服务端会实际下载；跳转逐跳重新校验协议，禁止跳到 FTP 等非 HTTP(S) 协议。

      <strong>image.data\_base64</strong> · `String` · Body · 二选一

      图片字节的纯 Base64，不带 `data:image/...;base64,` 前缀。带前缀会返回 `IMAGE_BASE64_INVALID`；Data URL 请改用 `url`。

      <strong>image.type</strong> · `String` · Body · 可选

      固定 `image`。在 `image` / `images` 中可省略，在 `assets` 中必填。
    </Accordion>

    <strong>images</strong> · `Array<Object>` · Body · 可选

    多图输入，非空数组，元素格式与 `image` 相同。全部图片对全部问题可见，无法指定某题只看某张图。与 `image`、`assets` 互斥。

    <strong>assets</strong> · `Object` · Body · 可选

    asset ID → 图片对象 的映射。key 为调用方自定义的非空字符串，即该图片的 asset ID。与 `image` / `images` 互斥（三者最多出现一个，显式 `null` 也算出现）。

    与 `image` / `images` 的关键差别：`assets` 中的图片不会自动对所有问题可见，而是按 ID 被引用的位置决定作用域——写在 `state` 里共享给全部题目，写在某题的 `instructions` / `criteria` 里则只属于该题。这使「多张图 + 每道题各看一张」成为可能，同时避免把无关图片塞进每道题的上下文。

    <Accordion title="assets 对象属性" defaultOpen>
      <strong>assets.\<asset\_id>.type</strong> · `String` · Body · 必填

      固定 `image`。在 `assets` 中不可省略，缺失返回 `IMAGE_TYPE_INVALID`。

      <strong>assets.\<asset\_id>.url</strong> · `String` · Body · 二选一

      可公开访问的 HTTP/HTTPS 图像 URL，或 Base64 Data URL。服务端会实际下载；跳转逐跳重新校验协议，禁止跳到 FTP 等非 HTTP(S) 协议。

      <strong>assets.\<asset\_id>.data\_base64</strong> · `String` · Body · 二选一

      图片字节的纯 Base64，不带 Data URL 前缀。`url` 与 `data_base64` 必须恰好一个非空，否则返回 `IMAGE_SOURCE_INVALID`。图片对象不接受未定义的字段，传入其他字段返回 `INVALID_FIELD`；历史字段 `format` 仍可携带，其值被忽略，实际格式按字节判定。
    </Accordion>

    图像输入可通过 HTTP 调用，也可使用 DashScope Python SDK 2.1.0 及以上经 `extra_body` 透传 `image` / `images` / `assets`；它们尚未成为 `client.decision.create` 的具名参数。DashScope Java SDK 暂不支持图像输入，请使用 HTTP 调用。

    <strong>questions</strong> · `Object` · Body · 必选

    问题表。key 为调用方自定义的问题 id；value 为问题对象，字段如下。

    <Accordion title="问题对象属性" defaultOpen>
      <strong>type</strong> · `String` · 必选

      问题类型，取值：

      - `choice`：多选一
      - `noul`：是否判断
      - `score`：有序量表

      <strong>instructions</strong> · `String / Object / Array` · 可选

      问题描述或评判标准，可为字符串、对象或数组。使用 `assets` 时，可在字符串值中引用 asset ID，把图片绑定到本题。

      <strong>criteria</strong> · `Object / Array` · 视类型

      - `choice`：选项名 → 选项描述 的映射（1–255 项，建议给全量选项并补 `other` 兜底）。
      - `noul`：可选 `{"true":…, "false":…}` 描述。
      - `score`：从低到高的等级描述数组（2–255 级，建议 3–7 级且每级可清晰区分）。
    </Accordion>

    <strong>接口限制与建议</strong>

    - 问题数上限 16（延迟随问题数近线性增长）。
    - `choice` 选项 ≤ 255。
    - `score` 等级 2–255（建议 3–7 级）。
    - 上下文上限 `decision-model` 为 268,288 Token；`decision-model-preview` 为 65,536 Token，超长 `state` 会被拒绝。
  </Column>

  <Column>
    ## 请求示例 <span id="dm-400" />

    - **Python**：DashScope SDK **2.0.1 及以上**（`client.decision.create`），SDK 会根据业务空间与地域自动拼接端点；图像输入需 **2.1.0 及以上**（经 `extra_body` 透传）。安装：`pip install -U "dashscope>=2.0.1"`，参见[安装 SDK](/zh/model-studio/install-sdk)。
    - **Java**：DashScope SDK **2.23.3 及以上**（`DecisionModel.call`），Maven 依赖坐标为 `com.alibaba:dashscope-sdk-java`，完整接口说明参见[DashScope Java SDK 官方文档](https://dashscope.github.io/dashscope-sdk-java/zh/)。
    - 调用失败时，Python SDK 抛出 `DashScopeError` 异常，Java SDK 抛出 `ApiException`。

    <Tabs>
      <Tab title="图像输入示例">
        <Tabs>
          <Tab title="图片 URL（curl）">
            ```bash
            curl -sS -X POST https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1/systemone \
              -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
              -H 'Content-Type: application/json' \
              -d '{
                "model": "decision-model",
                "state": "请看图片内容做判断。",
                "image": {"url": "https://dashscope.oss-cn-beijing.aliyuncs.com/images/dog_and_girl.jpeg"},
                "questions": {
                  "animal": {
                    "type": "choice",
                    "instructions": "图中有什么？",
                    "criteria": {"dog": "狗", "cat": "猫", "other": "其他"}
                  }
                }
              }'
            ```
          </Tab>

          <Tab title="Base64 图片（Python）">
            将 `/path/to/screenshot.png` 替换为本地 PNG 截图路径。多图时，将 `image` 替换为 `images: [{"url": ...}, ...]`。

            ```python
            import base64
            import json
            import os
            import urllib.request

            with open("/path/to/screenshot.png", "rb") as image_file:
                img_b64 = base64.b64encode(image_file.read()).decode()

            body = {
                "model": "decision-model",
                "state": "请根据工单截图判断用户遇到的问题。",
                "image": {"url": f"data:image/png;base64,{img_b64}"},
                "questions": {
                    "error_code": {
                        "type": "choice",
                        "instructions": "截图中显示的错误码是什么？",
                        "criteria": {"E-7788": "磁盘空间不足", "500": "HTTP 500", "other": "其他或未出现"},
                    },
                    "escalate": {"type": "noul", "instructions": "是否需要立即通知值班人员？"},
                    "severity": {
                        "type": "score",
                        "instructions": "问题严重程度？",
                        "criteria": ["轻微", "部分功能受影响", "核心功能不可用", "严重业务/安全影响"],
                    },
                },
            }
            request = urllib.request.Request(
                "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1/systemone",
                data=json.dumps(body).encode(),
                headers={
                    "Authorization": f"Bearer {os.environ['DASHSCOPE_API_KEY']}",
                    "Content-Type": "application/json",
                },
            )
            with urllib.request.urlopen(request) as response:
                print(json.dumps(json.load(response), ensure_ascii=False, indent=2))
            ```
          </Tab>

          <Tab title="DashScope Python">
            需要 DashScope Python SDK 2.1.0 及以上。

            ```python
            import os

            import dashscope

            # 以下为华北2（北京）地域的配置，调用时请将"{WorkspaceId}"替换为真实的业务空间ID，各地域的配置不同。
            # 图像输入的 image/images 尚未成为 create 的具名参数，经 extra_body 透传后与 state、questions 一并进入请求体。
            client = dashscope.Client(
                # 若没有将API Key配置到环境变量中，请将下行替换为自己的API Key：api_key="sk-xxx"
                api_key=os.getenv("DASHSCOPE_API_KEY"),
                workspace="{WorkspaceId}",
                region="cn-beijing",
            )

            result = client.decision.create(
                model="decision-model",
                state="请看图片内容做判断。",
                questions={
                    "animal": {"type": "choice", "instructions": "图中有什么？",
                               "criteria": {"dog": "狗", "cat": "猫", "other": "其他"}},
                },
                # 本地图片可先转成 Base64 Data URL 再传入（格式见上方 Base64 示例）；多图改为 images: [{"url": ...}, ...]
                extra_body={"image": {"url": "https://dashscope.oss-cn-beijing.aliyuncs.com/images/dog_and_girl.jpeg"}},
            )

            print(result.answers["animal"].choice)   # 选中选项
            print(result.usage.input_tokens, result.latency_ms)
            ```
          </Tab>
        </Tabs>
      </Tab>

      <Tab title="售后工单双截图（assets）">
        用户声称商品已签收，要求核实并放款。订单图显示“待收货”，物流图显示“派送中”且无签收记录。`order_status` 只引用订单图，`signed` 只引用物流图，`payout_risk` 同时引用两张图。`state` 不包含 asset ID，因此图片不会自动共享。

        ```python title="请求示例"
        import json
        import os
        import urllib.request

        ORDER_IMAGE_URL = "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/images/6a4b3c2d1e0f96b6.png"
        TRACKING_IMAGE_URL = "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/images/6a4b3c2d1e0f96b5.png"

        body = {
            "model": "decision-model",
            "state": {
                "ticket_id": "AS-20261203-0417",
                "customer_claim": "用户称商品已签收但订单仍显示待收货，要求核实并放款。",
                "evidence": "两张截图由用户在工单中上传，各题已绑定对应截图。",
            },
            "assets": {
                "order_page": {"type": "image", "url": ORDER_IMAGE_URL},
                "tracking_page": {"type": "image", "url": TRACKING_IMAGE_URL},
            },
            "questions": {
                "order_status": {
                    "type": "choice",
                    "instructions": {
                        "question": "这张订单截图中的订单状态是什么？",
                        "screenshot": "order_page",
                    },
                    "criteria": {
                        "pending_payment": "待付款",
                        "pending_delivery": "待收货",
                        "completed": "已完成",
                        "refunded": "已退款",
                        "other": "其他或无法判断",
                    },
                },
                "signed": {
                    "type": "noul",
                    "instructions": {
                        "question": "这张物流截图是否显示包裹已签收？",
                        "screenshot": "tracking_page",
                    },
                    "criteria": {"true": "已签收", "false": "未签收或无签收记录"},
                },
                "payout_risk": {
                    "type": "score",
                    "instructions": {
                        "question": "结合这两张截图，用户诉求与证据是否一致？",
                        "order": "order_page",
                        "tracking": "tracking_page",
                    },
                    "criteria": [
                        "证据一致，可自动放款",
                        "证据基本一致，建议抽查",
                        "证据不足，需人工复核",
                        "证据与诉求矛盾，应拒绝放款",
                    ],
                },
            },
        }

        request = urllib.request.Request(
            "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1/systemone",
            data=json.dumps(body).encode(),
            headers={
                "Authorization": f"Bearer {os.environ['DASHSCOPE_API_KEY']}",
                "Content-Type": "application/json",
            },
        )
        with urllib.request.urlopen(request) as response:
            result = json.load(response)

        print(result["answers"]["order_status"]["choice"])
        print(result["answers"]["signed"]["noul"])
        print(result["answers"]["payout_risk"]["score"])
        print(result["usage"]["input_tokens"], result["latency_ms"])
        ```
      </Tab>

      <Tab title="工单分流示例">
        一次请求同时完成“派单团队 choice”“是否升级 noul”“严重度 score”三项决策。以下以华北2（北京）地域为例。

        <Tabs>
          <Tab title="DashScope Python">
            ```python
            import os

            import dashscope

            # 以下为华北2（北京）地域的配置，调用时请将"{WorkspaceId}"替换为真实的业务空间ID，各地域的配置不同。
            # 决策模型端点固定挂在业务空间网关的 compatible-mode 路径下，SDK 会根据 workspace 与 region 自动拼接。
            client = dashscope.Client(
                # 若没有将API Key配置到环境变量中，请将下行替换为自己的API Key：api_key="sk-xxx"
                api_key=os.getenv("DASHSCOPE_API_KEY"),
                workspace="{WorkspaceId}",
                region="cn-beijing",
            )

            result = client.decision.create(
                model="decision-model",
                state={"ticket_id": "T-1001", "content": "订单支付后超过 24 小时仍未到账，用户无法继续使用核心服务。"},
                questions={
                    "department": {"type": "choice", "instructions": "应该由哪个团队处理？",
                                   "criteria": {"billing": "支付、退款和账单问题", "technical": "产品故障和集成问题"}},
                    "escalate": {"type": "noul", "instructions": "是否需要立即通知值班人员？"},
                    "severity": {"type": "score", "instructions": "这个问题有多严重？",
                                 "criteria": ["轻微问题，不影响功能", "部分功能受影响，但存在替代方案",
                                              "核心功能不可用，没有替代方案", "造成严重业务或安全影响"]},
                },
            )

            print(result.answers["department"].choice)   # 选中选项
            print(result.answers["escalate"].noul)       # P(yes)
            print(result.answers["severity"].score)      # 概率加权等级索引
            print(result.usage.input_tokens, result.latency_ms)
            ```
          </Tab>

          <Tab title="DashScope Java">
            ```java
            import com.alibaba.dashscope.decision.DecisionModel;
            import com.alibaba.dashscope.decision.DecisionModelParam;
            import com.alibaba.dashscope.decision.DecisionModelResult;
            import com.alibaba.dashscope.decision.DecisionQuestion;
            import com.alibaba.dashscope.utils.JsonUtils;
            import java.util.Arrays;
            import java.util.HashMap;
            import java.util.LinkedHashMap;
            import java.util.List;
            import java.util.Map;

            public class DecisionDemo {
              public static void main(String[] args) throws Exception {
                // API Key 默认从环境变量 DASHSCOPE_API_KEY 读取。
                // 构造参数为业务空间 ID 与地域，SDK 会拼接
                // https://{WorkspaceId}.{region}.maas.aliyuncs.com/compatible-mode/v1/systemone
                Map<String, Object> state = new HashMap<>();
                state.put("ticket_id", "T-1001");
                state.put("content", "订单支付后超过 24 小时仍未到账，用户无法继续使用核心服务，要求立即处理。");

                Map<String, String> options = new LinkedHashMap<>();
                options.put("billing", "支付、退款和账单问题");
                options.put("technical", "产品故障和集成问题");

                List<String> levels = Arrays.asList(
                    "轻微问题，不影响功能",
                    "部分功能受影响，但存在替代方案",
                    "核心功能不可用，没有替代方案",
                    "造成严重业务或安全影响");

                Map<String, DecisionQuestion> questions = new LinkedHashMap<>();
                questions.put("department", DecisionQuestion.choice("应该由哪个团队处理？", options));
                questions.put("escalate", DecisionQuestion.noul("是否需要立即通知值班人员？"));
                questions.put("severity", DecisionQuestion.score("这个问题有多严重？", levels));

                DecisionModelParam param = DecisionModelParam.builder()
                    .model("decision-model")
                    .state(state)
                    .questions(questions)
                    .build();

                DecisionModel decisionModel = new DecisionModel("{WorkspaceId}", "cn-beijing");
                DecisionModelResult result = decisionModel.call(param);

                System.out.println(JsonUtils.toJson(result));
              }
            }
            ```
          </Tab>

          <Tab title="TypeSafe Python">
            ```python
            import os
            from typesafe_sdk import TypeSafeClient

            client = TypeSafeClient(
                api_key=os.environ["DASHSCOPE_API_KEY"],
                base_url="https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode",
            )

            result = client.system_one(
                model="decision-model",
                state={"ticket_id": "T-1001", "content": "订单支付后超过 24 小时仍未到账，用户无法继续使用核心服务。"},
                questions={
                    "department": {"type": "choice", "instructions": "应该由哪个团队处理？",
                                   "criteria": {"billing": "支付、退款和账单问题", "technical": "产品故障和集成问题"}},
                    "escalate": {"type": "noul", "instructions": "是否需要立即通知值班人员？"},
                    "severity": {"type": "score", "instructions": "这个问题有多严重？",
                                 "criteria": ["轻微问题，不影响功能", "部分功能受影响，但存在替代方案",
                                              "核心功能不可用，没有替代方案", "造成严重业务或安全影响"]},
                },
            )

            print(result.answers["department"])   # choice, confidence, probabilities
            print(result.answers["escalate"])     # noul P(yes)
            print(result.answers["severity"])     # score, legend, probabilities
            ```
          </Tab>

          <Tab title="curl">
            ```bash
            curl -sS -X POST https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1/systemone \
              -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
              -H 'Content-Type: application/json' \
              -d '{
                "model": "decision-model",
                "state": {"ticket_id": "T-1001", "content": "订单支付后超过 24 小时仍未到账，用户无法继续使用核心服务，要求立即处理。"},
                "questions": {
                  "department": {"type": "choice", "instructions": "应该由哪个团队处理？",
                                 "criteria": {"billing": "支付、退款和账单问题", "technical": "产品故障和集成问题"}},
                  "escalate":   {"type": "noul",  "instructions": "是否需要立即通知值班人员？"},
                  "severity":   {"type": "score", "instructions": "这个问题有多严重？",
                                 "criteria": ["轻微问题，不影响功能", "部分功能受影响，但存在替代方案",
                                              "核心功能不可用，没有替代方案", "造成严重业务或安全影响"]}
                }
              }'
            ```
          </Tab>
        </Tabs>
      </Tab>

      <Tab title="是非判断示例">
        对一个 `noul` 问题返回 P(yes) 概率，0=否 1=是。以下以华北2（北京）地域为例。

        <Tabs>
          <Tab title="DashScope Python">
            ```python
            import os

            import dashscope

            client = dashscope.Client(
                # 若没有将API Key配置到环境变量中，请将下行替换为自己的API Key：api_key="sk-xxx"
                api_key=os.getenv("DASHSCOPE_API_KEY"),
                workspace="{WorkspaceId}",
                region="cn-beijing",
            )

            result = client.decision.create(
                model="decision-model",
                state="这段评论是否在索要退款？",
                questions={"refund": {"type": "noul", "instructions": "是否在索要退款？"}},
            )

            print(result.answers["refund"].noul)   # P(yes)
            ```
          </Tab>

          <Tab title="DashScope Java">
            ```java
            import com.alibaba.dashscope.decision.DecisionModel;
            import com.alibaba.dashscope.decision.DecisionModelParam;
            import com.alibaba.dashscope.decision.DecisionModelResult;
            import com.alibaba.dashscope.decision.DecisionQuestion;
            import java.util.LinkedHashMap;
            import java.util.Map;

            public class DecisionDemo {
              public static void main(String[] args) throws Exception {
                Map<String, DecisionQuestion> questions = new LinkedHashMap<>();
                questions.put("refund", DecisionQuestion.noul("是否在索要退款？"));

                DecisionModelParam param = DecisionModelParam.builder()
                    .model("decision-model")
                    .state("这段评论是否在索要退款？")
                    .questions(questions)
                    .build();

                DecisionModel decisionModel = new DecisionModel("{WorkspaceId}", "cn-beijing");
                DecisionModelResult result = decisionModel.call(param);

                System.out.println(result.getAnswers().get("refund").getNoul());   // P(yes)
              }
            }
            ```
          </Tab>

          <Tab title="TypeSafe Python">
            ```python
            import os
            from typesafe_sdk import TypeSafeClient

            client = TypeSafeClient(
                api_key=os.environ["DASHSCOPE_API_KEY"],
                base_url="https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode",
            )

            result = client.system_one(
                model="decision-model",
                state="这段评论是否在索要退款？",
                questions={"refund": {"type": "noul", "instructions": "是否在索要退款？"}},
            )

            print(result.answers["refund"])   # noul P(yes)
            ```
          </Tab>

          <Tab title="curl">
            ```bash
            curl -sS -X POST https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1/systemone \
              -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
              -H 'Content-Type: application/json' \
              -d '{
                "model": "decision-model",
                "state": "这段评论是否在索要退款？",
                "questions": {
                  "refund": {"type": "noul", "instructions": "是否在索要退款？"}
                }
              }'
            ```
          </Tab>
        </Tabs>
      </Tab>
    </Tabs>
  </Column>
</Columns>

<Columns cols={2}>
  <Column>
    ## 返回参数 <span id="dm-300" />

    <strong>model</strong> · `String`

    模型名回显。

    <strong>request\_id</strong> · `String`

    请求 ID，用于问题排查。

    <strong>answers</strong> · `Object`

    答案表，key 与请求中的问题 id 一一对应，value 为答案对象，字段如下。

    <Accordion title="答案对象属性" defaultOpen>
      <strong>type</strong> · `String`

      与问题类型一致（`choice` / `noul` / `score`）。

      <strong>choice</strong> · `String`

      `choice` 类型：选中的选项名。

      <strong>noul</strong> · `Float`

      `noul` 类型：P(yes)，0=否 1=是。

      <strong>score</strong> · `Float`

      `score` 类型：等级索引的概率加权期望，可落在两级之间（如 `1.43`）。

      <strong>probabilities</strong> · `Object`

      每个选项 / 等级的概率（和为 1）。

      <strong>confidence</strong> · `Float`

      该答案的置信度（`choice` / `score` 类型返回）。

      <strong>legend</strong> · `Object`

      `score` 类型：等级索引 → 等级描述。
    </Accordion>

    <strong>usage</strong> · `Object`

    计量信息：

    - `input_tokens`（Integer）：输入 token 数。

    <strong>latency\_ms</strong> · `Float`

    服务端耗时（毫秒）。
  </Column>

  <Column>
    ## 返回示例 <span id="dm-500" />

    <Tabs>
      <Tab title="工单分流示例">
        以下为工单分流示例的返回结果（节选），概率与置信度以实际返回为准。

        ```json expandable
        {
          "model": "decision-model",
          "request_id": "7b986c65-b223-9341-b5f0-b988e27ecaac",
          "answers": {
            "department": {
              "type": "choice",
              "choice": "billing",
              "confidence": 0.88,
              "probabilities": {"billing": 0.94, "technical": 0.06}
            },
            "escalate": {
              "type": "noul",
              "noul": 0.99
            },
            "severity": {
              "type": "score",
              "score": 2.25,
              "confidence": 0.91,
              "legend": {
                "0": "轻微问题，不影响功能",
                "1": "部分功能受影响，但存在替代方案",
                "2": "核心功能不可用，没有替代方案",
                "3": "造成严重业务或安全影响"
              },
              "probabilities": {"0": 0.0, "1": 0.01, "2": 0.73, "3": 0.26}
            }
          },
          "usage": {"input_tokens": 125},
          "latency_ms": 52.9
        }
        ```
      </Tab>

      <Tab title="售后工单双截图示例">
        使用 `assets` 按题绑定两张截图时，返回如下（节选）。订单状态为 `pending_delivery`，`signed` 接近 0，最高风险档的概率约为 0.87。概率、置信度、Token 用量和耗时会随模型版本与输入变化，以实际调用为准。

        ```json expandable
        {
          "model": "decision-model",
          "request_id": "15a284ab-4d04-91e2-9f09-76491dae8008",
          "answers": {
            "order_status": {
              "type": "choice",
              "choice": "pending_delivery",
              "confidence": 0.9999901652336121,
              "probabilities": {
                "pending_payment": 3.6634898492593493e-7,
                "pending_delivery": 0.9999921321868896,
                "completed": 0.0000033668684409349225,
                "refunded": 4.810578957403777e-8,
                "other": 0.000004223978066875134
              }
            },
            "signed": {
              "type": "noul",
              "noul": 0.00005330973363015801
            },
            "payout_risk": {
              "type": "score",
              "score": 2.8109508976340294,
              "confidence": 0.810950911603868,
              "legend": {
                "0": "证据一致，可自动放款",
                "1": "证据基本一致，建议抽查",
                "2": "证据不足，需人工复核",
                "3": "证据与诉求矛盾，应拒绝放款"
              },
              "probabilities": {
                "0": 0.011254648678004742,
                "1": 0.037222571671009064,
                "2": 0.08083999902009964,
                "3": 0.8706827759742737
              }
            }
          },
          "usage": {
            "input_tokens": 3011
          },
          "latency_ms": 574.7
        }
        ```
      </Tab>
    </Tabs>
  </Column>
</Columns>

## 图片引用与作用域 <span id="dm-assets-refs" />

- 字符串值必须与 asset ID 完全相等才算引用。不解析子串、Markdown 图片语法或对象键。例如 `{"screenshot":"order_page"}` 引用图片，`{"screenshot":"见 order_page 截图"}` 不引用。
- `state` 中引用的图片共享给全部问题；某题的 `instructions` 或 `criteria` 描述中引用的图片只进入该题。一题可引用多个 ID。
- 每个 asset 至少被引用一次，否则整个请求返回 `ASSET_UNREFERENCED`，不会静默丢图。
- 图片按 `state`、该题 `instructions`、各候选描述的模板块顺序附加；对象按键的字典序、数组按元素顺序遍历。图片附在引用文本之后，并带 `Asset "<ID>"` 标签。同题内同一 ID 只附加一次。
- 建议使用 `order_page`、`tracking_page` 等语义化 ID。ID 会进入模型文本；避免与业务文本已有字符串值重名，否则会被当成图片引用。

## assets 与 image/images 的关系 <span id="dm-assets-choice" />

`image` / `images` 是共享图片的便捷入口：服务端生成 `__image_1`、`__image_2` 等内部 ID，避开与业务文本重名，并将原始 `state` 包装为包含 `content` 和 `images` 的对象；`assets` 保留原始 `state`。

所有问题看同一张图时可用 `image`；所有问题看同一组图时可用 `images`。需要每题只看特定图片或图片与业务字段对应时，使用 `assets` 按题绑定，避免无关图片进入各题上下文。两条路径的输入 Token 开销不同；具体用量与判定结果以实际调用为准。

## 容量与格式限制 <span id="dm-assets-limits" />

- 每题最多 4 张图；同一 asset 被多题引用时，在每题各计一次。每请求最多 16 个图片 asset，URL 与 Base64 合计；不同 ID 即使 URL 或字节相同也分别计数，不做内容去重。超限直接拒绝，不丢图、不截断。
- 仅支持可完整解码的单帧 JPEG、PNG、WebP。格式按实际字节判定，不依赖 URL 后缀或 `Content-Type`；处理 EXIF 旋转后转换为 RGB。
- 单图下载预算默认 30 秒，整请求期限默认 30 秒。任一图片失败则整个请求失败，不返回部分答案。单图字节数、像素数及请求体大小由部署配置决定，无固定公开上限；配置容量后会执行大小预检。

## 图片相关错误码 <span id="dm-assets-errors" />

错误响应包含 `error_code`、定位字段的 JSON Pointer `details.field` 和失败阶段 `details.stage`。协议或取值非法使用 `InvalidParameter`；容量超限使用 `ValidationError`。下列参数错误返回 HTTP 400，源站不可用和请求超时除外。

<Accordion title="错误码与触发条件">
  - `MEDIA_FIELDS_CONFLICT` · HTTP 400 · `InvalidParameter` · `schema`：同时出现多个媒体字段（含 null）。
  - `MEDIA_FIELD_INVALID` · HTTP 400 · `InvalidParameter` · `schema`：image 不是对象或 images 不是非空数组。
  - `ASSET_ID_INVALID` · HTTP 400 · `InvalidParameter` · `schema`：ID 为空或空白字符串。
  - `IMAGE_TYPE_INVALID` · HTTP 400 · `InvalidParameter` · `schema`：缺少 type 或值不是 image。
  - `IMAGE_SOURCE_INVALID` · HTTP 400 · `InvalidParameter` · `schema`：url 与 data\_base64 不是恰好一个非空。
  - `IMAGE_URL_INVALID` · HTTP 400 · `InvalidParameter` · `schema`：URL 协议或 Data URL 非法。
  - `INVALID_FIELD` · HTTP 400 · `InvalidParameter` · `schema`：未定义的图片字段（format 除外）。
  - `ASSET_UNREFERENCED` · HTTP 400 · `InvalidParameter` · `references`：asset 没有整串匹配的引用。
  - `IMAGE_NOT_SUPPORTED` · HTTP 400 · `InvalidParameter` · `limits`：部署未开启图片能力。
  - `IMAGE_COUNT_EXCEEDED` · HTTP 400 · `ValidationError` · `limits`：单题超过 4 张图。
  - `IMAGE_REQUEST_COUNT_EXCEEDED` · HTTP 400 · `ValidationError` · `limits`：请求超过 16 个图片 asset，在下载或解码前拒绝。
  - `IMAGE_BASE64_INVALID` · HTTP 400 · `InvalidParameter` · `decode`：不是严格的纯 Base64。
  - `IMAGE_EMPTY_DATA` · HTTP 400 · `InvalidParameter` · `decode`：图片数据为空。
  - `IMAGE_FORMAT_UNSUPPORTED` · HTTP 400 · `InvalidParameter` · `decode`：实际格式不是 JPEG、PNG、WebP。
  - `IMAGE_MULTIFRAME_UNSUPPORTED` · HTTP 400 · `InvalidParameter` · `decode`：动图或多帧图片。
  - `IMAGE_DECODE_FAILED` · HTTP 400 · `InvalidParameter` · `decode`：图片无法完整解码。
  - `IMAGE_PIXELS_EXCEEDED` · HTTP 400 · `ValidationError` · `decode`：像素数超过部署上限。
  - `IMAGE_URL_UNAVAILABLE` · HTTP 400 · `InvalidParameter` · `download`：图片 URL 返回非 2xx。
  - `IMAGE_HOST_NOT_FOUND` · HTTP 400 · `InvalidParameter` · `download`：图片主机无法解析。
  - `IMAGE_BYTES_EXCEEDED` · HTTP 400 · `ValidationError` · `download`：图片字节数超过部署上限。
  - `IMAGE_DOWNLOAD_TIMEOUT` · HTTP 400 · `InvalidParameter` · `download`：下载超出单图预算（默认 30 秒），可重试。
  - `IMAGE_UPSTREAM_UNAVAILABLE` · HTTP 503 · `ServiceUnavailable` · `download`：图片源站不可用，HTTP 503 / ServiceUnavailable，可重试。
  - `REQUEST_TIMEOUT` · HTTP 500 · `ResponseTimeout` · `request`：整请求期限到期（默认 30 秒），HTTP 500 / ResponseTimeout，可重试。
</Accordion>

```json title="错误响应示例"
{
  "code": "InvalidParameter",
  "error_code": "ASSET_UNREFERENCED",
  "message": "<400> InternalError.Algo.InvalidParameter: [ASSET_UNREFERENCED] Asset tracking_page has no matching full-string reference.",
  "details": {"stage": "references", "asset_id": "tracking_page", "field": "/assets/tracking_page"},
  "request_id": "0cd8d01b-a8c2-4ceb-9f11-f8dbc6a31d6b"
}
```

## 错误码 <span id="dm-600" />

如果调用失败，会返回错误信息。更多错误码及解决方法，请参见[错误信息](/zh/model-studio/error-code)。
