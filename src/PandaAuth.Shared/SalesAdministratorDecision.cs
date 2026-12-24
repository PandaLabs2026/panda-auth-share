using System.Text.Json.Serialization;

namespace PandaAuth.Shared;

public static class SalesAdministratorDecisionApi
{
    public const string HostedProof = PandaAuthProfileApi.HostedSecurityMfa + "/sales-administrator-decision";
    public const string Redeem = PandaAuthProfileApi.Self + "/sales-administrator-decision-proof";
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SalesAdministratorDecision(
    [property: JsonRequired] Guid OrganizationId,
    [property: JsonRequired] Guid OperationId,
    [property: JsonRequired] bool Accept,
    [property: JsonRequired] string State)
{
    public bool IsValid() => OrganizationId != Guid.Empty && OperationId != Guid.Empty &&
        State is { Length: 43 } && State.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SalesAdministratorDecisionRedemption(
    [property: JsonRequired] SalesAdministratorDecision Decision,
    [property: JsonRequired] Guid ProofId);

public sealed record SalesAdministratorDecisionProof(Guid ProofId);
public sealed record SalesAdministratorDecisionVerification(long VerifiedAt);
