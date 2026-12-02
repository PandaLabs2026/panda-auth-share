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
    public const string RoleDefinitions = Prefix + "/role-definitions";
    public const string CreateRoleOperation = "application-delegation.create-role";
    public const string EditRoleOperation = "application-delegation.edit-role";
    public const string RoleGrantOperation = "application-delegation.role-grant";
    public const string RoleGrants = Prefix + "/role-grants";
    public const string MfaGrants = Prefix + "/mfa-grants";
}

public sealed record ApplicationDelegationRole(string RoleKey, string DisplayName);

public sealed record ApplicationDelegationSession(string ApplicationKey, string DisplayName, string AdminUrl, string Status,
    IReadOnlyList<ApplicationDelegationRole> Roles)
{
    public IReadOnlyList<ApplicationDelegationRoleDefinition>? OrdinaryRoles { get; init; }
}

public sealed record ApplicationDelegationAccount(string Subject, string UserName, bool Eligible, IReadOnlyList<string> RoleKeys);

public sealed record ApplicationDelegationRoleDefinition(string RoleKey, string DisplayName, string? Description, bool ResourcesConfigured);

public sealed record ApplicationDelegationRoleDefinitionRequest(string? ApplicationKey, string? RoleKey, string? DisplayName, string? Description);
