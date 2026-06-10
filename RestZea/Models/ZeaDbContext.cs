using Microsoft.EntityFrameworkCore;

namespace RestZea.Models
{
    public class ZeaDbContext : DbContext
    {
        //constructor that takes DbContextOptions and passes it to the base DbContext constructor to database
        public ZeaDbContext(DbContextOptions<ZeaDbContext> options) : base(options)
        {
        }
        //DbSet property (built-in) represents a table in the database and allows CRUD operations on that table.
        public DbSet<ZeaProduct> Products { get; set; }
    }

}