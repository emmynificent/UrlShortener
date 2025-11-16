using Microsoft.EntityFrameworkCore;
using urlshort.Models;

namespace urlshort.urlDbContext
{
    public class shortDbContext: DbContext
    {

        public shortDbContext(DbContextOptions<shortDbContext> options) : base(options)
        {

        }
        public DbSet<UrlManagement> Urls { get; set; }

    }
}
