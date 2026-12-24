using System.Text.Json.Serialization;

namespace PandaAuth.Shared;

public static class HostedOperationProofApi
{
    public const string Issue = PandaAuthProfileApi.HostedSecurityMfa + "/operation-proof";
    public const string Redeem = PandaAuthProfileApi.Self + "/hosted-operation-proof";
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record HostedOperationContext([property: JsonRequired] string State, [property: JsonRequired] string Intent)
{
    public bool IsValid() => State is { Length: 43 } &&
        State.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_') &&
        Intent is { Length: 64 } && Intent.All(c => char.IsAsciiDigit(c) || c is >= 'a' and <= 'f');
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record HostedOperationRedemption(
    [property: JsonRequired] HostedOperationContext Operation,
    [property: JsonRequired] Guid ProofId);

public sealed record HostedOperationGrant(Guid ProofId);
public sealed record HostedOperationVerification(long VerifiedAt);
