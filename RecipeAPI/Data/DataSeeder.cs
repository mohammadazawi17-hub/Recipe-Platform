using RecipeAPI.Models;

namespace RecipeAPI.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            // Only seed if no admin exists
            if (!context.Users.Any(u => u.Role == "Admin"))
            {
                var admin = new User
                {
                    Name = "Admin",
                    Email = "admin@recipeplatform.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = "Admin",
                    CreatedAt = DateTime.UtcNow
                };

                context.Users.Add(admin);
                await context.SaveChangesAsync();

                Console.WriteLine("✅ Admin user seeded successfully.");
            }
            else
            {
                Console.WriteLine("ℹ️ Admin user already exists, skipping seed.");
            }
        }
    }
}