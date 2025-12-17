using App_Idempotency.Context;
using App_Idempotency.CQRS.Commands;
using App_Idempotency.Entitiy;
using MediatR;

namespace App_Idempotency.CQRS.Handlers
{
    public class CreateOrderHandler : IRequestHandler<CreateOrder, Order>
    {
        private readonly Dbcontext _db;
        public CreateOrderHandler(Dbcontext db)
        {
            _db = db;
        }
        public async Task<Order> Handle(CreateOrder request, CancellationToken cancellationToken)
        {
            var order = request.Order;
            await _db.Orders.AddAsync(order);
            await _db.SaveChangesAsync();
           return await Task.FromResult(order);

        }
    }
}
