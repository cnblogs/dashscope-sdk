> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询订阅席位明细

> 分页查询订阅席位明细。

<meta property="og:title" content="查询订阅席位明细" />

## 前提条件 <span id="tp93bdb8ad5e" />

已获取阿里云账号或 RAM 用户的 AccessKey，并已为其授予调用本接口所需的 RAM 权限。建议将 AccessKey 配置为环境变量 `ALIBABA_CLOUD_ACCESS_KEY_ID` 和 `ALIBABA_CLOUD_ACCESS_KEY_SECRET`，避免明文写入代码。

## 接口 <span id="tpea9eb6c16f" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/tokenplan/subscription/seat-detail</code></div>

  本接口是阿里云 OpenAPI，采用 AccessKey 签名（签名算法 `ACS3-HMAC-SHA256`），不支持 `Authorization: Bearer {API_KEY}` 方式。请求需携带公共请求头 `x-acs-action: GetSubscriptionSeatDetails`、`x-acs-version: 2026-02-10`、`x-acs-date`、`x-acs-content-sha256`、`x-acs-signature-nonce` 以及 `Authorization`。

  推荐使用阿里云 SDK 或 [OpenAPI Explorer](https://api.aliyun.com/api/ModelStudio/2026-02-10/GetSubscriptionSeatDetails) 发起调用，可免去自行计算签名。详细说明见[认证](/zh/model-studio/token-plan-api-authentication)。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求参数 <span id="tp86a568824e" />

      所有参数均通过 Query String 传递。数组类型参数（StatusList）使用 Flat 格式：以 `参数名.序号` 逐个传递，序号从 1 开始，例如 `StatusList.1=NORMAL`、`StatusList.2=<第二个取值>`。

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>PageNo</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          分页页号。默认值：1 取值范围：正整数。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>PageSize</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          分页参数：每页显示条数，默认值 10。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>StatusList</code><span className="rkb-api-type">Array</span><span className="rkb-api-optional">可选</span></div>

          席位状态筛选列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SeatId</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          席位 id
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SeatType</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          席位类型（specType）<br />standard - 标准席位<br />pro - 高级席位<br />max - 尊享席位
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>InstanceCode</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          席位实例 ID。可从返回的 <code>InstanceCode</code> 字段获取。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>QueryAssigned</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

          席位分配状态筛选项。true=已分配，false=未分配，null=全部
        </div>
      </div>

      ## 返回参数 <span id="tp2cc9d89835" />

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
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Items</code><span className="rkb-api-type">Array\[Object]</span></div>

              数据项

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>InstanceCode</code><span className="rkb-api-type">string</span></div>

                  席位 instance code
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>EquityList</code><span className="rkb-api-type">Array\[Object]</span></div>

                  当前生效的权益实例，对 TokenPlan 产品，该列表只会有一个生效的权益实例

                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>EquityType</code><span className="rkb-api-type">string</span></div>

                      权益类型（如 CREDITS、SPN、资源包等）
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>CycleInstanceId</code><span className="rkb-api-type">string</span></div>

                      权益 code（订阅 code，credits 场景下不需要消费）
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>CycleStartTime</code><span className="rkb-api-type">integer</span></div>

                      当前周期开始时间，毫秒
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>CycleEndTime</code><span className="rkb-api-type">integer</span></div>

                      当前周期结束时间，毫秒
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>CycleTotalValue</code><span className="rkb-api-type">number</span></div>

                      当前周期的总额度
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>CycleSurplusValue</code><span className="rkb-api-type">number</span></div>

                      当前周期的剩余额度
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>CycleVersion</code><span className="rkb-api-type">integer</span></div>

                      当前周期的时序版本
                    </div>
                  </div>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>EndTime</code><span className="rkb-api-type">integer</span></div>

                  席位过期时间
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SeatId</code><span className="rkb-api-type">string</span></div>

                  席位 ID
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SpecType</code><span className="rkb-api-type">string</span></div>

                  席位类型<br />standard - 标准席位<br />pro - 高级席位<br />max - 尊享席位
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>StartTime</code><span className="rkb-api-type">integer</span></div>

                  席位开始时间
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>AssignedStatus</code><span className="rkb-api-type">string</span></div>

                  分配状态<br />ASSIGNED<br />UNASSIGNED
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>AccountId</code><span className="rkb-api-type">string</span></div>

                  绑定的成员账号 ID
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>AccountName</code><span className="rkb-api-type">string</span></div>

                  成员账号名称
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>AccountEmail</code><span className="rkb-api-type">string</span></div>

                  成员账号邮箱
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Status</code><span className="rkb-api-type">string</span></div>

                  席位状态：<br />CREATING —— 创建中<br />NORMAL —— 有效状态<br />LIMIT ——欠费受限<br />RELEASE —— 到期释放<br />STOP —— 到期停机<br />REFUNDED —— 已退款
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Total</code><span className="rkb-api-type">integer</span></div>

              席位的总数量
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>PageNo</code><span className="rkb-api-type">integer</span></div>

              页码，取值大于 0 且不超过 Integer 数据类型的最大值
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>PageSize</code><span className="rkb-api-type">integer</span></div>

              每页条数。
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="tp47f3bd9e68" />

      <CodeGroup>
        ```bash curl
        curl -X GET "https://modelstudio.cn-beijing.aliyuncs.com/tokenplan/subscription/seat-detail?PageNo=1&PageSize=10&StatusList.1=NORMAL&SeatId=seat-123456&SeatType=standard&QueryAssigned=true" \
            --header "x-acs-action: GetSubscriptionSeatDetails" \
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

        request = models.GetSubscriptionSeatDetailsRequest(
            page_no=1,
            page_size=10,
            status_list=["NORMAL"],
            seat_id="seat-123456",
            seat_type="standard",
            query_assigned=True,
        )
        response = client.get_subscription_seat_details(request)
        print(response.body)
        ```

        ```java Java
        import java.util.Arrays;

        import com.aliyun.auth.credentials.Credential;
        import com.aliyun.auth.credentials.provider.StaticCredentialProvider;
        import com.aliyun.sdk.service.modelstudio20260210.AsyncClient;
        import com.aliyun.sdk.service.modelstudio20260210.DefaultAsyncClientBuilder;
        import com.aliyun.sdk.service.modelstudio20260210.models.GetSubscriptionSeatDetailsRequest;
        import com.aliyun.sdk.service.modelstudio20260210.models.GetSubscriptionSeatDetailsResponse;

        public class GetSubscriptionSeatDetails {
            public static void main(String[] args) throws Exception {
                StaticCredentialProvider provider = StaticCredentialProvider.create(Credential.builder()
                    .accessKeyId(System.getenv("ALIBABA_CLOUD_ACCESS_KEY_ID"))
                    .accessKeySecret(System.getenv("ALIBABA_CLOUD_ACCESS_KEY_SECRET"))
                    .build());
                AsyncClient client = new DefaultAsyncClientBuilder()
                    .credentialsProvider(provider)
                    .region("cn-beijing")
                    .build();

                GetSubscriptionSeatDetailsRequest request = GetSubscriptionSeatDetailsRequest.builder()
                    .pageNo(1)
                    .pageSize(10)
                    .statusList(Arrays.asList("NORMAL"))
                    .seatId("seat-123456")
                    .seatType("standard")
                    .queryAssigned(true)
                    .build();
                GetSubscriptionSeatDetailsResponse response = client.getSubscriptionSeatDetails(request).get();
                System.out.println(response.getBody());
                client.close();
            }
        }
        ```
      </CodeGroup>

      ## 返回示例 <span id="tp671e0aa824" />

      ```json expandable
      {
        "Success": true,
        "Data": {
          "Items": [
            {
              "InstanceCode": "subs-1234567",
              "EquityList": [
                {
                  "EquityType": "CREDITS",
                  "CycleInstanceId": "123456",
                  "CycleStartTime": 1788328800000,
                  "CycleEndTime": 1790920800000,
                  "CycleTotalValue": 100,
                  "CycleSurplusValue": 40,
                  "CycleVersion": 1
                }
              ],
              "EndTime": 1790920800000,
              "SeatId": "seat_123456",
              "SpecType": "standard",
              "StartTime": 1788328800000,
              "AssignedStatus": "ASSIGNED",
              "AccountId": "acc_123456789",
              "AccountName": "ExampleName",
              "AccountEmail": "test@email.com",
              "Status": "NORMAL"
            }
          ],
          "Total": 100,
          "PageNo": 1,
          "PageSize": 10
        }
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="tp81ab615951" />

如果调用失败，会返回错误信息。更多错误码及解决方法，请参见[Token Plan API 错误码](/zh/model-studio/token-plan-api-error-codes)。
