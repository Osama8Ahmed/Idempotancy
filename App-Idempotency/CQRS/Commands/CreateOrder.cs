using App_Idempotency.Abstraction;
using App_Idempotency.Entitiy;
using MediatR;

namespace App_Idempotency.CQRS.Commands
{
    public record CreateOrder(Guid GuidReq,Order Order): IdempotentCommand<Order>(GuidReq);
}
