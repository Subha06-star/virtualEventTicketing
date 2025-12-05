using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VirtualEventTicketingSystem.Models;

namespace VirtualEventTicketingSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Event> Events => Set<Event>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Purchase> Purchases => Set<Purchase>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var adminRole = new IdentityRole("Admin") { NormalizedName = "ADMIN" };
            var userRole = new IdentityRole("Customer") { NormalizedName = "CUSTOMER" };

            builder.Entity<IdentityRole>().HasData(adminRole, userRole);

            var adminUser = new IdentityUser
            {
                Id = "1",
                UserName = "admin@events.com",
                NormalizedUserName = "ADMIN@EVENTS.COM",
                Email = "admin@events.com",
                NormalizedEmail = "ADMIN@EVENTS.COM",
                EmailConfirmed = true
            };

            var hasher = new PasswordHasher<IdentityUser>();
            adminUser.PasswordHash = hasher.HashPassword(adminUser, "Admin123!");

            builder.Entity<IdentityUser>().HasData(adminUser);

            builder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string>
                {
                    RoleId = adminRole.Id,
                    UserId = adminUser.Id
                });
        }
    }
}
