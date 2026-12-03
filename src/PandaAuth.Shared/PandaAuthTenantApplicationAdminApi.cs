namespace PandaAuth.Shared;

public static class PandaAuthTenantApplicationAdminApi
{
    public const string DecisionTemplate = "/internal/tenant-application-admin/v1/apps/{instanceKey}/decision";
    public const string DecisionAudience = "tenant-application-admin-decision-api";
    public const string DecisionScope = "oasis.admin.decision.read";
}

[System.Text.Json.Serialization.JsonUnmappedMemberHandling(System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow)]
public sealed record TenantApplicationAdminDecisionRequest(string Subject, Guid QualificationId);
