using Microsoft.EntityFrameworkCore;

namespace WebApplication1.context
{
    public class adddbcontext :DbContext
    {
        public adddbcontext(DbContextOptions<adddbcontext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Address> addresses { get; set; }
    }
}
