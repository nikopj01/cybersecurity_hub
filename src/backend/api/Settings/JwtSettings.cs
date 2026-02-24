namespace CyberPortal.Api.Settings;

public sealed class JwtSettings
{
    public const string SectionName = "JwtSettings";

    public string Issuer { get; set; } = "CyberPortal";

    public string Audience { get; set; } = "CyberPortal.Client";

    public string SecretKey { get; set; } = "ChangeThisSecretForProduction";

    public int AccessTokenMinutes { get; set; } = 30;

    public int RefreshTokenDays { get; set; } = 7;

    public int RememberMeRefreshTokenDays { get; set; } = 30;
}
