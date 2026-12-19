> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 概览

> Token Plan API 的接口范围、服务地址、响应格式和调用入口。

<meta property="og:title" content="概览" />

Token Plan API 用于管理 Token Plan 团队版的组织、成员、席位、邀请、API Key 和订阅用量。

## 接口范围

席位购买与变配接口属于 BssOpenApi（版本 `2023-09-30`），其余接口属于 ModelStudio（版本 `2026-02-10`）。两类接口的服务地址和签名算法见[认证](/zh/model-studio/token-plan-api-authentication)，错误响应格式见[错误码](/zh/model-studio/token-plan-api-error-codes)。

## 服务地址

| 接口               | Endpoint                                                  |
| ---------------- | --------------------------------------------------------- |
| 席位购买与变配          | `https://business.aliyuncs.com/`                          |
| 其他 Token Plan 接口 | `https://modelstudio.cn-beijing.aliyuncs.com/tokenplan/*` |

下单前可通过 `QueryProductList` 获取商品参数，通过 `DescribePricingModule` 和 `GetSubscriptionPrice`（版本 `2017-12-14`）查询定价。如果 `QueryProductList` 未返回席位商品，可使用 Token Plan 团队版控制台或订单中显示的商品参数。调用成功后生成订单，可通过 `GetOrders`（版本 `2023-09-30`）查询订单状态。

<Note>
  席位购买与变配接口的示例中，`ClientToken` 仅用于演示。实际调用时需为每次请求生成唯一值。
</Note>

## 安装 SDK

Token Plan API 的两类接口使用不同的 SDK，安装命令如下：

<CodeGroup>
  ```bash Python
  # ModelStudio
  pip install -U alibabacloud_modelstudio20260210

  # BssOpenApi
  pip install -U alibabacloud_bssopenapi20230930
  ```

  ```xml Java (Maven)
  <!-- ModelStudio -->
  <dependency>
      <groupId>com.aliyun</groupId>
      <artifactId>alibabacloud-modelstudio20260210</artifactId>
      <version>the-latest-version</version>
  </dependency>

  <!-- BssOpenApi -->
  <dependency>
      <groupId>com.aliyun</groupId>
      <artifactId>aliyun-java-sdk-core</artifactId>
      <version>the-latest-version</version>
  </dependency>
  ```
</CodeGroup>

将 `the-latest-version` 替换为最新版本号，版本号见 [Maven Central](https://central.sonatype.com/namespace/com.aliyun)。BssOpenApi 的 Java 示例使用 `aliyun-java-sdk-core` 的 `CommonRequest`。其他语言和详细安装步骤见[阿里云 SDK 开发参考](https://help.aliyun.com/zh/sdk/developer-reference/)。

## 响应格式

- 成功响应返回 `Success=true` 和 `Data`。
- 业务失败返回 HTTP 200 和 `Success=false`、`Code`、`Message`。
- 网关、鉴权、参数或资源校验失败返回 4xx/5xx，响应格式见[错误码](/zh/model-studio/token-plan-api-error-codes)。
- ModelStudio 的 `RequestId` 在响应头 `x-acs-request-id` 中返回；BssOpenApi 的 `RequestId` 在响应体中返回。

## 接口分组

- [组织与账号](/zh/model-studio/token-plan-api-organization)：查询账号详情、获取和修改组织信息。
- [成员管理](/zh/model-studio/token-plan-api-member)：添加、查询、修改和移除成员，统计成员席位。
- [席位管理](/zh/model-studio/token-plan-api-seat)：分配和回收席位，查询订阅席位明细。
- [席位购买与变配](/zh/model-studio/token-plan-api-seat-purchase)：创建、新增、升级、退订和续费席位。
- [邀请管理](/zh/model-studio/token-plan-api-invite)：创建和撤销邀请链接，管理邀请配置。
- [API Key 管理](/zh/model-studio/token-plan-api-key)：创建和轮换团队版 API Key。
- [订阅与用量](/zh/model-studio/token-plan-api-subscription)：查询订阅统计和共享包明细。
