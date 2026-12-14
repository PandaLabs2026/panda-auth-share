using System.Text.Json;
using Xunit;

namespace PandaAuth.Shared.Tests;

public sealed class ApplicationGrantContractTests
{
    [Theory]
    [InlineData("""{"applicationKey":"account-admin","expectedVersion":0}""")]
    [InlineData("""{"applicationKey":"identity-admin","enabled":true}""")]
    [InlineData("""{"enabled":false,"expectedVersion":2}""")]
    [InlineData("""{"applicationKey":"account-admin","enabled":true,"expectedVersion":0,"actor":"other"}""")]
    public void MissingAndUnexpectedFieldsCannotImplicitlyChangeAccess(string input) =>
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<AdminApplicationChange>(input, JsonSerializerOptions.Web));

    [Theory]
    [InlineData(PandaAuthAdminApi.IdentityAdminApplication)]
    [InlineData(PandaAuthAdminApi.AccountAdminApplication)]
    [InlineData(PandaAuthAdminApi.CloudConsoleApplication)]
    [InlineData(PandaAuthAdminApi.PandaMadeAdminApplication)]
    public void ExplicitRevocationCarriesTheExpectedVersion(string application)
    {
        var change = new AdminApplicationChange(application, false, 3);
        var json = JsonSerializer.Serialize(change, JsonSerializerOptions.Web);
        Assert.Equal(change, JsonSerializer.Deserialize<AdminApplicationChange>(json, JsonSerializerOptions.Web));
    }
}
