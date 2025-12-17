using App_Idempotency.Context;
using App_Idempotency.CQRS.Queries;
using App_Idempotency.Entitiy;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace App_Idempotency.CQRS.Handlers
{
    public class GetItemByIdHandler : IRequestHandler<GetItemById, item>
    {
        private readonly Dbcontext _db;
        public GetItemByIdHandler(Dbcontext db)
        {
            _db = db;
        }

        public async Task<item> Handle(GetItemById request, CancellationToken cancellationToken)
        {
            var item = await _db.items.FirstOrDefaultAsync(i => i.Id == request.id);
            return await Task.FromResult(item);
        }
    }
}
