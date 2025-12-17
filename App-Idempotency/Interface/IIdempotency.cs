namespace App_Idempotency.Interface
{
    public interface IIdempotency
    {
        public Task<bool> IsDuplicateRequestAsync(Guid requestId);
        public Task StoreRequestAsync(Guid requestId,string reqName);
    }
}
