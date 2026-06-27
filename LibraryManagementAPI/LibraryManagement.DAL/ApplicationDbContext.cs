using LibraryManagementAPI.Entity.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementAPI.DAL
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }          
        
        public DbSet<User> Users { get; set; }

        public DbSet<Students> Students { get; set; }

        public DbSet<Books> Books { get; set; }

    }
}
