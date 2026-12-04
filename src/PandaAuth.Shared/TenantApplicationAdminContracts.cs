using System.Text.Json.Serialization;

namespace PandaAuth.Shared;

public sealed record TenantApplicationAdminApp(string InstanceKey, string DisplayName);

public sealed record TenantApplicationAdminState(bool Active, long Revision);

// Nullable fields distinguish an omitted JSON property from an explicit false or zero.
public sealed record TenantApplicationAdminChange(bool? Active, long? ExpectedRevision, Guid? OperationId)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Guid? ExpectedQualificationId { get; init; }
}
