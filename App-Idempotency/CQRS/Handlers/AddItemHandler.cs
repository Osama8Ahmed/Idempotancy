using App_Idempotency.Context;
using App_Idempotency.CQRS.Commands;
using App_Idempotency.Entitiy;
using MediatR;

namespace App_Idempotency.CQRS.Handlers
{
    public class AddItemHandler : IRequestHandler<AddNewItem, item>
    {
        private readonly Dbcontext _db;
        public AddItemHandler(Dbcontext db)
        {
            _db = db;
        }
        public async Task<item> Handle(AddNewItem request, CancellationToken cancellationToken)
        {
            await _db.AddAsync(request.item);
            await _db.SaveChangesAsync();
            return await Task.FromResult(request.item);
        }
    }
}
