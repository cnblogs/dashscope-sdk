> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 批量回收席位

> 批量回收成员层席位

<meta property="og:title" content="批量回收席位" />

## 前提条件 <span id="tpb2b333a88a" />

已获取阿里云账号或 RAM 用户的 AccessKey，并已为其授予调用本接口所需的 RAM 权限。建议将 AccessKey 配置为环境变量 `ALIBABA_CLOUD_ACCESS_KEY_ID` 和 `ALIBABA_CLOUD_ACCESS_KEY_SECRET`，避免明文写入代码。

## 接口 <span id="tpbc9a7695b8" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/tokenplan/subscription/seat-revocations</code></div>

  本接口是阿里云 OpenAPI，采用 AccessKey 签名（签名算法 `ACS3-HMAC-SHA256`），不支持 `Authorization: Bearer {API_KEY}` 方式。请求需携带公共请求头 `x-acs-action: BatchRevokeSeats`、`x-acs-version: 2026-02-10`、`x-acs-date`、`x-acs-content-sha256`、`x-acs-signature-nonce` 以及 `Authorization`。

  推荐使用阿里云 SDK 或 [OpenAPI Explorer](https://api.aliyun.com/api/ModelStudio/2026-02-10/BatchRevokeSeats) 发起调用，可免去自行计算签名。详细说明见[认证](/zh/model-studio/token-plan-api-authentication)。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求参数 <span id="tpa05bf997c0" />

      所有参数均通过 Query String 传递。数组类型参数 Items 的取值是一个 JSON 字符串，例如 `Items=[{"AccountId": "acc_123456789"}]`，实际发起请求时需对该取值做 URL 编码。

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Items</code><span className="rkb-api-type">Array\[Object]</span><span className="rkb-api-required">必填</span></div>

          回收项列表，不可为空
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Items\[].AccountId</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          当前绑定的成员 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Locale</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          多语言信息 zh-CN/en-US
        </div>
      </div>

      ## 返回参数 <span id="tp47f344869b" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Success</code><span className="rkb-api-type">boolean</span></div>

          是否成功
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Code</code><span className="rkb-api-type">string</span></div>

          错误码（成功时为空）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code style={{ color: "inherit" }}>Message</code><span className="rkb-api-type">string</span></div>

          错误信息（成功时为空）
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="tpf399c50eb7" />

      <CodeGroup>
        ```bash curl
        curl -X POST "https://modelstudio.cn-beijing.aliyuncs.com/tokenplan/subscription/seat-revocations?Items=%5B%7B%22AccountId%22%3A%22acc_123456789%22%7D%5D&Locale=zh-CN" \
            --header "x-acs-action: BatchRevokeSeats" \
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

        request = models.BatchRevokeSeatsRequest(
            items=[models.BatchRevokeSeatsRequestItems(account_id="acc_123456789")],
            locale="zh-CN",
        )
        response = client.batch_revoke_seats(request)
        print(response.body)
        ```

        ```java Java
        import java.util.Arrays;

        import com.aliyun.auth.credentials.Credential;
        import com.aliyun.auth.credentials.provider.StaticCredentialProvider;
        import com.aliyun.sdk.service.modelstudio20260210.AsyncClient;
        import com.aliyun.sdk.service.modelstudio20260210.DefaultAsyncClientBuilder;
        import com.aliyun.sdk.service.modelstudio20260210.models.BatchRevokeSeatsRequest;
        import com.aliyun.sdk.service.modelstudio20260210.models.BatchRevokeSeatsResponse;
        import com.aliyun.sdk.service.modelstudio20260210.models.BatchRevokeSeatsRequest.Items;

        public class BatchRevokeSeats {
            public static void main(String[] args) throws Exception {
                StaticCredentialProvider provider = StaticCredentialProvider.create(Credential.builder()
                    .accessKeyId(System.getenv("ALIBABA_CLOUD_ACCESS_KEY_ID"))
                    .accessKeySecret(System.getenv("ALIBABA_CLOUD_ACCESS_KEY_SECRET"))
                    .build());
                AsyncClient client = new DefaultAsyncClientBuilder()
                    .credentialsProvider(provider)
                    .region("cn-beijing")
                    .build();

                BatchRevokeSeatsRequest request = BatchRevokeSeatsRequest.builder()
                    .items(Arrays.asList(BatchRevokeSeatsRequest.Items.builder().accountId("acc_123456789").build()))
                    .locale("zh-CN")
                    .build();
                BatchRevokeSeatsResponse response = client.batchRevokeSeats(request).get();
                System.out.println(response.getBody());
                client.close();
            }
        }
        ```
      </CodeGroup>

      ## 返回示例 <span id="tp9e18149c2a" />

      ```json expandable
      {
        "Success": true
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="tp8da3c12901" />

如果调用失败，会返回错误信息。更多错误码及解决方法，请参见[Token Plan API 错误码](/zh/model-studio/token-plan-api-error-codes)。
