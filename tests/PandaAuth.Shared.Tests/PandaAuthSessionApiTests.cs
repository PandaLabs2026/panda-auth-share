using PandaAuth.Shared;
using Xunit;

namespace PandaAuth.Shared.Tests;

public sealed class PandaAuthSessionApiTests
{
    [Fact]
    public void OptionalDeviceDetailsContainOnlyCoarseCategoriesAndTimes()
    {
        var now = DateTimeOffset.UtcNow;
        var entry = new BrowserSessionEntry("selector", true, now.AddHours(2))
        {
            Details = new(now.AddMinutes(-1), now, SessionSystem.Android, SessionBrowser.Firefox)
        };
        var options = System.Text.Json.JsonSerializerOptions.Web;
        var json = System.Text.Json.JsonSerializer.SerializeToElement(entry, options);
        var details = json.GetProperty("details");
        Assert.Equal(["firstSignedInAt", "lastValidatedAt", "system", "browser"],
            details.EnumerateObject().Select(p => p.Name).ToArray());
        Assert.Equal("Android", details.GetProperty("system").GetString());
        Assert.Equal("Firefox", details.GetProperty("browser").GetString());
        Assert.Equal(entry, System.Text.Json.JsonSerializer.Deserialize<BrowserSessionEntry>(json.GetRawText(), options));
    }

    [Fact]
    public void Browser_directory_exposes_only_scoped_selection_and_expiry()
    {
        Assert.Equal("/session-state/v1/sso/list", PandaAuthSessionApi.SsoList);
        Assert.Equal("/session-state/v1/sso/revoke-others", PandaAuthSessionApi.SsoRevokeOthers);
        Assert.Equal("others", PandaAuthSessionApi.AllOtherSessions);
        var entry = new BrowserSessionEntry("selection", true, DateTimeOffset.UnixEpoch);
        var json = System.Text.Json.JsonSerializer.SerializeToElement(entry, System.Text.Json.JsonSerializerOptions.Web);
        Assert.Equal(["selector", "current", "expiresAt"], json.EnumerateObject().Select(p => p.Name).ToArray());
    }

    [Fact]
    public void Session_state_routes_and_scope_are_stable_contracts()
    {
        Assert.Equal("panda-session-api", PandaAuthSessionApi.Audience);
        Assert.Equal("session.revocation", PandaAuthSessionApi.Scope);
        Assert.Equal("admin-session-api", PandaAuthSessionApi.AdminClientId);
        Assert.Equal("me-session-api", PandaAuthSessionApi.MeClientId);
        Assert.Equal("public-me-session-api", PandaAuthSessionApi.PublicMeClientId);
        Assert.Equal(TimeSpan.FromHours(2), PandaAuthSessionApi.AdminAbsoluteLifetime);
        Assert.Equal(TimeSpan.FromHours(8), PandaAuthSessionApi.MeAbsoluteLifetime);
        Assert.Equal("/session-state/v1", PandaAuthSessionApi.Prefix);
        Assert.Equal("/session-state/v1/check", PandaAuthSessionApi.Check);
        Assert.Equal("/session-state/v1/revoke", PandaAuthSessionApi.Revoke);
    }

    [Fact]
    public void Session_state_requests_do_not_accept_client_supplied_expiration()
    {
        Assert.Equal(["SessionId"], typeof(SessionStateRevokeRequest)
            .GetProperties().Select(property => property.Name).ToArray());
    }
}
