using App_Idempotency.Abstraction;
using App_Idempotency.Interface;
using MediatR;

namespace App_Idempotency.Behavior
{
    internal sealed class IdempotenetPiplineBehavior<Req, Res> : IPipelineBehavior<Req, Res> where Req : IdempotentCommand<Res>
    {
        private readonly IIdempotency _idempotencyHandler;
        public IdempotenetPiplineBehavior(IIdempotency idempotencyHandler)
        {
            _idempotencyHandler = idempotencyHandler;
        }

        public async Task<Res> Handle(Req request, CancellationToken cancellationToken, RequestHandlerDelegate<Res> next)
        {
            if (_idempotencyHandler.IsDuplicateRequestAsync(request.Requrstid).Result)
            {
                return default;  // this return null or default response for duplicate requests we send order (ref) return null
            }

            await _idempotencyHandler.StoreRequestAsync(request.Requrstid,typeof(Req).Name);
            var response = await next(); //go to the next pipeline or handler
            return response;

        }
    }
}
/*
 this is not ASP.NET Middleware but MediatR Pipeline Behavior
 then add this bahvior to mediarot configure
 */