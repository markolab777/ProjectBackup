using Microsoft.EntityFrameworkCore;
using SimpleExample.Models;

namespace SimpleExample.Data
{
    public class AnythingContext : DbContext
    {
        public AnythingContext(DbContextOptions<AnythingContext> options) : base(options)
        {
        }

        public DbSet<Anything> Anythings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Anything>().HasData(
                new Anything
                {
                    Id = 1,
                    String = "text",
                    Decimal = 2.4m,
                    Bool = true,
                    DateTime = new DateTime(2005, 11, 15)
                });
        }
    }
}