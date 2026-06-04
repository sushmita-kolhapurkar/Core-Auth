using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using mvc1.Models;

namespace mvc1
{
    public class UserDbContext : IdentityDbContext
    {
        public UserDbContext(DbContextOptions<UserDbContext> options) : base(options)
        {
        }
        //public DbSet<RegisterViewModel> ApplicationUsers { get; set; }
        //public DbSet<LoginViewModel> LoginViewModel { get; set; }
    }
}
