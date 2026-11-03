namespace GiftList.Domain.Common.Options;

/// <summary>
/// Tamari's ML recommendation service. Set per environment via config / env vars
/// (MlService__BaseUrl, MlService__ApiKey) — the key never goes into source.
/// </summary>
public sealed class MlServiceOptions
{
    public const string SectionName = "MlService";

    public string BaseUrl { get; init; } = string.Empty;
    public string ApiKey { get; init; } = string.Empty;

    /// <summary>Per attempt. Recommendation calls take 2-20 s on the ML side.</summary>
    public int TimeoutSeconds { get; init; } = 30;
}
