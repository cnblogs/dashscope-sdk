> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建席位（新购）

> 创建一个或多个 Token Plan 团队版席位。

<meta property="og:title" content="创建席位（新购）" />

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

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>OrderId</code><span className="rkb-api-type">long</span></div>

              订单 ID。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>InstanceId</code><span className="rkb-api-type">Array\[string]</span></div>

              实例 ID 列表。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>HostId</code><span className="rkb-api-type">string</span></div>

              站点标识。中国站返回 <code>cn</code>；部分响应可能不返回该字段。
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>AccessDeniedDetail</code><span className="rkb-api-type">string</span></div>

          RAM 权限被拒绝时的详细错误信息。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="tp8a3ac35913" />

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
