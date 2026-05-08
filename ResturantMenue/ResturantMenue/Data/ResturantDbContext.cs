using Microsoft.EntityFrameworkCore;
using ResturantMenue.Models;
namespace ResturantMenue.Data
{
    public class ResturantDbContext:DbContext
    {
        public ResturantDbContext(DbContextOptions<ResturantDbContext> options):base(options) { }
        

        public DbSet<Category> Categories { get; set; }
        public DbSet<Food> Foods { get; set; } 

    }
}
