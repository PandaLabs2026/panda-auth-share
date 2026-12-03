using System.Text.Json;
using PandaAuth.Shared;
using Xunit;

namespace PandaAuth.Shared.Tests;

public sealed class TenantApplicationAdminContractTests
{
    [Fact]
    public void Account_path_keeps_the_application_and_account_in_separate_segments()
    {
        Assert.Equal("/admin-api/tenant-application-admin/apps/t0000-oasis/accounts/acct%2F1%3Fx%3D1",
            PandaAuthAdminApi.TenantApplicationAdminAccount("t0000-oasis", "acct/1?x=1"));
    }

    [Theory]
    [InlineData(".", "account")]
    [InlineData("app", "..")]
    public void Account_path_rejects_uri_dot_segments(string instanceKey, string subject)
    {
        Assert.Throws<ArgumentException>(() => PandaAuthAdminApi.TenantApplicationAdminAccount(instanceKey, subject));
    }

    [Fact]
    public void Missing_mutation_fields_remain_distinguishable_from_an_explicit_revoke()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var missing = JsonSerializer.Deserialize<TenantApplicationAdminChange>("{}", options);
        var revoke = JsonSerializer.Deserialize<TenantApplicationAdminChange>(
            """{"active":false,"expectedRevision":0,"operationId":"ef0157d8-755b-4f58-a73b-78f69ea3cbd5"}""", options);

        Assert.NotNull(missing);
        Assert.Null(missing.Active);
        Assert.Null(missing.ExpectedRevision);
        Assert.Null(missing.OperationId);
        Assert.NotNull(revoke);
        Assert.Equal(false, revoke.Active);
        Assert.Equal(0, revoke.ExpectedRevision);
        Assert.Equal(Guid.Parse("ef0157d8-755b-4f58-a73b-78f69ea3cbd5"), revoke.OperationId);
    }

    [Fact]
    public void Qualification_bound_import_round_trips_without_changing_ordinary_requests()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var import = JsonSerializer.Deserialize<TenantApplicationAdminChange>(
            """{"active":true,"expectedRevision":0,"operationId":"ef0157d8-755b-4f58-a73b-78f69ea3cbd5","expectedQualificationId":"7e957519-eaf1-4f05-b04d-fd5bf553bc05"}""",
            options);
        var wire = JsonSerializer.SerializeToElement(import, options);
        Assert.Equal("7e957519-eaf1-4f05-b04d-fd5bf553bc05", wire.GetProperty("expectedQualificationId").GetString());
        var ordinary = JsonSerializer.SerializeToElement(new TenantApplicationAdminChange(false, 1, Guid.NewGuid()), options);
        Assert.False(ordinary.TryGetProperty("expectedQualificationId", out _));
    }
}
