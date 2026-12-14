using System.Text.Json;
using System.Text.Json.Serialization;
namespace PandaAuth.Shared;

/// <summary>
/// 管理后台数据 API 的端点契约：admin BFF ↔ IDP 的**内部通道**（BFF 直连 IDP
/// `Auth:IdpInternalBaseAddress`，不经公网与 Caddy）。鉴权为 Bearer Access Token
/// （OpenIddict Validation 方案）+ 专用 scope/audience/presenter + admin 角色；调用方与实现方共用本常量组，
/// 避免 URL 字面量两端漂移。路径刻意避开公网路由前缀（/connect、/account、/admin）。
/// </summary>
/// <remarks>
/// <para>
/// 路径构造对路由参数一律 <see cref="Uri.EscapeDataString"/>：参数来自 admin 侧路由解码，
/// 可含 ?、%、. 等保留字符，裸插值经 HttpClient 的 Uri 规范化可注入 query（? 拆串）或
/// 干扰路径段（.. 导航）。合法 id（无保留字符）转义后不变，契约行为对既有调用方幂等。
/// </para>
/// <para>
/// **调用方须知（防双重转义）**：传入值必须是**未转义的原始 id**——本契约负责统一转义，
/// 调用方不得先自行 EscapeDataString 再传入（%2F 会被二次转义成 %252F）。admin BFF 的
/// 路由值经 ASP.NET 路由**部分解码**（%3F 还原、%2F 保留转义），须先 UnescapeDataString
/// 还原为原始值再交给本契约（见 admin 仓 Program.cs 的 NormalizeRouteValue）。数值参数
///（claimId 等）无保留字符可能，不转义。
/// </para>
/// </remarks>
public static class PandaAuthAdminApi
{
    public const string Scope = "auth.admin";
    public const string Audience = "panda-auth-admin-api";
    public const string ClientId = "admin-web";

    public const string Prefix = "/admin-api";

    // ---- 用户管理 ----
    /// <summary>操作授权签发端点（AUTH-DELIVERY-002，Passkey 退役后的高风险操作门禁）。</summary>
    public const string MfaGrants = Prefix + "/mfa-grants";

    /// <summary>管理域会话探针：返回操作者 totpBound/mfaSatisfied（供 BFF 能力探针转发）。</summary>
    public const string Session = Prefix + "/session";

    public const string Users = Prefix + "/users";
    public const string UsersV2 = Prefix + "/v2/users";
    public const string UserV2Template = UsersV2 + "/{id}";
    public static string UserV2(string id) => $"{UsersV2}/{Uri.EscapeDataString(id)}";
    public const string UserDeactivateV2Template = UserV2Template + "/deactivate";
    public static string UserDeactivateV2(string id) => UserV2(id) + "/deactivate";
    public const string UserApplicationGrantsTemplate = UserV2Template + "/application-grants";
    public static string UserApplicationGrants(string id) => UserV2(id) + "/application-grants";
    public const string AccountAdminApplication = "account-admin";
    public const string PandaMadeAdminApplication = "pandamade-admin";
    public const string CloudConsoleApplication = "cloud-console";
    public const string IdentityAdminApplication = "identity-admin";
    private const string PlatformAccessSegment = "/platform-access";
    public const string UserPlatformAccessTemplate = Users + "/{id}" + PlatformAccessSegment;

    public const string TenantTotpPolicy = Prefix + "/tenant-totp-policy";

    public const string TenantApplicationAdminApps = Prefix + "/tenant-application-admin/apps";
    public const string TenantApplicationAdminAccountsTemplate = TenantApplicationAdminApps + "/{instanceKey}/accounts";
    public const string TenantApplicationAdminAccountsV2Template = TenantApplicationAdminAccountsTemplate + "-v2";
    public static string TenantApplicationAdminAccountsV2(string instanceKey)
        => TenantApplicationAdminAccounts(instanceKey) + "-v2";

