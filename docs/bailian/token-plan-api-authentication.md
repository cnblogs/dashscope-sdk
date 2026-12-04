> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 认证

> Token Plan API 的 AccessKey 认证、签名方式和 RAM 权限。

<meta property="og:title" content="认证" />

Token Plan API 使用阿里云 AccessKey 认证，不支持 `Authorization: Bearer {API_KEY}`。席位购买与变配接口和其他 Token Plan 接口使用不同的签名方式，调用前需按接口所属类型完成配置。

## 获取 AccessKey <span id="tpauthak" />

1. 登录阿里云控制台，进入 AccessKey 管理页面，创建或查看 AccessKey。
2. 建议将 AccessKey 配置为环境变量 `ALIBABA_CLOUD_ACCESS_KEY_ID` 和 `ALIBABA_CLOUD_ACCESS_KEY_SECRET`，避免明文写入代码。
3. 为 RAM 用户授予对应接口的权限。

<Warning>
  AccessKey 代表其所属的阿里云账号或 RAM 用户，泄露可能导致对应身份的权限被滥用。请妥善保管，不要分享或提交到代码仓库。
</Warning>

## ModelStudio 接口认证 <span id="tpauthmodelstudio" />

其他 Token Plan 接口属于 ModelStudio（版本 `2026-02-10`），采用 `ACS3-HMAC-SHA256` 签名。请求需携带以下公共请求头：

- `x-acs-action`：接口名称，例如 `GetOrganization`。
- `x-acs-version`：固定为 `2026-02-10`。
- `x-acs-date`：UTC 时间。
- `x-acs-content-sha256`：请求体的 SHA256 摘要。
- `x-acs-signature-nonce`：随机数。
- `Authorization`：签名结果，格式为 `ACS3-HMAC-SHA256 Credential=...,SignedHeaders=...,Signature=...`。

推荐使用阿里云 SDK 或 OpenAPI Explorer 发起调用，SDK 会自动生成公共请求头并计算签名。

- `https://modelstudio.cn-beijing.aliyuncs.com/tokenplan/*`

## BssOpenApi 接口认证 <span id="tpauthbss" />

席位购买与变配接口属于 BssOpenApi（版本 `2023-09-30`），采用 RPC 签名（`HMAC-SHA1`）。全部参数通过表单或 Query String 传递。推荐使用阿里云 SDK 的 `CommonRequest`，SDK 会自动生成公共参数并计算签名。

- `https://business.aliyuncs.com/`

## RAM 权限 <span id="tpauthram" />

- 席位购买与变配：为 RAM 用户授予对应的 BssOpenApi 席位权限，例如 `bssapi:CreateCreditSeat`、`bssapi:AddCreditSeats`、`bssapi:UpgradeCreditSeat`、`bssapi:ReduceCreditSeats`、`bssapi:RenewCreditSeat`。
- 其他 Token Plan 接口：按接口文档为 RAM 用户授予 ModelStudio Token Plan 权限；阿里云主账号可直接调用。

<Tip>
  配置完成后，从[概览](/zh/model-studio/token-plan-api-overview)选择接口，或查看[错误码](/zh/model-studio/token-plan-api-error-codes)。
</Tip>
