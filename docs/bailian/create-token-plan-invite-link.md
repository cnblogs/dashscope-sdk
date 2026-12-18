> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建成员邀请链接

> 创建TokenPlan成员邀请链接

<meta property="og:title" content="创建成员邀请链接" />

## 前提条件 <span id="tp7be3a608a2" />

已获取阿里云账号或 RAM 用户的 AccessKey，并已为其授予调用本接口所需的 RAM 权限。建议将 AccessKey 配置为环境变量 `ALIBABA_CLOUD_ACCESS_KEY_ID` 和 `ALIBABA_CLOUD_ACCESS_KEY_SECRET`，避免明文写入代码。

## 接口 <span id="tpf6e464c622" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/tokenplan/invite/link/create</code></div>

  本接口是阿里云 OpenAPI，采用 AccessKey 签名（签名算法 `ACS3-HMAC-SHA256`），不支持 `Authorization: Bearer {API_KEY}` 方式。请求需携带公共请求头 `x-acs-action: CreateTokenPlanInviteLink`、`x-acs-version: 2026-02-10`、`x-acs-date`、`x-acs-content-sha256`、`x-acs-signature-nonce` 以及 `Authorization`。

  推荐使用阿里云 SDK 或 [OpenAPI Explorer](https://api.aliyun.com/api/ModelStudio/2026-02-10/CreateTokenPlanInviteLink) 发起调用，可免去自行计算签名。详细说明见[认证](/zh/model-studio/token-plan-api-authentication)。

  用户只允许拥有一个有效的邀请链接<br />若用户已有有效的邀请链接，该接口将返回这个链接<br />若需要创建新的链接，请调用 RevokeTokenPlanInviteLink 接口失效当前的链接<br />该接口只返回生成的 token，邀请链接的拼接格式为 https\://{host}/accept-invite?token=\[token]\&orgId=\[orgId]<br />host 为 tokenplan-enterprise.bailian.aliyunportal.com

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求参数 <span id="tp9dfe10d203" />

      所有参数均通过 Query String 传递。

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>ExpireType</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          过期档位，默认 DAYS\_7<br />DAYS\_7<br />DAYS\_30<br />MONTHS\_6<br />YEAR\_1
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SsoSource</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          邀请链接绑定的 SSO 登录方式:<br />SAML<br />DINGTALK
        </div>
      </div>

      ## 返回参数 <span id="tp6573b7b0a6" />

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

          业务参数

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Token</code><span className="rkb-api-type">string</span></div>

              生成的 Token
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="tpabfacbf531" />

      <CodeGroup>
        ```bash curl
        curl -X POST "https://modelstudio.cn-beijing.aliyuncs.com/tokenplan/invite/link/create?ExpireType=DAYS_7&SsoSource=SAML" \
            --header "x-acs-action: CreateTokenPlanInviteLink" \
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

        request = models.CreateTokenPlanInviteLinkRequest(
            expire_type="DAYS_7",
            sso_source="SAML",
        )
        response = client.create_token_plan_invite_link(request)
        print(response.body)
        ```

        ```java Java
        import com.aliyun.auth.credentials.Credential;
        import com.aliyun.auth.credentials.provider.StaticCredentialProvider;
        import com.aliyun.sdk.service.modelstudio20260210.AsyncClient;
        import com.aliyun.sdk.service.modelstudio20260210.DefaultAsyncClientBuilder;
        import com.aliyun.sdk.service.modelstudio20260210.models.CreateTokenPlanInviteLinkRequest;
        import com.aliyun.sdk.service.modelstudio20260210.models.CreateTokenPlanInviteLinkResponse;

        public class CreateTokenPlanInviteLink {
            public static void main(String[] args) throws Exception {
                StaticCredentialProvider provider = StaticCredentialProvider.create(Credential.builder()
                    .accessKeyId(System.getenv("ALIBABA_CLOUD_ACCESS_KEY_ID"))
                    .accessKeySecret(System.getenv("ALIBABA_CLOUD_ACCESS_KEY_SECRET"))
                    .build());
                AsyncClient client = new DefaultAsyncClientBuilder()
                    .credentialsProvider(provider)
                    .region("cn-beijing")
                    .build();

                CreateTokenPlanInviteLinkRequest request = CreateTokenPlanInviteLinkRequest.builder()
                    .expireType("DAYS_7")
                    .ssoSource("SAML")
                    .build();
                CreateTokenPlanInviteLinkResponse response = client.createTokenPlanInviteLink(request).get();
                System.out.println(response.getBody());
                client.close();
            }
        }
        ```
      </CodeGroup>

      ## 返回示例 <span id="tpa837cbf059" />

      ```json expandable
      {
        "Success": true,
        "Data": {
          "Token": "sk-ws-D.****.*******"
        }
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="tp70e3349b1e" />

如果调用失败，会返回错误信息。更多错误码及解决方法，请参见[Token Plan API 错误码](/zh/model-studio/token-plan-api-error-codes)。
