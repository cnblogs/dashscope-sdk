> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取成员与席位统计

> 查询组织成员统计信息，包含成员总数、管理员数、普通成员数、已分配席位成员数、未分配席位成员数。

<meta property="og:title" content="获取成员与席位统计" />

## 前提条件 <span id="tpbb6827e85a" />

已获取阿里云账号或 RAM 用户的 AccessKey，并已为其授予调用本接口所需的 RAM 权限。建议将 AccessKey 配置为环境变量 `ALIBABA_CLOUD_ACCESS_KEY_ID` 和 `ALIBABA_CLOUD_ACCESS_KEY_SECRET`，避免明文写入代码。

## 接口 <span id="tpddac43fea6" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/tokenplan/organization/member-seat-stats</code></div>

  本接口是阿里云 OpenAPI，采用 AccessKey 签名（签名算法 `ACS3-HMAC-SHA256`），不支持 `Authorization: Bearer {API_KEY}` 方式。请求需携带公共请求头 `x-acs-action: GetOrganizationMemberSeatStats`、`x-acs-version: 2026-02-10`、`x-acs-date`、`x-acs-content-sha256`、`x-acs-signature-nonce` 以及 `Authorization`。

  推荐使用阿里云 SDK 或 [OpenAPI Explorer](https://api.aliyun.com/api/ModelStudio/2026-02-10/GetOrganizationMemberSeatStats) 发起调用，可免去自行计算签名。详细说明见[认证](/zh/model-studio/token-plan-api-authentication)。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求参数 <span id="tpf56162fb67" />

      <p>该接口无请求参数。</p>

      ## 返回参数 <span id="tp8df6d1e902" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>OrgId</code><span className="rkb-api-type">string</span></div>

          组织 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>TotalMemberCount</code><span className="rkb-api-type">integer</span></div>

          成员总数
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>OwnerRoleUserCount</code><span className="rkb-api-type">integer</span></div>

          主账号数（ORG\_OWNER 角色）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>AdminRoleUserCount</code><span className="rkb-api-type">integer</span></div>

          管理员数（ORG\_ADMIN 角色）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>MemberRoleUserCount</code><span className="rkb-api-type">integer</span></div>

          普通成员数（ORG\_MEMBER 角色）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>SeatedMemberCount</code><span className="rkb-api-type">integer</span></div>

          已分配席位成员数
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>UnseatedMemberCount</code><span className="rkb-api-type">integer</span></div>

          未分配席位成员数
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="tp6aedeab040" />

      <CodeGroup>
        ```bash curl
        curl -X GET "https://modelstudio.cn-beijing.aliyuncs.com/tokenplan/organization/member-seat-stats" \
            --header "x-acs-action: GetOrganizationMemberSeatStats" \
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

        request = models.GetOrganizationMemberSeatStatsRequest()
        response = client.get_organization_member_seat_stats(request)
        print(response.body)
        ```

        ```java Java
        import com.aliyun.auth.credentials.Credential;
        import com.aliyun.auth.credentials.provider.StaticCredentialProvider;
        import com.aliyun.sdk.service.modelstudio20260210.AsyncClient;
        import com.aliyun.sdk.service.modelstudio20260210.DefaultAsyncClientBuilder;
        import com.aliyun.sdk.service.modelstudio20260210.models.GetOrganizationMemberSeatStatsRequest;
        import com.aliyun.sdk.service.modelstudio20260210.models.GetOrganizationMemberSeatStatsResponse;

        public class GetOrganizationMemberSeatStats {
            public static void main(String[] args) throws Exception {
                StaticCredentialProvider provider = StaticCredentialProvider.create(Credential.builder()
                    .accessKeyId(System.getenv("ALIBABA_CLOUD_ACCESS_KEY_ID"))
                    .accessKeySecret(System.getenv("ALIBABA_CLOUD_ACCESS_KEY_SECRET"))
                    .build());
                AsyncClient client = new DefaultAsyncClientBuilder()
                    .credentialsProvider(provider)
                    .region("cn-beijing")
                    .build();

                GetOrganizationMemberSeatStatsRequest request = GetOrganizationMemberSeatStatsRequest.builder().build();
                GetOrganizationMemberSeatStatsResponse response = client.getOrganizationMemberSeatStats(request).get();
                System.out.println(response.getBody());
                client.close();
            }
        }
        ```
      </CodeGroup>

      ## 返回示例 <span id="tp856445eea3" />

      ```json expandable
      {
        "OrgId": "5ffd468b1e45db3c1cc26ad6",
        "TotalMemberCount": 12,
        "OwnerRoleUserCount": 1,
        "AdminRoleUserCount": 3,
        "MemberRoleUserCount": 8,
        "SeatedMemberCount": 2,
        "UnseatedMemberCount": 10
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="tpdc99b51a5f" />

如果调用失败，会返回错误信息。更多错误码及解决方法，请参见[Token Plan API 错误码](/zh/model-studio/token-plan-api-error-codes)。
