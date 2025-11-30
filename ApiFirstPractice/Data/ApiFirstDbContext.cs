using ApiFirstPractice.Model.Domain;
using Microsoft.EntityFrameworkCore;

namespace ApiFirstPractice.Data
{
    public class ApiFirstDbContext : DbContext

    {
        public ApiFirstDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {

        }

        public DbSet<Difficulty> Difficultys { get; set; }

        public DbSet<Region> Regions { get; set; }

        public DbSet<Walk> Walks
        {
            get; set;
        }
    }
}
