using App_Idempotency.Entitiy;
using MediatR;

namespace App_Idempotency.Abstraction
{
    // to make the IdempotentCommand be generic && return type
    public abstract record IdempotentCommand<IRequest>(Guid Requrstid) : IRequest<IRequest>;
}
