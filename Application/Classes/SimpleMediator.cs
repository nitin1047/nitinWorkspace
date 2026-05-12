using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public class SimpleMediator : IMediator
    {
        private readonly IServiceProvider _serviceProvider;

        public SimpleMediator(IServiceProvider serviceProvider)
            => _serviceProvider = serviceProvider;
        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken ct = default)
        {
            var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
            dynamic handler = _serviceProvider.GetService(handlerType)
                ?? throw new InvalidOperationException($"Handler not registered for {request.GetType().Name}");

            return handler.Handle((dynamic)request, ct);
        }

        //public class SimpleMediator : IMediator
        //{
        //    private readonly IServiceProvider _serviceProvider;

        //    public SimpleMediator(IServiceProvider serviceProvider)
        //        => _serviceProvider = serviceProvider;

        //    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken ct = default)
        //    {
        //        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
        //        dynamic handler = _serviceProvider.GetService(handlerType)
        //            ?? throw new InvalidOperationException($"Handler not registered for {request.GetType().Name}");

        //        return handler.Handle((dynamic)request, ct);
        //    }
        //}
    }
}
