namespace GiftList.Domain.Common.Options;

public class ProductionUrl
{
    public string Path { get; set; } = string.Empty;
    public string FrontPath { get; set; } = "http://localhost:3001/auth/callback";
}