using Microsoft.EntityFrameworkCore;
using RepositoryPattern.API.Domain.Entities;

namespace RepositoryPattern.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
             
        }
        public DbSet<Author> Authors { get; set; } //ctrl +.  garera using repositoriesPattern.api.domain.entites bata li vanna parxa ani ball bujxa 

        public DbSet<Book> Books { get; set; }
    }
}
