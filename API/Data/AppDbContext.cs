using API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace API.Data
{
    public class AppDbContext
        : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
    {
        public DbSet<NotificationSettings> NotificationSettings { get; set; }
        public DbSet<BadPostureWarning> BadPostureWarnings { get; set; }
        public DbSet<UserBadPostureWarning> UserBadPostureWarnings { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}