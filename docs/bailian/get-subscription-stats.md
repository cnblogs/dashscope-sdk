> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取订阅席位与额度统计

> 查询订阅席位与额度统计，包含订阅周期、各类型席位数量、已分配席位数与剩余 Credits。

<meta property="og:title" content="获取订阅席位与额度统计" />

## 前提条件 <span id="tpf546fc0f4e" />

已获取阿里云账号或 RAM 用户的 AccessKey，并已为其授予调用本接口所需的 RAM 权限。建议将 AccessKey 配置为环境变量 `ALIBABA_CLOUD_ACCESS_KEY_ID` 和 `ALIBABA_CLOUD_ACCESS_KEY_SECRET`，避免明文写入代码。

## 接口 <span id="tp1bb47deadc" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/tokenplan/subscription/stats</code></div>

  本接口是阿里云 OpenAPI，采用 AccessKey 签名（签名算法 `ACS3-HMAC-SHA256`），不支持 `Authorization: Bearer {API_KEY}` 方式。请求需携带公共请求头 `x-acs-action: GetSubscriptionStats`、`x-acs-version: 2026-02-10`、`x-acs-date`、`x-acs-content-sha256`、`x-acs-signature-nonce` 以及 `Authorization`。

  推荐使用阿里云 SDK 或 [OpenAPI Explorer](https://api.aliyun.com/api/ModelStudio/2026-02-10/GetSubscriptionStats) 发起调用，可免去自行计算签名。详细说明见[认证](/zh/model-studio/token-plan-api-authentication)。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求参数 <span id="tp7448744f47" />

      <p>该接口无请求参数。</p>

      ## 返回参数 <span id="tp83612d1380" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Success</code><span className="rkb-api-type">boolean</span></div>

          调用接口是否成功：<br />true：成功<br />false：失败
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Code</code><span className="rkb-api-type">string</span></div>

          响应状态码。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Message</code><span className="rkb-api-type">string</span></div>

          响应信息。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Data</code><span className="rkb-api-type">object</span></div>

          业务数据

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SubscriptionStartTime</code><span className="rkb-api-type">integer</span></div>

              订阅开始时间,毫秒
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SubscriptionEndTime</code><span className="rkb-api-type">integer</span></div>

              订阅结束时间，毫秒
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Items</code><span className="rkb-api-type">Array\[Object]</span></div>

              席位信息列表（按 specType 分组）

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SeatType</code><span className="rkb-api-type">string</span></div>

                  席位类型（specType）<br />standard - 标准席位<br />pro - 高级席位<br />max - 尊享席位
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SeatRefreshTime</code><span className="rkb-api-type">integer</span></div>

                  本周期刷新时间，毫秒
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>TotalSeats</code><span className="rkb-api-type">integer</span></div>

                  总席位数
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>AssignedSeats</code><span className="rkb-api-type">integer</span></div>

                  已分配席位数
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SeatCredits</code><span className="rkb-api-type">number</span></div>

                  席位总 Credits 额度
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SeatRemainingCredits</code><span className="rkb-api-type">number</span></div>

                  本周期剩余 Credits
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="tp96c97993b3" />

      <CodeGroup>
        ```bash curl
        curl -X GET "https://modelstudio.cn-beijing.aliyuncs.com/tokenplan/subscription/stats" \
            --header "x-acs-action: GetSubscriptionStats" \
            --header "x-acs-version: 2026-02-10" \
            --header "x-acs-date: 2026-01-01T12:00:00Z" \
            --header "x-acs-content-sha256: e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855" \
            --header "x-acs-signature-nonce: ${SIGNATURE_NONCE}" \
            --header "Authorization: ACS3-HMAC-SHA256 Credential=${ALIBABA_CLOUD_ACCESS_KEY_ID},SignedHeaders=host;x-acs-action;x-acs-content-sha256;x-acs-date;x-acs-signature-nonce;x-acs-version,Signature=${SIGNATURE}"
        ```

        ```python Python
        import os

        from alibabacloud_modelstudio20260210.client import Client
        from alibabacloud_modelstudio20260210 import models
        from alibabacloud_tea_openapi import models as open_api_models

        config = open_api_models.Config(
            access_key_id=os.environ["ALIBABA_CLOUD_ACCESS_KEY_ID"],
            access_key_secret=os.environ["ALIBABA_CLOUD_ACCESS_KEY_SECRET"],
            endpoint="modelstudio.cn-beijing.aliyuncs.com",
        )
        client = Client(config)

        request = models.GetSubscriptionStatsRequest()
        response = client.get_subscription_stats(request)
        print(response.body)
        ```

        ```java Java
        import com.aliyun.auth.credentials.Credential;
        import com.aliyun.auth.credentials.provider.StaticCredentialProvider;
        import com.aliyun.sdk.service.modelstudio20260210.AsyncClient;
        import com.aliyun.sdk.service.modelstudio20260210.DefaultAsyncClientBuilder;
        import com.aliyun.sdk.service.modelstudio20260210.models.GetSubscriptionStatsRequest;
        import com.aliyun.sdk.service.modelstudio20260210.models.GetSubscriptionStatsResponse;

        public class GetSubscriptionStats {
            public static void main(String[] args) throws Exception {
                StaticCredentialProvider provider = StaticCredentialProvider.create(Credential.builder()
                    .accessKeyId(System.getenv("ALIBABA_CLOUD_ACCESS_KEY_ID"))
                    .accessKeySecret(System.getenv("ALIBABA_CLOUD_ACCESS_KEY_SECRET"))
                    .build());
                AsyncClient client = new DefaultAsyncClientBuilder()
                    .credentialsProvider(provider)
                    .region("cn-beijing")
                    .build();

                GetSubscriptionStatsRequest request = GetSubscriptionStatsRequest.builder().build();
                GetSubscriptionStatsResponse response = client.getSubscriptionStats(request).get();
                System.out.println(response.getBody());
                client.close();
            }
        }
        ```
      </CodeGroup>

      ## 返回示例 <span id="tp1813294040" />

      ```json expandable
      {
        "Success": true,
        "Data": {
          "SubscriptionStartTime": 1788328800000,
          "SubscriptionEndTime": 1790920800000,
          "Items": [
            {
              "SeatType": "standard",
              "SeatRefreshTime": 1790920800000,
              "TotalSeats": 2,
              "AssignedSeats": 1,
              "SeatCredits": 100,
              "SeatRemainingCredits": 40
            }
          ]
        }
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="tpfe19ee0400" />

如果调用失败，会返回错误信息。更多错误码及解决方法，请参见[Token Plan API 错误码](/zh/model-studio/token-plan-api-error-codes)。
