> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询成员列表

> 查询组织成员列表（含席位信息），支持按名称、状态、是否分配席位过滤，支持分页。

<meta property="og:title" content="查询成员列表" />

## 前提条件 <span id="tp9d58ab803f" />

已获取阿里云账号或 RAM 用户的 AccessKey，并已为其授予调用本接口所需的 RAM 权限。建议将 AccessKey 配置为环境变量 `ALIBABA_CLOUD_ACCESS_KEY_ID` 和 `ALIBABA_CLOUD_ACCESS_KEY_SECRET`，避免明文写入代码。

## 接口 <span id="tp0fb8f9b31d" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/tokenplan/organization/members</code></div>

  本接口是阿里云 OpenAPI，采用 AccessKey 签名（签名算法 `ACS3-HMAC-SHA256`），不支持 `Authorization: Bearer {API_KEY}` 方式。请求需携带公共请求头 `x-acs-action: ListOrganizationMembers`、`x-acs-version: 2026-02-10`、`x-acs-date`、`x-acs-content-sha256`、`x-acs-signature-nonce` 以及 `Authorization`。

  推荐使用阿里云 SDK 或 [OpenAPI Explorer](https://api.aliyun.com/api/ModelStudio/2026-02-10/ListOrganizationMembers) 发起调用，可免去自行计算签名。详细说明见[认证](/zh/model-studio/token-plan-api-authentication)。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求参数 <span id="tp22967c2560" />

      所有参数均通过 Query String 传递。

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Name</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          成员名称模糊过滤（匹配 accountName 或 email，忽略大小写）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Status</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          成员状态过滤（如 ACTIVE、FROZEN），null 表示不过滤
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>HasSeat</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

          是否已分配席位过滤：
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>PageNum</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          页码，从 1 开始，默认 1
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>PageSize</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页条数，默认 20，最大 100
        </div>
      </div>

      ## 返回参数 <span id="tpa543f42463" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>PageNo</code><span className="rkb-api-type">integer</span></div>

          当前页码
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>PageSize</code><span className="rkb-api-type">integer</span></div>

          每页数量
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Total</code><span className="rkb-api-type">integer</span></div>

          总记录数
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Success</code><span className="rkb-api-type">boolean</span></div>

          是否成功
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
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Data</code><span className="rkb-api-type">Array\[Object]</span></div>

          业务数据

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>AccountId</code><span className="rkb-api-type">string</span></div>

              成员账号 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>AccountName</code><span className="rkb-api-type">string</span></div>

              成员账号名称
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>AccountBizId</code><span className="rkb-api-type">string</span></div>

              成员业务 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Email</code><span className="rkb-api-type">string</span></div>

              成员邮箱
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>OrgId</code><span className="rkb-api-type">string</span></div>

              组织 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Status</code><span className="rkb-api-type">string</span></div>

              成员状态
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Roles</code><span className="rkb-api-type">Array</span></div>

              成员角色列表
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>GmtCreate</code><span className="rkb-api-type">string</span></div>

              加入时间
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SeatId</code><span className="rkb-api-type">string</span></div>

              席位资源分配 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SpecType</code><span className="rkb-api-type">string</span></div>

              席位规格类型<br />standard - 标准席位<br />pro - 高级席位<br />max - 尊享席位
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>ApiKeyId</code><span className="rkb-api-type">string</span></div>

              API Key ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>MaskedApiKey</code><span className="rkb-api-type">string</span></div>

              脱敏 API Key
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>PackLimitInfo</code><span className="rkb-api-type">object</span></div>

              成员的套餐额度限制信息。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>HasShareLimit</code><span className="rkb-api-type">boolean</span></div>

                  是否启用共享额度上限。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>UpperLimit</code><span className="rkb-api-type">number</span></div>

                  共享额度上限。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>UsedCredits</code><span className="rkb-api-type">number</span></div>

                  已使用的 Credits。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>AvailableLimit</code><span className="rkb-api-type">number</span></div>

                  可用额度。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>FrozenCredits</code><span className="rkb-api-type">number</span></div>

                  冻结的 Credits。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>IsAvailable</code><span className="rkb-api-type">boolean</span></div>

                  额度是否可用。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>CycleStartTime</code><span className="rkb-api-type">integer</span></div>

                  当前周期开始时间。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>CycleEndTime</code><span className="rkb-api-type">integer</span></div>

                  当前周期结束时间。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>LastConfirmedTime</code><span className="rkb-api-type">integer</span></div>

                  上次确认时间。
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SubscriptionInfo</code><span className="rkb-api-type">object</span></div>

              成员的订阅信息。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>InstanceCode</code><span className="rkb-api-type">string</span></div>

                  订阅实例 Code。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>ProductCode</code><span className="rkb-api-type">string</span></div>

                  产品代码。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SpecType</code><span className="rkb-api-type">string</span></div>

                  席位规格类型。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>PayMode</code><span className="rkb-api-type">string</span></div>

                  付费模式。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Status</code><span className="rkb-api-type">string</span></div>

                  订阅状态。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>StartTime</code><span className="rkb-api-type">integer</span></div>

                  订阅开始时间。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>EndTime</code><span className="rkb-api-type">integer</span></div>

                  订阅结束时间。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>EquityList</code><span className="rkb-api-type">Array\[Object]</span></div>

                  订阅权益列表。

                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>EquityType</code><span className="rkb-api-type">string</span></div>

                      权益类型。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>CycleStartTime</code><span className="rkb-api-type">integer</span></div>

                      权益周期开始时间。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>CycleEndTime</code><span className="rkb-api-type">integer</span></div>

                      权益周期结束时间。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>CycleTotalValue</code><span className="rkb-api-type">number</span></div>

                      权益周期总额度。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>CycleSurplusValue</code><span className="rkb-api-type">number</span></div>

                      权益周期剩余额度。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>EquityUnit</code><span className="rkb-api-type">string</span></div>

                      权益单位。
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="tp412cbc40c7" />

      <CodeGroup>
        ```bash curl
        curl -X GET "https://modelstudio.cn-beijing.aliyuncs.com/tokenplan/organization/members?Name=成员名称&Status=ACTIVE&HasSeat=true&PageNum=1&PageSize=20" \
            --header "x-acs-action: ListOrganizationMembers" \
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

        request = models.ListOrganizationMembersRequest(
            name="成员名称",
            status="ACTIVE",
            has_seat=True,
            page_num=1,
            page_size=20,
        )
        response = client.list_organization_members(request)
        print(response.body)
        ```

        ```java Java
        import com.aliyun.auth.credentials.Credential;
        import com.aliyun.auth.credentials.provider.StaticCredentialProvider;
        import com.aliyun.sdk.service.modelstudio20260210.AsyncClient;
        import com.aliyun.sdk.service.modelstudio20260210.DefaultAsyncClientBuilder;
        import com.aliyun.sdk.service.modelstudio20260210.models.ListOrganizationMembersRequest;
        import com.aliyun.sdk.service.modelstudio20260210.models.ListOrganizationMembersResponse;

        public class ListOrganizationMembers {
            public static void main(String[] args) throws Exception {
                StaticCredentialProvider provider = StaticCredentialProvider.create(Credential.builder()
                    .accessKeyId(System.getenv("ALIBABA_CLOUD_ACCESS_KEY_ID"))
                    .accessKeySecret(System.getenv("ALIBABA_CLOUD_ACCESS_KEY_SECRET"))
                    .build());
                AsyncClient client = new DefaultAsyncClientBuilder()
                    .credentialsProvider(provider)
                    .region("cn-beijing")
                    .build();

                ListOrganizationMembersRequest request = ListOrganizationMembersRequest.builder()
                    .name("成员名称")
                    .status("ACTIVE")
                    .hasSeat(true)
                    .pageNum(1)
                    .pageSize(20)
                    .build();
                ListOrganizationMembersResponse response = client.listOrganizationMembers(request).get();
                System.out.println(response.getBody());
                client.close();
            }
        }
        ```
      </CodeGroup>

      ## 返回示例 <span id="tpde5bfe7f8b" />

      ```json expandable
      {
        "PageNo": 18,
        "PageSize": 20,
        "Total": 1,
        "Success": true,
        "Data": [
          {
            "AccountId": "acc_123456789",
            "AccountName": "test_001",
            "AccountBizId": "112233",
            "Email": "test@email.com",
            "OrgId": "org_123456789",
            "Status": "ACTIVE",
            "Roles": [
              "ORG_MEMBER"
            ],
            "GmtCreate": "Sun May 10 05:01:49 CST 2026",
            "SeatId": "seat_123456",
            "SpecType": "standard",
            "ApiKeyId": "key_123456789",
            "MaskedApiKey": "prefix.abc****456",
            "PackLimitInfo": {
              "HasShareLimit": true,
              "UpperLimit": 0,
              "UsedCredits": 0,
              "AvailableLimit": 0,
              "FrozenCredits": 0,
              "IsAvailable": true,
              "CycleStartTime": 0,
              "CycleEndTime": 0,
              "LastConfirmedTime": 0
            },
            "SubscriptionInfo": {
              "InstanceCode": "",
              "ProductCode": "",
              "SpecType": "",
              "PayMode": "",
              "Status": "",
              "StartTime": 0,
              "EndTime": 0,
              "EquityList": [
                {
                  "EquityType": "",
                  "CycleStartTime": 0,
                  "CycleEndTime": 0,
                  "CycleTotalValue": 0,
                  "CycleSurplusValue": 0,
                  "EquityUnit": ""
                }
              ]
            }
          }
        ]
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="tp2a70b91abb" />

如果调用失败，会返回错误信息。更多错误码及解决方法，请参见[Token Plan API 错误码](/zh/model-studio/token-plan-api-error-codes)。
