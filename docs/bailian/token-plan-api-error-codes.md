> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 错误码

> Token Plan API 的错误码与处理方法。

<meta property="og:title" content="错误码" />

<Table style={{ tableLayout: "fixed" }}>
  <colgroup>
    <col style={{ width: "10%" }} />

    <col style={{ width: "28%" }} />

    <col style={{ width: "36%" }} />

    <col style={{ width: "26%" }} />
  </colgroup>

  <thead><tr><th>错误码</th><th>Code</th><th>说明</th><th>处理建议</th></tr></thead>

  <tbody>
    <tr><td>400</td><td><code>MissingPeriod</code></td><td><code>CreateCreditSeat</code> 缺少 <code>Period</code>。</td><td>补充 <code>Period</code>，取值至少为 1。</td></tr>
    <tr><td>400</td><td><code>MissingSeats</code></td><td><code>AddCreditSeats</code> 缺少 <code>Seats</code>。</td><td>补充 <code>Seats</code>，取值至少为 1。</td></tr>
    <tr><td>400</td><td><code>MissingParameter</code></td><td>缺少必填参数。</td><td>按对应接口文档补齐必填参数；席位购买与变配接口包括 <code>ProductCode</code>、<code>ProductType</code>、<code>SubscriptionType</code>、<code>ClientToken</code> 等。</td></tr>
    <tr><td>400</td><td><code>InvalidParameter</code></td><td>参数取值或格式不合法。</td><td>检查参数类型、取值和数组格式，例如 <code>SubscriptionConfigs.1.Seats</code>、<code>Configs.1.Code</code>。</td></tr>
    <tr><td>—</td><td><code>NotAuthorized</code></td><td>RAM 用户没有调用权限，或调用者 UID 与资源归属不匹配；响应中的 <code>AccessDeniedDetail</code> 提供调用者信息。</td><td>为 RAM 用户授予对应权限，并确认调用者 UID 与资源归属一致。</td></tr>
    <tr><td>400</td><td><code>NotApplicable</code></td><td>调用站点与 API 域名所属地域不匹配。</td><td>席位购买与变配接口使用 <code>business.aliyuncs.com</code>。</td></tr>
    <tr><td>403</td><td><code>UnsupportedHTTPMethod</code></td><td>BSS 席位购买与变配接口使用了不支持的 HTTP 方法。</td><td>席位购买与变配接口使用 POST。ModelStudio 接口用错方法返回 <code>InvalidAction.Mismatch</code> 或 <code>InvalidAction.NotFound</code>。</td></tr>
    <tr><td>404</td><td><code>InvalidAction.NotFound</code></td><td>Action 或版本不存在。</td><td>检查 <code>Action</code> 和 <code>Version</code>；席位接口版本为 <code>2023-09-30</code>，其他接口版本为 <code>2026-02-10</code>。</td></tr>
    <tr><td>404</td><td><code>InvalidAccessKeyId.NotFound</code></td><td>AccessKey 不存在。</td><td>检查 AccessKey ID 是否正确、是否已禁用或删除。</td></tr>
    <tr><td>400</td><td><code>SignatureDoesNotMatch</code></td><td>请求签名不匹配。</td><td>使用 SDK 生成签名，检查签名算法、参数排序和编码。</td></tr>
    <tr><td>500</td><td><code>InternalError</code></td><td>服务端处理异常。</td><td>记录 <code>RequestId</code> 后重试；持续失败时提交工单。</td></tr>
    <tr><td>200</td><td><code>ORG-1003</code></td><td>系统预置角色不存在。</td><td>检查 <code>RoleCode</code> 或 <code>NewRoleCode</code>，使用接口支持的预置角色。</td></tr>
    <tr><td>200</td><td><code>COMMON-1004</code></td><td>参数取值无效，例如 <code>OrgRoleCode</code> 取值非法、<code>SsoSource</code> 或 <code>AccountName</code> 为空。</td><td>检查参数取值，按对应接口文档传入合法值。</td></tr>
    <tr><td>200</td><td><code>INVITE-1003</code></td><td>邀请角色不允许。</td><td>检查 <code>DefaultRoleId</code>。</td></tr>
    <tr><td>200</td><td><code>RESOURCE-1004</code></td><td>分页参数非法。</td><td><code>PageNo</code>、<code>PageNum</code> 和 <code>PageSize</code> 需要大于 0。</td></tr>
    <tr><td>200</td><td><code>ASSIGN\_SEAT\_004</code></td><td>没有指定规格的可用席位。</td><td>先购买或释放对应规格的席位后重试。</td></tr>
    <tr><td>200</td><td><code>ASSIGN\_SEAT\_005</code></td><td>成员没有可回收的席位。</td><td>确认成员已分配席位。</td></tr>
    <tr><td>400</td><td><code>MissingSsoSource</code></td><td>创建邀请链接缺少 <code>SsoSource</code>。</td><td>传入 <code>SAML</code> 或 <code>DINGTALK</code>。</td></tr>
    <tr><td>400</td><td><code>MissingAccountName</code></td><td><code>AddOrganizationMember</code> 缺少 <code>AccountName</code>。</td><td>补充 <code>AccountName</code>。</td></tr>
    <tr><td>400</td><td><code>MissingOrgRoleCode</code></td><td><code>AddOrganizationMember</code> 缺少 <code>OrgRoleCode</code>。</td><td>补充 <code>OrgRoleCode</code>。</td></tr>
    <tr><td>400</td><td><code>MissingNewRoleCode</code></td><td><code>UpdateOrganizationMember</code> 缺少 <code>NewRoleCode</code>。</td><td>补充 <code>NewRoleCode</code>。</td></tr>
    <tr><td>400</td><td><code>MissingSeatType</code></td><td><code>BatchAssignSeats</code> 缺少 <code>SeatType</code>。</td><td>补充 <code>SeatType</code>。</td></tr>
    <tr><td>400</td><td><code>MissingAccountId</code></td><td><code>CreateTokenPlanKey</code> 缺少 <code>AccountId</code>。</td><td>补充 <code>AccountId</code>。</td></tr>
    <tr><td>400</td><td><code>MissingApiKeyId</code></td><td><code>RotateTokenPlanKey</code> 缺少 <code>ApiKeyId</code>。</td><td>补充 <code>ApiKeyId</code>。</td></tr>
    <tr><td>400</td><td><code>InvalidAction.Mismatch</code></td><td>请求方法与 Action 不匹配。</td><td>使用接口文档指定的 HTTP 方法。</td></tr>
    <tr><td>200</td><td><code>COMMON-1005</code></td><td>批量分配或回收席位时成员不存在等系统异常。</td><td>检查 <code>AccountIds</code> 或 <code>Items</code> 中的成员 ID，稍后重试。</td></tr>
    <tr><td>200</td><td><code>APIKEY-1005</code></td><td>账号不属于当前工作空间。</td><td>使用当前工作空间内的账号 ID。</td></tr>
    <tr><td>200</td><td><code>APIKEY-1002</code></td><td>API Key 不存在。</td><td>检查 <code>ApiKeyId</code>。</td></tr>
    <tr><td>200</td><td><code>INVITE-1010</code></td><td>席位分配策略无效。</td><td>使用 <code>HIGH\_TO\_LOW</code>、<code>LOW\_TO\_HIGH</code> 或 <code>NONE</code>。</td></tr>
    <tr><td>200</td><td><code>INVITE-1012</code></td><td>邀请链接过期档位无效。</td><td>使用 <code>DAYS\_7</code>、<code>DAYS\_30</code>、<code>MONTHS\_6</code> 或 <code>YEAR\_1</code>。</td></tr>
  </tbody>
</Table>
