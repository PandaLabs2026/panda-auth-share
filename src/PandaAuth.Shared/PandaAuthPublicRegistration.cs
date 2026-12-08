namespace PandaAuth.Shared;

/// <summary>Wire names for the opt-in public-account registration authorization flow.</summary>
public static class PandaAuthPublicRegistration
{
    public const string IntentParameter = "panda_register";
    public const string IntentValue = "1";
    public const string ResultClaim = "public_registration_id";
}
