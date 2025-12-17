using App_Idempotency.Entitiy;

namespace App_Idempotency.Interface
{
    public interface IRepo<T> where T : class
    {
        public Task<List<T?>> GetAllAsync();
        public Task<T?> GetByIdAsync(int id);
        public Task<T?> Create(T entity);
        public Task<T?> UpdateAsync(T entity);
        
    }
}
