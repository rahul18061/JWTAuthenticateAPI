using Microsoft.EntityFrameworkCore;
namespace JWTAuthenticateAPI.Models
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

        public DbSet<AllClass.User> Users => Set<AllClass.User>();
    }
}