    public const string TenantApplicationAdminOperationsTemplate = TenantApplicationAdminApps + "/{instanceKey}/operations";
    public const string TenantApplicationAdminAccountTemplate = TenantApplicationAdminAccountsTemplate + "/{subject}";

    public static string TenantApplicationAdminAccounts(string instanceKey)
        => $"{TenantApplicationAdminApps}/{EscapeApplicationAdminSegment(instanceKey)}/accounts";

    public static string TenantApplicationAdminOperations(string instanceKey)
        => $"{TenantApplicationAdminApps}/{EscapeApplicationAdminSegment(instanceKey)}/operations";

    public static string TenantApplicationAdminAccount(string instanceKey, string subject)
        => $"{TenantApplicationAdminAccounts(instanceKey)}/{EscapeApplicationAdminSegment(subject)}";

    private static string EscapeApplicationAdminSegment(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        if (value is "." or "..")
            throw new ArgumentException("A route segment cannot be a dot segment.", nameof(value));

        return Uri.EscapeDataString(value);
    }

    public const string Roles = Prefix + "/roles";

    public static string User(string id) => $"{Users}/{Uri.EscapeDataString(id)}";

    public static string UserStatus(string id) => $"{Users}/{Uri.EscapeDataString(id)}/status";

    public static string UserResetPassword(string id) => $"{Users}/{Uri.EscapeDataString(id)}/reset-password";

    public static string UserPlatformAccess(string id) => User(id) + PlatformAccessSegment;

    public static string UserRoles(string id) => $"{Users}/{Uri.EscapeDataString(id)}/roles";

    public static string UserUnlock(string id) => $"{Users}/{Uri.EscapeDataString(id)}/unlock";

    // 独立踢下线（仅吊销 OIDC 令牌，不动账号状态/凭据/安全戳）：契约正本见元仓 ADR 2026-10-11。
    public static string UserRevokeTokens(string id) => $"{Users}/{Uri.EscapeDataString(id)}/revoke-tokens";

    // 在线会话只读视图（Valid refresh_token 投影，Payload/ReferenceId 不出服务端）：
    // 契约正本见元仓 ADR 2026-10-11（admin-user-sessions-and-sorting）。
    public static string UserSessions(string id) => $"{Users}/{Uri.EscapeDataString(id)}/sessions";

    public static string UserEmailRecovery(string id) => $"{Users}/{Uri.EscapeDataString(id)}/email-recovery";

    public static string UserProfile(string id) => $"{Users}/{Uri.EscapeDataString(id)}/profile";

    public static string UserResetTwoFactor(string id) => $"{Users}/{Uri.EscapeDataString(id)}/reset-2fa";

    public static string UserDeactivate(string id) => $"{Users}/{Uri.EscapeDataString(id)}/deactivate";

    // ---- Claims 管理 ----
    public const string Claims = Prefix + "/claims";

    public static string UserClaims(string userId) => $"{Claims}/users/{Uri.EscapeDataString(userId)}";

    public static string UserClaim(string userId, long claimId) => $"{UserClaims(userId)}/{claimId}";

    public static string RoleClaims(string roleId) => $"{Claims}/roles/{Uri.EscapeDataString(roleId)}";

    public static string RoleClaim(string roleId, long claimId) => $"{RoleClaims(roleId)}/{claimId}";

    // ---- 客户端管理 ----
    public const string Clients = Prefix + "/clients";

    public const string ClientOptions = Clients + "/options";

    public static string Client(string clientId) => $"{Clients}/{Uri.EscapeDataString(clientId)}";

    public static string ClientRedirectUris(string clientId) => $"{Clients}/{Uri.EscapeDataString(clientId)}/redirect-uris";

    public static string ClientPermissions(string clientId) => $"{Clients}/{Uri.EscapeDataString(clientId)}/permissions";

    public static string ClientRotateSecret(string clientId) => $"{Clients}/{Uri.EscapeDataString(clientId)}/rotate-secret";

    // ---- 审计查询（只读） ----
    public const string AuditLogins = Prefix + "/audit/logins";

