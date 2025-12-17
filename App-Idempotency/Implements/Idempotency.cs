using App_Idempotency.Context;
using App_Idempotency.Interface;
using Microsoft.EntityFrameworkCore;

namespace App_Idempotency.Implements
{
    public class Idempotency : IIdempotency
    {
        private readonly Dbcontext _db;
        public Idempotency(Dbcontext db)
        {
            _db = db;
        }
        public async Task<bool> IsDuplicateRequestAsync(Guid requestId)
        {
            return await _db.IdempotenetRequests.AnyAsync(req => req.id == requestId);
        }

        public async Task StoreRequestAsync(Guid requestId, string reqName)
        {
            var idempotentRequest = new App_Idempotency.Entitiy.IdempotenetRequest
            {
                id = requestId,
                RequestName = reqName,
                CreateOn = DateTime.UtcNow
            };
            _db.IdempotenetRequests.Add(idempotentRequest);
            await _db.SaveChangesAsync();
        }
    }
}
