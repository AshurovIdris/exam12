using LibrarySystem.API.Helpers;
using LibrarySystem.API.Models;

namespace LibrarySystem.API.Data
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.EnsureCreated();

            if (!context.Users.Any())
            {
                var admin = new User
                {
                    FullName = "System Administrator",
                    Email = "admin@library.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = UserRoles.Admin,
                    IsActive = true,
                    IsEmailVerified = true,
                    CreatedAt = DateTime.UtcNow
                };

                context.Users.Add(admin);
                context.SaveChanges();
            }

            if (!context.Categories.Any())
            {
                var categories = new List<Category>
                {
                    new Category { Name = "Fiction", Description = "Fictional literature and novels" },
                    new Category { Name = "Science", Description = "Science and technology books" },
                    new Category { Name = "History", Description = "Historical books and biographies" },
                    new Category { Name = "Technology", Description = "Programming, IT and engineering books" },
                    new Category { Name = "Children", Description = "Books for children" }
                };

                context.Categories.AddRange(categories);
                context.SaveChanges();
            }
        }
    }
}
