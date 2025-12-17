using App_Idempotency.Context;
using App_Idempotency.CQRS.Queries;
using App_Idempotency.Entitiy;
using MediatR;

namespace App_Idempotency.CQRS.Handlers
{
    public class GetAllItemHandler : IRequestHandler<GetAllItems, List<item?>>
    {
        private readonly Dbcontext _db;
        public GetAllItemHandler(Dbcontext db)
        {
            _db = db;
        }
        public async Task<List<item?>> Handle(GetAllItems request, CancellationToken cancellationToken)
        { 
            return await Task.FromResult(_db.items.ToList<item?>());
        }
    }
}
