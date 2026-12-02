using System.Text.Json.Serialization;

namespace PandaAuth.Shared;

/// <summary>Service-to-service application qualification and authorization decisions.</summary>
public static class PandaAuthApplicationQualificationApi
{
    public const string Prefix = "/internal/tenant-application-admin/v1/apps";
    public const string DecisionRoute = Prefix + "/{instanceKey}/decision";

    public static string Qualification(string instanceKey) => Prefix + "/" + Uri.EscapeDataString(instanceKey) + "/qualification";
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ApplicationQualificationDecisionRequest(string? Subject, Guid? QualificationId);

public sealed record ApplicationQualificationDecision(bool Allowed);
