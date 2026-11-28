namespace GiftList.Domain.Common.Options;

public sealed class EmailOptions
{
    public const string SectionName = "Email";

    public string Host { get; init; } = string.Empty;
    public int Port { get; init; } = 587;
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public bool UseSsl { get; init; } = false;
    public string SenderEmail { get; init; } = "noreply@giftlist.ge";
    public string SenderName { get; init; } = "GiftList";
    public bool Disabled { get; init; } = false;
}