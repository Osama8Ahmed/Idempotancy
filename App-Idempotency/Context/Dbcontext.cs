using App_Idempotency.Entitiy;
using Microsoft.EntityFrameworkCore;

namespace App_Idempotency.Context
{
    public class Dbcontext:DbContext
    {
        public Dbcontext(DbContextOptions<Dbcontext> options):base(options){}

        public DbSet<item> items { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<IdempotenetRequest> IdempotenetRequests { get; set; }
        
    }
}
