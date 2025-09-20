using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TestCoreApp.Models;

namespace TestCoreApp.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>

    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
            
        }
        public DbSet<Item> Items { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                  new Category() { Id = 1, Name = "Other" },
                  new Category() { Id = 2, Name = "Computers" },
                  new Category() { Id = 3, Name = "Mobiles" },
                  new Category() { Id = 4, Name = "Electric machines" }
                );

            modelBuilder.Entity<IdentityRole>().HasData(
                //Id= Guid.NewGuid().ToString()
                  new IdentityRole() { Id = "5dda3eda-de62-4c7c-aa72-68da8a2f8a95", Name = "Admin" ,NormalizedName="admin",ConcurrencyStamp= "42387118-e6f2-450f-88cc-a080d4e54565" },
                  new IdentityRole() { Id = "46f0e5ac-329b-4fbe-8f8f-7f51cfb9e6b4", Name = "User", NormalizedName = "user", ConcurrencyStamp = "a46f3145-283c-4b67-90ae-de72c80c77c0" }
                );

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<TestCoreApp.Models.Employee>? Employee { get; set; }

    }
}
