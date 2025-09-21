using Microsoft.EntityFrameworkCore;
using soft98Asp.Model;

namespace soft98Asp.Data
{
    public class SoftDbContext : DbContext
    {

      public SoftDbContext(DbContextOptions options) : base(options)
        {
        }  

        public DbSet<Post> Posts { get; set; }

    }
}
