namespace GiftList.Application.Common.Abstractions.Services.Sms;

public interface ISmsSender
{
    Task SendAsync(string phone, string message, CancellationToken cancellationToken = default);
}