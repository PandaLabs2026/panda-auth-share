using System.Text.Json.Serialization;

namespace PandaAuth.Shared;

public sealed record TenantApplicationAdminApp(string InstanceKey, string DisplayName)
{
    public bool WritesEnabled { get; init; }
}

public sealed record TenantApplicationAdministrator(string Subject, string UserName, long Revision);

public sealed record TenantApplicationAdministratorV2(string Subject, string? DisplayName, long Revision);

public sealed record TenantApplicationAdminAuditEntry(
    string Subject, string ActorSubject, bool Active, long Revision, DateTimeOffset OccurredAt);

public sealed record TenantApplicationAdminState(bool Active, long Revision);

// Nullable fields distinguish an omitted JSON property from an explicit false or zero.
public sealed record TenantApplicationAdminChange(bool? Active, long? ExpectedRevision, Guid? OperationId)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Guid? ExpectedQualificationId { get; init; }
}
