using Microsoft.EntityFrameworkCore;
using TrabajoFinalProgramacion3.Models;

namespace TrabajoFinalProgramacion3.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Models.Transaction> Transactions { get; set; }
    }
}
