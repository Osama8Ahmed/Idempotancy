using App_Idempotency.Entitiy;
using MediatR;

namespace App_Idempotency.CQRS.Commands
{
    public record AddNewItem(item item):IRequest<item>;
}
