> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建席位（新购）

> 创建一个或多个 Token Plan 团队版席位。

<meta property="og:title" content="创建席位（新购）" />

<style>/\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-body-size: 14px;   --rkb-api-body-line-height: 1.75;   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api:has(> .rkb-api-endpoint:nth-child(1 of :not(span\[id]:empty))) \{ margin-top: 16px; } .rkb-api:has(> .rkb-api-endpoint:nth-last-child(1 of :not(span\[id]:empty))) \{ margin-bottom: 16px; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 16px 0;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api > .rkb-api-endpoint:nth-child(1 of :not(span\[id]:empty)) \{ margin-top: 0; } .rkb-api > .rkb-api-endpoint:nth-last-child(1 of :not(span\[id]:empty)), .rkb-api .rkb-api-endpoint:has(+ .rkb-api-layout) \{ margin-bottom: 0; } /\* Margins cannot collapse across a grid boundary. Place the endpoint's    trailing margin inside each first-row column so it collapses with its content. \*/ .rkb-api-endpoint + .rkb-api-layout > :is(.rkb-api-fields, .rkb-api-examples)::before \{   display: block;   margin-bottom: 16px; } .rkb-api-endpoint + .rkb-api-layout > :nth-child(1 of .rkb-api-fields, .rkb-api-examples)::before \{   content: ""; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } .rkb-api .rkb-api-fields > p + .rkb-api-group, .rkb-api .rkb-api-fields > ul + .rkb-api-group, .rkb-api .rkb-api-fields > ol + .rkb-api-group, .rkb-api .rkb-api-fields > span:not(\[id]):not(.rkb-api-type):not(.rkb-api-required):not(.rkb-api-optional) + .rkb-api-group \{   margin-top: 24px;   padding-top: 18px;   border-top: 1px solid var(--rkb-api-border); } /\* Section headings keep the host's spacing, including at the start of a group. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)):not(h2, h3) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere;   font-size: var(--rkb-api-body-size);   line-height: var(--rkb-api-body-line-height); } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } /\* Portal inline-code spacing is unsuitable for standalone field names. \*/ .rkb-api .rkb-api-field .rkb-api-field-head > code::before, .rkb-api .rkb-api-field .rkb-api-field-head > code::after \{   content: none; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   color: inherit; } /\* Both columns use the same prose size, including text inside tab panels.    Tab controls and code widgets keep their own typography. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-field)   :is(p, \[data-as="p"], ul, ol, li):not(:where(     .rkb-api-example-title,     \[role="tablist"], \[role="tablist"] \*, .tabs-header \*, .tab-box \*,     pre \*, .code-block \*, .help-code-block \*, .code-group \*, .tabbed-codeblock-box \*, .rkb-code-group \*   )) \{   font-size: var(--rkb-api-body-size);   line-height: var(--rkb-api-body-line-height); } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } /\* End each nesting rail at its last field's content, without stacking tail gaps. \*/ .rkb-api .rkb-api-children > .rkb-api-field:last-child \{ padding-bottom: 0; } .rkb-api .rkb-api-children > .rkb-api-field:last-child > .rkb-api-description:last-child > :last-child \{   margin-bottom: 0; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } /\* Budget room for two code panes plus tabs, headers and spacing. Scroll only    code content; native expandable roots retain their own height and overflow. \*/ .rkb-api .rkb-api-examples > pre, .rkb-api .rkb-api-examples .code-block-background\[data-component-part="code-block-root"]:not(.overflow-y-hidden):not(.overflow-y-auto) \{   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px));   overflow-y: auto; } :where(.icms-help-docs-content) .rkb-api-examples pre \{   height: auto !important;   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px)) !important;   overflow-y: auto; } /\* Opt-in code scrolling on Help Center only. Keep native expandable heights. \*/ .icms-help-docs-content .rkb-code-height pre \{   height: auto !important;   max-height: var(--rkb-code-height, 400px) !important;   overflow-y: auto; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api-endpoint + .rkb-api-layout > :is(.rkb-api-fields, .rkb-api-examples)::before \{ content: ""; }   /\* Let the first text line in either column set the shared start, including      its heading margin or the padding inside a tab or code block. \*/   .rkb-api-layout:has(     > \* > :is(h2, h3):nth-child(1 of :not(span\[id]:empty)),     > \* > .rkb-api-group:nth-child(1 of :not(span\[id]:empty)) > :is(h2, h3):nth-child(1 of :not(span\[id]:empty))   ) \{     align-items: first baseline;     & > :is(.rkb-api-fields, .rkb-api-examples) \{       &, & > .rkb-api-group:nth-child(1 of :not(span\[id]:empty)) \{         /\* A zero-height first line gives different-sized headings a body-text            baseline. Half the change in line height shifts that baseline. \*/         & > :is(h1, h2, h3, h4, h5, h6):nth-child(1 of :not(span\[id]:empty))::before \{           content: "\200b";           display: block;           height: 0;           line-height: calc(1lh - 2 \* (1em - var(--rkb-api-body-size)));         }       }     }   }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);   } } /\* Keep wide example groups sticky even when content extends below the viewport. \*/ @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; --rkb-api-code-max-height: none !important; }   .icms-help-docs-content .rkb-code-height pre \{ max-height: none !important; overflow: visible; } }</style>

