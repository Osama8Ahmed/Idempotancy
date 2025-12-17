using App_Idempotency.Context;
using App_Idempotency.Entitiy;
using App_Idempotency.Interface;
using Microsoft.EntityFrameworkCore;

namespace App_Idempotency.Implements
{
    public class Repo<T> : IRepo<T> where T : common
    {
        private readonly Dbcontext _db;
        public Repo(Dbcontext db)
        {
            _db = db;
        }

        public async Task<T?> Create(T entity)
        {
           await _db.Set<T>().AddAsync(entity);
            return await _db.SaveChangesAsync() == 1 ? entity : null;
        }

        public async Task<T?> DeleteAsync(int id)
        {
            var entity = await _db.Set<T>().FindAsync(id);

            if (entity == null)
                return null;

            _db.Set<T>().Remove(entity);

            await _db.SaveChangesAsync();

            return entity;
        }

        public async Task<List<T?>> GetAllAsync()
        {
            var entities = await _db.Set<T>().ToListAsync();
            return entities==null ? null : entities;
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _db.Set<T>().FirstOrDefaultAsync(x =>x.Id == id);
        }

        public async Task<T?> UpdateAsync(T entity)
        {
            var existing = await _db.Set<T>().FindAsync(entity.Id);
            if (existing == null)
                return null;

            _db.Entry(existing).CurrentValues.SetValues(entity);
            await _db.SaveChangesAsync();

            return existing;
        }

    }
}
