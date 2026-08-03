using GiftList.Domain.Common.Models;

namespace GiftList.Application.Common.Abstractions.Mediators;

public delegate ValueTask<Result<TResponse>> RequestHandlerDelegate<TResponse>();
