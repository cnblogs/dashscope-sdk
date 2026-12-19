> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取账号详情

> 获取TokenPlan账号详情及组织信息

<meta property="og:title" content="获取账号详情" />

## 前提条件 <span id="tpd8c7ec13af" />

已获取阿里云账号或 RAM 用户的 AccessKey，并已为其授予调用本接口所需的 RAM 权限。建议将 AccessKey 配置为环境变量 `ALIBABA_CLOUD_ACCESS_KEY_ID` 和 `ALIBABA_CLOUD_ACCESS_KEY_SECRET`，避免明文写入代码。

## 接口 <span id="tpfecdfb73cd" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/tokenplan/account</code></div>

  本接口是阿里云 OpenAPI，采用 AccessKey 签名（签名算法 `ACS3-HMAC-SHA256`），不支持 `Authorization: Bearer {API_KEY}` 方式。请求需携带公共请求头 `x-acs-action: GetTokenPlanAccountDetail`、`x-acs-version: 2026-02-10`、`x-acs-date`、`x-acs-content-sha256`、`x-acs-signature-nonce` 以及 `Authorization`。

  推荐使用阿里云 SDK 或 [OpenAPI Explorer](https://api.aliyun.com/api/ModelStudio/2026-02-10/GetTokenPlanAccountDetail) 发起调用，可免去自行计算签名。详细说明见[认证](/zh/model-studio/token-plan-api-authentication)。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求参数 <span id="tp18869f904b" />

      该接口无请求参数。

      ## 返回参数 <span id="tp76888e64bf" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Success</code><span className="rkb-api-type">boolean</span></div>

          调用接口是否成功：true 成功，false 失败。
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

          业务数据。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>AccountId</code><span className="rkb-api-type">string</span></div>

              账号 ID。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>AccountType</code><span className="rkb-api-type">string</span></div>

              账号类型：`ALIYUN`、`SSO`、`SA`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>IsDeleted</code><span className="rkb-api-type">boolean</span></div>

              账号全局状态：0=正常，1=已冻结。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Name</code><span className="rkb-api-type">string</span></div>

              账号显示名称。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>AliyunUid</code><span className="rkb-api-type">string</span></div>

              阿里云 UID（ALIYUN 类型账号）。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Email</code><span className="rkb-api-type">string</span></div>

              邮箱（SSO 类型账号）。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>CreatedAt</code><span className="rkb-api-type">string</span></div>

              创建时间。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>OrgMemberships</code><span className="rkb-api-type">Array\[Object]</span></div>

              组织成员关系列表（树形结构，组织 → 工作空间）。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>OrgId</code><span className="rkb-api-type">string</span></div>

                  组织 ID。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>MemberStatus</code><span className="rkb-api-type">string</span></div>

                  组织成员状态：`ACTIVE`、`INITIAL`、`FROZEN`。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>RoleId</code><span className="rkb-api-type">string</span></div>

                  组织角色 ID。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>RoleCode</code><span className="rkb-api-type">string</span></div>

                  组织角色编码：`ORG_OWNER`、`ORG_ADMIN`、`ORG_MEMBER`。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Workspaces</code><span className="rkb-api-type">Array\[Object]</span></div>

                  该组织下账号已加入的工作空间列表。

                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>WorkspaceId</code><span className="rkb-api-type">string</span></div>

                      工作空间 ID。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>MemberStatus</code><span className="rkb-api-type">string</span></div>

                      成员状态：`ACTIVE`、`FROZEN`。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>RoleId</code><span className="rkb-api-type">string</span></div>

                      工作空间角色 ID。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>RoleCode</code><span className="rkb-api-type">string</span></div>

                      工作空间角色编码：`WS_ADMIN`、`WS_MEMBER`。
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>HttpStatusCode</code><span className="rkb-api-type">integer</span></div>

          HTTP 状态码。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>RequestId</code><span className="rkb-api-type">string</span></div>

          请求唯一标识。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="tp042836b244" />

      <CodeGroup>
        ```bash curl
        curl -X GET "https://modelstudio.cn-beijing.aliyuncs.com/tokenplan/account" \
            --header "x-acs-action: GetTokenPlanAccountDetail" \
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

        request = models.GetTokenPlanAccountDetailRequest()
        response = client.get_token_plan_account_detail(request)
        print(response.body)
        ```

        ```java Java
        import com.aliyun.auth.credentials.Credential;
        import com.aliyun.auth.credentials.provider.StaticCredentialProvider;
        import com.aliyun.sdk.service.modelstudio20260210.AsyncClient;
        import com.aliyun.sdk.service.modelstudio20260210.DefaultAsyncClientBuilder;
        import com.aliyun.sdk.service.modelstudio20260210.models.GetTokenPlanAccountDetailRequest;
        import com.aliyun.sdk.service.modelstudio20260210.models.GetTokenPlanAccountDetailResponse;

        public class GetTokenPlanAccountDetail {
            public static void main(String[] args) throws Exception {
                StaticCredentialProvider provider = StaticCredentialProvider.create(Credential.builder()
                    .accessKeyId(System.getenv("ALIBABA_CLOUD_ACCESS_KEY_ID"))
                    .accessKeySecret(System.getenv("ALIBABA_CLOUD_ACCESS_KEY_SECRET"))
                    .build());
                AsyncClient client = new DefaultAsyncClientBuilder()
                    .credentialsProvider(provider)
                    .region("cn-beijing")
                    .build();

                GetTokenPlanAccountDetailRequest request = GetTokenPlanAccountDetailRequest.builder().build();
                GetTokenPlanAccountDetailResponse response = client.getTokenPlanAccountDetail(request).get();
                System.out.println(response.getBody());
                client.close();
            }
        }
        ```
      </CodeGroup>

      ## 返回示例 <span id="tpc58f9bfcab" />

      ```json expandable
      {
        "Success": true,
        "Data": {
          "AccountId": "acc_123456789",
          "AccountType": "ALIYUN",
          "IsDeleted": false,
          "Name": "test_name",
          "AliyunUid": "1122334455",
          "Email": "test@email.com",
          "CreatedAt": "Thu May 28 14:33:52 CST 2026",
          "OrgMemberships": [
            {
              "OrgId": "org_123456789",
              "MemberStatus": "ACTIVE",
              "RoleId": "SYSTEM_ROLE_ORG_OWNER",
              "RoleCode": "ORG_OWNER",
              "Workspaces": [
                {
                  "WorkspaceId": "ws_123456789",
                  "MemberStatus": "ACTIVE",
                  "RoleId": "SYSTEM_ROLE_WS_ADMIN",
                  "RoleCode": "WS_ADMIN"
                }
              ]
            }
          ]
        }
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="tp23a3979af5" />

如果调用失败，会返回错误信息。更多错误码及解决方法，请参见[Token Plan API 错误码](/zh/model-studio/token-plan-api-error-codes)。
