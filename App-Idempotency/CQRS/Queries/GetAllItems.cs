using App_Idempotency.Entitiy;
using MediatR;

namespace App_Idempotency.CQRS.Queries
{
    public record GetAllItems:IRequest<List<item?>>;

}
