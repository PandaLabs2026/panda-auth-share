namespace PandaAuth.Shared;

/// <summary>Dedicated human authorization channel for delegated application administrators.</summary>
public static class PandaAuthApplicationDelegationApi
{
    public const string ClientId = "application-authorization-web";
    public const string Audience = "panda-auth-application-authorization-api";
    public const string Scope = "auth.application-authorization";
    public const string BrowserArea = "app-access";
    public const string Prefix = "/application-authorization-api";
    public const string Session = Prefix + "/session";
    public const string Account = Prefix + "/account";
    public const string RoleGrants = Prefix + "/role-grants";
    public const string MfaGrants = Prefix + "/mfa-grants";
}

public sealed record ApplicationDelegationRole(string RoleKey, string DisplayName);

public sealed record ApplicationDelegationSession(string ApplicationKey, string DisplayName, string AdminUrl, string Status,
    IReadOnlyList<ApplicationDelegationRole> Roles);

public sealed record ApplicationDelegationAccount(string Subject, string UserName, bool Eligible, IReadOnlyList<string> RoleKeys);
