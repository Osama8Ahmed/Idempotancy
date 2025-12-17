using App_Idempotency.Entitiy;
using MediatR;

namespace App_Idempotency.CQRS.Queries
{
    public record GetItemById(int id) : IRequest<item>;
}