    public const string AuditAdmin = Prefix + "/audit/admin";

    // ---- 通知中心（管理审计流派生，读侧 + 每管理员已读游标） ----
    public const string Notifications = Prefix + "/notifications";

    public const string NotificationsCursor = Prefix + "/notifications/cursor";
}
/// <summary>
/// 管理操作审计动作名。只审计**变更**（冻结/重置/改白名单/改权限/轮换密钥），不审计读——
/// 读操作的量级会把审计表变成访问日志。命名「域.动作」，新增动作时同步 admin 展示映射。
/// </summary>
public static class AdminAuditAction
{
    public const string UserCreate = "user.create";

    public const string UserFreeze = "user.freeze";

    public const string UserUnfreeze = "user.unfreeze";

    public const string UserResetPassword = "user.reset_password";

    public const string UserUpdateRoles = "user.update_roles";

    public const string UserSetPlatformAccess = "user.set_platform_access";

    public const string UserUnlock = "user.unlock";

    public const string UserRevokeTokens = "user.revoke_tokens";

    public const string UserUpdateProfile = "user.update_profile";

    public const string UserEmailRecoveryRequested = "user.email_recovery_requested";

    public const string UserResetTwoFactor = "user.reset_2fa";

    public const string UserDeactivate = "user.deactivate";

    public const string ClientUpdateUris = "client.update_uris";

    public const string ClientUpdatePermissions = "client.update_permissions";

    public const string ClientRotateSecret = "client.rotate_secret";

    public const string UserAddClaim = "user.add_claim";

    public const string UserRemoveClaim = "user.remove_claim";

    public const string RoleAddClaim = "role.add_claim";

    public const string RoleRemoveClaim = "role.remove_claim";
}

// ---------- DTO（server 序列化、admin 反序列化共用；字段即契约） ----------
// 序列化走 ASP.NET Core 默认 camelCase JSON；时间统一 DateTimeOffset（ISO 8601）。

public sealed record AdminPageResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize);

