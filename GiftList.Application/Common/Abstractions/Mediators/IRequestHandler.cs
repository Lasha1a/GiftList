using GiftList.Domain.Common.Models;

namespace GiftList.Application.Common.Abstractions.Mediators;

public interface IRequestHandler<in TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    ValueTask<Result<TResponse>> Handle(TRequest request, CancellationToken cancellationToken);
}