using System.Text.Json;
using Xunit;

namespace PandaAuth.Shared.Tests;

public sealed class DirectorySecurityContractTests
{
    [Fact]
    public void MissingSecurityDoesNotImplyAnUnenrolledAccount()
    {
        var user = new AdminUserSummaryV2("user", null, null, UserStatus.Active, DateTimeOffset.UnixEpoch);
        var legacy = JsonSerializer.SerializeToElement(user, JsonSerializerOptions.Web);
        Assert.False(legacy.TryGetProperty("security", out _));
        Assert.Null(legacy.Deserialize<AdminUserSummaryV2>(JsonSerializerOptions.Web)!.Security);

        var available = user with { Security = new(false, 0, null, null) };
        var current = JsonSerializer.SerializeToElement(available, JsonSerializerOptions.Web);
        Assert.Equal(available, current.Deserialize<AdminUserSummaryV2>(JsonSerializerOptions.Web));
        Assert.Equal(4, current.GetProperty("security").EnumerateObject().Count());
    }
}
