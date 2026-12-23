using System.Text.Json.Serialization;

namespace PandaAuth.Shared;

/// <summary>
/// Internal session revocation API used by first-party server-side applications.
/// The audience and narrow scope are granted only to dedicated Admin and Me clients.
/// </summary>
public static class PandaAuthSessionApi
{
    public const string Audience = "panda-session-api";
    public const string Scope = "session.revocation";
    public const string AdminClientId = "admin-session-api";
    public const string MeClientId = "me-session-api";
    public const string PublicMeClientId = "public-me-session-api";
    public static readonly TimeSpan AdminAbsoluteLifetime = TimeSpan.FromHours(2);
    public static readonly TimeSpan MeAbsoluteLifetime = TimeSpan.FromHours(8);
    public const string Prefix = "/session-state/v1";
    public const string Check = Prefix + "/check";
    public const string Revoke = Prefix + "/revoke";
    public const string SsoList = Prefix + "/sso/list";
    public const string SsoRevokeOthers = Prefix + "/sso/revoke-others";
    public const string AllOtherSessions = "others";
    public const string SsoCheck = Prefix + "/sso/check";
    public const string SsoRevoke = Prefix + "/sso/revoke";
    // Storage partition, never an OAuth client identity. Legacy client partitions remain isolated.
    // Gates only new shared revocations. Readers must remain active during recovery.
    public const string SharedLogoutEnabled = "Auth:SessionState:SharedLogoutEnabled";
    public const string SsoPartition = "sso-session";
    public static readonly TimeSpan SsoRevocationLifetime = TimeSpan.FromDays(30);
}

public sealed record SessionStateCheckRequest(string SessionId);

public sealed record SessionStateCheckResponse(bool Revoked);

public sealed record SessionStateRevokeRequest(string SessionId);

public sealed record BrowserSessionListRequest(string Subject, string SessionId);
public sealed record BrowserSessionRevokeRequest(string Subject, string SessionId, string Target);
public sealed record BrowserSessionEntry(string Selector, bool Current, DateTimeOffset ExpiresAt)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BrowserSessionDetails? Details { get; init; }
}

// Display only. No raw agent, address, location, version string or device identifier.
public sealed record BrowserSessionDetails(
    DateTimeOffset FirstSignedInAt, DateTimeOffset LastValidatedAt,
    SessionSystem? System, SessionBrowser? Browser);

[JsonConverter(typeof(JsonStringEnumConverter<SessionSystem>))]
public enum SessionSystem { Windows, MacOS, Linux, Android, IOS, ChromeOS }

[JsonConverter(typeof(JsonStringEnumConverter<SessionBrowser>))]
public enum SessionBrowser { Edge, Chrome, Firefox, Safari, Opera }
