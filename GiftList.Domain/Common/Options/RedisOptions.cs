namespace GiftList.Domain.Common.Options;

public class RedisOptions
{
    public string ConnectionString { get; set; } = null!;
    public int SessionTimeout { get; set; }
    public string Password { get; set; } = null!;
}