public sealed record AdminUserSummary(
    string Id,
    string UserName,
    string? Email,
    string? Nickname,
    UserStatus Status,
    DateTimeOffset CreatedAt)
{
    public string? DisplayName { get; init; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AdminApplicationChange(
    [property: JsonRequired] string ApplicationKey,
    [property: JsonRequired] bool Enabled,
    [property: JsonRequired] long ExpectedVersion);

// Unexpired, unrevoked shared sign-ins recorded by the issuer. Null when tracking is disabled.
public sealed record AdminUserSecuritySummary(
    bool TotpBound, int? ActiveSsoSessions, string? LatestEvent, DateTimeOffset? LatestEventAt);

public sealed record AdminUserSummaryV2(
    string Id, string? Email, string? DisplayName, UserStatus Status, DateTimeOffset CreatedAt)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public AdminUserSecuritySummary? Security { get; init; }
    // Null denotes an older issuer. An empty list means no explicit assignments.
    public IReadOnlyList<string>? Applications { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, long>? EditableGrantVersions { get; init; }
    public IReadOnlyList<string>? IdentityRoles { get; init; }
    public bool? EmailConfirmed { get; init; }
}

public sealed record AdminUserDetailV2(
    string Id, string? Email, bool EmailConfirmed, string? DisplayName, UserStatus Status,
    IReadOnlyList<string> Roles, DateTimeOffset? LockoutEnd, int AccessFailedCount, bool TwoFactorEnabled,
    RegisterChannel RegisterChannel, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AdminCreateUserV2Request(string Email, string? DisplayName);

public sealed record AdminCreateUserV2Response(string Id, string Email);

public sealed record AdminRoleSummary(string Id, string Name);

public sealed record AdminUserDetail(
    string Id,
    string UserName,
    string? Email,
    bool EmailConfirmed,
    string? Nickname,
    UserStatus Status,
    IReadOnlyList<string> Roles,
    DateTimeOffset? LockoutEnd,
    int AccessFailedCount,
    bool TwoFactorEnabled,
    RegisterChannel RegisterChannel,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    public string? DisplayName => Nickname;
}

/// <summary>冻结 / 解冻请求。只允许 Active 与 Frozen 互转（Deleted 不经此端点）。 </summary>
public sealed record AdminUserStatusRequest(UserStatus Status);

/// <summary>
/// 在线会话条目（只读视图）：Valid 状态 refresh_token 令牌的投影。
/// 刻意不含 Payload/ReferenceId——令牌句柄与密文不出服务端（元仓 ADR 2026-10-11）。
/// </summary>
public sealed record AdminUserSession(
    string Id,
    string? ClientId,
    string Type,
    DateTimeOffset? CreationDate,
    DateTimeOffset? ExpirationDate);

/// <summary>重置密码请求；NewPassword 缺省时由服务端生成合规随机密码（明文仅返回一次）。 </summary>
public sealed record AdminResetPasswordRequest(string? NewPassword);

public sealed record AdminResetPasswordResponse(string Password);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AdminEmailRecoveryRequest(string NewEmail);

/// <summary>
/// 管理端建号请求。Password 空/缺省时服务端生成合规随机密码；GrantAdminRole 创建后立即授予 admin 角色。
/// </summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AdminCreateUserRequest : AdminDisplayNameRequest
{
    [JsonConstructor]
    public AdminCreateUserRequest() { }

    public AdminCreateUserRequest(string UserName, string? Email, string? Nickname, string? Password, bool GrantAdminRole)
    {
        this.UserName = UserName;
        this.Email = Email;
        if (Nickname is not null) this.Nickname = Nickname;
        this.Password = Password;
        this.GrantAdminRole = GrantAdminRole;
    }

    public string UserName { get; init; } = "";
    public string? Email { get; init; }
    public string? Password { get; init; }
    public bool GrantAdminRole { get; init; }
    public bool ActivateByEmail { get; init; }
}

/// <summary>建号响应；Password 仅在服务端生成时返回一次，管理员指定密码时不回传明文。</summary>
public sealed record AdminCreateUserResponse(string Id, string UserName, string? Email, string? Password);

/// <summary>角色变更请求：全量替换语义——Roles 即目标用户的完整角色集合。</summary>
public sealed record AdminUserRolesRequest(IReadOnlyList<string> Roles);

/// <summary>部分更新。未出现的字段保留原值，显式 null 清空。</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AdminUserProfileRequest : AdminDisplayNameRequest
{
    private JsonElement email;

    [JsonConstructor]
    public AdminUserProfileRequest() { }

    public AdminUserProfileRequest(string? Email, string? Nickname)
    {
        this.Email = Email;
        if (Nickname is not null) this.Nickname = Nickname;
    }

    [JsonIgnore]
    public string? Email
    {
        get => HasEmail ? email.GetString() : null;
        init => email = JsonSerializer.SerializeToElement(value);
    }

    [JsonPropertyName("email")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public JsonElement EmailJson
    {
        get => email;
        init => email = ReadText(value);
    }

    [JsonIgnore]
    public bool HasEmail => email.ValueKind != JsonValueKind.Undefined;
}

public abstract record AdminDisplayNameRequest
{
    private JsonElement displayName;
    private JsonElement nickname;

    [JsonIgnore]
    public string? DisplayName
    {
        get => HasDisplayName ? displayName.GetString() : null;
        init => displayName = JsonSerializer.SerializeToElement(value);
    }

    [JsonIgnore]
    public string? Nickname
    {
        get => HasNickname ? nickname.GetString() : null;
        init => nickname = JsonSerializer.SerializeToElement(value);
    }

    [JsonPropertyName("displayName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public JsonElement DisplayNameJson
    {
        get => displayName;
        init => displayName = ReadText(value);
    }

    [JsonPropertyName("nickname")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public JsonElement NicknameJson
    {
        get => nickname;
        init => nickname = ReadText(value);
    }

    [JsonIgnore]
    public bool HasDisplayName => displayName.ValueKind != JsonValueKind.Undefined;

    [JsonIgnore]
    public bool HasNickname => nickname.ValueKind != JsonValueKind.Undefined;

    protected static JsonElement ReadText(JsonElement value)
        => value.ValueKind is JsonValueKind.String or JsonValueKind.Null
            ? value
            : throw new JsonException("Profile fields must be strings or null.");
}

/// <summary>注销请求。确认值须逐字匹配目标账号 ID 或旧版客户端使用的用户名。</summary>
public sealed record AdminDeactivateRequest(string? ConfirmUserName = null)
{
    public string? ConfirmUserId { get; init; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AdminDeactivateV2Request(string ConfirmUserId);

/// <summary>自定义 Claims 请求：仅允许服务端校验通过的 panda:* 命名空间和明确 scope。</summary>
public sealed record AdminClaimRequest(string ClaimType, string ClaimValue, string Scope);

public sealed record AdminUserClaimEntry(long Id, string UserId, string ClaimType, string ClaimValue, string Scope);

public sealed record AdminRoleClaimEntry(long Id, string RoleId, string ClaimType, string ClaimValue, string Scope);

public sealed record AdminClientSummary(
    string ClientId,
    string? DisplayName,
    string ClientType,
    string ConsentType,
    // 默认 false 保持旧调用点/旧服务端源码兼容；新服务端显式派生 FirstPartyClients.All。
    bool IsFirstParty = false);

public sealed record AdminClientDetail(
    string ClientId,
    string? DisplayName,
    string ClientType,
    string ConsentType,
    IReadOnlyList<string> RedirectUris,
    IReadOnlyList<string> PostLogoutRedirectUris,
    IReadOnlyList<string> Permissions,
    IReadOnlyList<string> Requirements,
    bool IsFirstParty = false);

public sealed record AdminRedirectUrisRequest(
    IReadOnlyList<string> RedirectUris,
    IReadOnlyList<string> PostLogoutRedirectUris);

public sealed record AdminPermissionsRequest(IReadOnlyList<string> Permissions);

public sealed record AdminRotateSecretResponse(string ClientId, string ClientSecret);

public sealed record AdminLoginLogEntry(
    long Id,
    string? UserId,
    string UserName,
    string? ClientId,
    string? IpAddress,
    string? UserAgent,
    bool Succeeded,
    string? FailureReason,
    DateTimeOffset CreatedAt);

public sealed record AdminAuditLogEntry(
    long Id,
    string ActorUserId,
    string? ActorUserName,
    string Action,
    string? TargetType,
    string? TargetId,
    string? Detail,
    string? IpAddress,
    DateTimeOffset CreatedAt);

/// <summary>
/// 通知中心条目：管理审计流的派生读视图（一期仅审计流，动作语义同 <see cref="AdminAuditAction"/>）。
/// 字段与 AdminAuditLogEntry 对齐——通知是审计的呈现形态，不是第二份存储。
/// </summary>
public sealed record AdminNotificationEntry(
    long Id,
    string ActorUserId,
    string? ActorUserName,
    string Action,
    string? TargetType,
    string? TargetId,
    string? Detail,
    string? IpAddress,
    DateTimeOffset CreatedAt);

/// <summary>每管理员已读水位：LastAuditId 及以下的审计条目视为已读。</summary>
public sealed record AdminSeenCursor(long LastAuditId);

/// <summary>游标写入请求：单调不回退（服务端校验只进不退）。</summary>
public sealed record AdminSeenCursorRequest(long LastAuditId);

/// <summary>权限目录：服务端 allowlist 的单一事实源，UI 复选组由它驱动（group 为展示分组）。 </summary>
public sealed record AdminClientOptions(IReadOnlyList<AdminOptionGroup> PermissionGroups);

public sealed record AdminOptionGroup(string Group, IReadOnlyList<string> Options);

public sealed record AdminTenantTotpPolicy(bool Available, bool Required, long Revision);

public sealed record AdminTenantTotpPolicyRequest(bool? Required, long Revision);
