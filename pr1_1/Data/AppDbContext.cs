using Microsoft.EntityFrameworkCore;
using pr1_1.Models;

namespace pr1_1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<EveningMovie> EveningMovies { get; set; }
    }
}