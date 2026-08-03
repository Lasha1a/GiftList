using System.Collections.Concurrent;
using GiftList.Domain.Common.Models;
using Microsoft.Extensions.DependencyInjection;

namespace GiftList.Application.Common.Abstractions.Mediators.Implementation;

public sealed class Mediator(IServiceProvider _serviceProvider) : IMediator
{
    private static readonly ConcurrentDictionary<Type, object> _wrappers = new();

    public ValueTask<Result<TResponse>> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        var wrapper = (RequestHandlerWrapper<TResponse>)_wrappers.GetOrAdd(
            request.GetType(),
            static requestType => Activator.CreateInstance(
                typeof(RequestHandlerWrapper<,>).MakeGenericType(requestType, typeof(TResponse)))!);

        return wrapper.Handle(request, _serviceProvider, cancellationToken);
    }

    private abstract class RequestHandlerWrapper<TResponse>
    {
        public abstract ValueTask<Result<TResponse>> Handle(
            IRequest<TResponse> request,
            IServiceProvider serviceProvider,
            CancellationToken cancellationToken);
    }

    private sealed class RequestHandlerWrapper<TRequest, TResponse> : RequestHandlerWrapper<TResponse>
        where TRequest : IRequest<TResponse>
    {
        public override ValueTask<Result<TResponse>> Handle(
            IRequest<TResponse> request,
            IServiceProvider serviceProvider,
            CancellationToken cancellationToken)
        {
            var handler = serviceProvider.GetRequiredService<IRequestHandler<TRequest, TResponse>>();

            RequestHandlerDelegate<TResponse> next = () => handler.Handle((TRequest)request, cancellationToken);

            // The first registered behavior becomes the outermost in the chain.
            var behaviors = serviceProvider
                .GetServices<IPipelineBehavior<TRequest, TResponse>>()
                .ToArray();

            for (var i = behaviors.Length - 1; i >= 0; i--)
            {
                var behavior = behaviors[i];
                var current = next;
                next = () => behavior.Handle((TRequest)request, current, cancellationToken);
            }

            return next();
        }
    }
}