## 前提条件 <span id="tp62b9724f4f" />

已获取阿里云账号或 RAM 用户的 AccessKey，并已为其授予调用 BssOpenApi 所需的 RAM 权限。建议将 AccessKey 配置为环境变量 `ALIBABA_CLOUD_ACCESS_KEY_ID` 和 `ALIBABA_CLOUD_ACCESS_KEY_SECRET`，避免明文写入代码。

已通过 `QueryProductList` 获取 `ProductCode`、`ProductType` 和 `SubscriptionType`。Token Plan 团队版的示例取值为 `sfm`、`sfm_tokenplanteams_dp_cn` 和 `Subscription`。

## 接口 <span id="tpe35f1bc93d" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>[https://business.aliyuncs.com/](https://business.aliyuncs.com/)</code></div>

  本接口属于 BssOpenApi（版本 `2023-09-30`），采用 AccessKey 签名（RPC 签名，`HMAC-SHA1`），不支持 `Authorization: Bearer {API_KEY}` 方式。

  推荐使用阿里云 SDK 的 `CommonRequest` 发起调用，SDK 会自动生成公共参数并计算签名。详细说明见[认证](/zh/model-studio/token-plan-api-authentication)。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求参数 <span id="tpa80112db33" />

      全部参数通过表单或 Query String 传递。数组参数使用 Flat 格式：`SubscriptionConfigs.1.Seats`、`SubscriptionConfigs.1.Configs.1.Code`，序号从 1 开始。

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>ProductCode</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          产品代码。通过 <code>QueryProductList</code> 获取，例如 <code>sfm</code>。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>ProductType</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          产品类型。通过 <code>QueryProductList</code> 获取，例如 <code>sfm\_tokenplanteams\_dp\_cn</code>。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SubscriptionType</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          订阅类型。通过 <code>QueryProductList</code> 获取，例如 <code>Subscription</code>。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>ClientToken</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          幂等性令牌。由客户端生成，需保证不同请求间唯一，最大 64 个 ASCII 字符。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Period</code><span className="rkb-api-type">integer</span><span className="rkb-api-required">必填</span></div>

          付费周期数，至少为 1。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>PeriodUnit</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          付费周期单位。取值：<br /><code>Year</code>：年<br /><code>Month</code>：月
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>AutoRenew</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

          是否开启自动续费。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SubscriptionConfigs</code><span className="rkb-api-type">Array</span><span className="rkb-api-required">必填</span></div>

          订阅规格列表，支持一次创建多种规格。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SubscriptionConfigs.N.Seats</code><span className="rkb-api-type">long</span><span className="rkb-api-required">必填</span></div>

          席位数量，至少为 1。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SubscriptionConfigs.N.Configs</code><span className="rkb-api-type">Array</span><span className="rkb-api-required">必填</span></div>

          模块属性列表。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SubscriptionConfigs.N.Configs.N.Code</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          模块属性 code，例如 <code>plan\_type</code>。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SubscriptionConfigs.N.Configs.N.Value</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          模块属性 value，例如 <code>standard</code>、<code>pro</code>、<code>max</code>。
        </div>
      </div>

      <Note>
        `Configs` 中的 `Code` 和 `Value` 需成对填写，取值以商品支持的属性为准。
      </Note>

      ## 返回参数 <span id="tpe5e734b3b6" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>RequestId</code><span className="rkb-api-type">string</span></div>

          请求 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Success</code><span className="rkb-api-type">boolean</span></div>

          是否成功。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Code</code><span className="rkb-api-type">string</span></div>

          结果码，成功为 <code>Success</code>。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Message</code><span className="rkb-api-type">string</span></div>

          结果描述。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Data</code><span className="rkb-api-type">object</span></div>

          业务数据。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Data.OrderId</code><span className="rkb-api-type">long</span></div>

          订单 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Data.InstanceId</code><span className="rkb-api-type">Array\[string]</span></div>

          实例 ID 列表。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Data.HostId</code><span className="rkb-api-type">string</span></div>

          站点标识。中国站返回 <code>cn</code>；部分响应可能不返回该字段。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>AccessDeniedDetail</code><span className="rkb-api-type">string</span></div>

          RAM 权限被拒绝时的详细错误信息。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="tp8a3ac35913" />

      本接口使用 BssOpenApi 的 RPC 签名。下例中 `${SIGNATURE}` 需按签名算法计算，`SignatureNonce` 和 `Timestamp` 需替换为实际值。使用阿里云 SDK 时会自动处理公共参数和签名。

      <CodeGroup>
        ```bash curl
        curl -X POST "https://business.aliyuncs.com/" \
            --data-urlencode "Action=CreateCreditSeat" \
            --data-urlencode "Version=2023-09-30" \
            --data-urlencode "Format=JSON" \
            --data-urlencode "AccessKeyId=${ALIBABA_CLOUD_ACCESS_KEY_ID}" \
            --data-urlencode "SignatureMethod=HMAC-SHA1" \
            --data-urlencode "SignatureVersion=1.0" \
            --data-urlencode "SignatureNonce=${SIGNATURE_NONCE}" \
            --data-urlencode "Timestamp=2026-01-01T12:00:00Z" \
            --data-urlencode "Signature=${SIGNATURE}" \
            --data-urlencode "ProductCode=sfm" \
            --data-urlencode "ProductType=sfm_tokenplanteams_dp_cn" \
            --data-urlencode "SubscriptionType=Subscription" \
            --data-urlencode "ClientToken=example-client-token-001" \
            --data-urlencode "Period=1" \
            --data-urlencode "PeriodUnit=Month" \
            --data-urlencode "AutoRenew=false" \
            --data-urlencode "SubscriptionConfigs.1.Seats=1" \
            --data-urlencode "SubscriptionConfigs.1.Configs.1.Code=plan_type" \
            --data-urlencode "SubscriptionConfigs.1.Configs.1.Value=standard"
        ```

        ```python Python
        import os

        from alibabacloud_bssopenapi20230930.client import Client
        from alibabacloud_bssopenapi20230930 import models
        from alibabacloud_tea_openapi import models as open_api_models

        config = open_api_models.Config(
            access_key_id=os.environ["ALIBABA_CLOUD_ACCESS_KEY_ID"],
            access_key_secret=os.environ["ALIBABA_CLOUD_ACCESS_KEY_SECRET"],
            endpoint="business.aliyuncs.com",
        )
        client = Client(config)

        request = models.CreateCreditSeatRequest(
            product_code="sfm",
            product_type="sfm_tokenplanteams_dp_cn",
            subscription_type="Subscription",
            client_token="example-client-token-001",
            period=1,
            period_unit="Month",
            auto_renew=False,
            subscription_configs=[
                models.CreateCreditSeatRequestSubscriptionConfigs(
                    seats=1,
                    configs=[
                        models.CreateCreditSeatRequestSubscriptionConfigsConfigs(
                            code="plan_type",
                            value="standard",
                        )
                    ],
                )
            ],
        )
        response = client.create_credit_seat(request)
        print(response.body)
        ```

        ```java Java
        import com.aliyuncs.CommonRequest;
        import com.aliyuncs.CommonResponse;
        import com.aliyuncs.DefaultAcsClient;
        import com.aliyuncs.IAcsClient;
        import com.aliyuncs.http.MethodType;
        import com.aliyuncs.http.ProtocolType;
        import com.aliyuncs.profile.DefaultProfile;

        public class CreateCreditSeat {
            public static void main(String[] args) throws Exception {
                DefaultProfile profile = DefaultProfile.getProfile(
                    "cn-hangzhou",
                    System.getenv("ALIBABA_CLOUD_ACCESS_KEY_ID"),
                    System.getenv("ALIBABA_CLOUD_ACCESS_KEY_SECRET"));
                IAcsClient client = new DefaultAcsClient(profile);

                CommonRequest request = new CommonRequest();
                request.setSysMethod(MethodType.POST);
                request.setSysProtocol(ProtocolType.HTTPS);
                request.setSysDomain("business.aliyuncs.com");
                request.setSysVersion("2023-09-30");
                request.setSysAction("CreateCreditSeat");
                request.putQueryParameter("ProductCode", "sfm");
                request.putQueryParameter("ProductType", "sfm_tokenplanteams_dp_cn");
                request.putQueryParameter("SubscriptionType", "Subscription");
                request.putQueryParameter("ClientToken", "example-client-token-001");
                request.putQueryParameter("Period", "1");
                request.putQueryParameter("PeriodUnit", "Month");
                request.putQueryParameter("AutoRenew", "false");
                request.putQueryParameter("SubscriptionConfigs.1.Seats", "1");
                request.putQueryParameter("SubscriptionConfigs.1.Configs.1.Code", "plan_type");
                request.putQueryParameter("SubscriptionConfigs.1.Configs.1.Value", "standard");

                CommonResponse response = client.getCommonResponse(request);
                System.out.println(response.getData());
            }
        }
        ```
      </CodeGroup>

      ## 返回示例 <span id="tpbf48b06c35" />

      ```json expandable
      {
        "RequestId": "request-id-example",
        "Success": true,
        "Code": "Success",
        "Message": "Successful!",
        "Data": {
          "OrderId": 1234567890123456,
          "InstanceId": ["subs-example0000000001"],
          "HostId": "cn"
        }
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="tp21ac144641" />

如果调用失败，会返回错误信息。更多错误码及解决方法，请参见 [Token Plan API 错误码](/zh/model-studio/token-plan-api-error-codes)。
