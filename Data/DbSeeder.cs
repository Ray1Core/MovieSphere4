using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MovieSphere.Models;

namespace MovieSphere.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();

            await context.Database.MigrateAsync();

            // Create roles
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole<int>(role));
            }

            // Create admin user (with profile image)
            var adminEmail = "admin@moviesphere.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "MovieSphere Admin",
                    CreatedAt = DateTime.UtcNow,
                    ProfileImagePath = "/uploads/profiles/profilemalepic2.jpg"  // ✅ ADDED HERE
                };
                var result = await userManager.CreateAsync(admin, "Admin123!");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }

            // Create demo user
            var userEmail = "user@moviesphere.com";
            if (await userManager.FindByEmailAsync(userEmail) == null)
            {
                var user = new ApplicationUser
                {
                    UserName = userEmail,
                    Email = userEmail,
                    FullName = "Demo User",
                    CreatedAt = DateTime.UtcNow
                };
                var result = await userManager.CreateAsync(user, "User123!");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(user, "User");
            }

            // Add sample genres if empty
            if (!context.Genres.Any())
            {
                context.Genres.AddRange(
                    new Genre { Name = "Action" },
                    new Genre { Name = "Drama" },
                    new Genre { Name = "Comedy" },
                    new Genre { Name = "Horror" },
                    new Genre { Name = "Sci-Fi" }
                );
                await context.SaveChangesAsync();
            }

            // Add sample movies if empty
            if (!context.Movies.Any())
            {
                context.Movies.AddRange(
                    new Movie
                    {
                        Title = "Inception",
                        Director = "Christopher Nolan",
                        ReleaseDate = new DateTime(2010, 7, 16),
                        Country = "USA",
                        DurationMinutes = 148,
                        Genre = "Sci-Fi",
                        Rating = 8.8,
                        Description = "A thief who steals corporate secrets through dream-sharing technology.",
                        IsPublished = true
                    },
                    new Movie
                    {
                        Title = "The Dark Knight",
                        Director = "Christopher Nolan",
                        ReleaseDate = new DateTime(2008, 7, 18),
                        Country = "USA",
                        DurationMinutes = 152,
                        Genre = "Action",
                        Rating = 9.0,
                        Description = "Batman faces the Joker, a criminal mastermind.",
                        IsPublished = true
                    }
                );
                await context.SaveChangesAsync();
            }

            // Sample article
            if (!context.Articles.Any())
            {
                context.Articles.Add(new Article
                {
                    Title = "Welcome to MovieSphere",
                    Content = "Your ultimate movie database with reviews, favorites, and community comments.",
                    ArticleType = "News",
                    Author = "MovieSphere Team",
                    IsPublished = true
                });
                await context.SaveChangesAsync();
            }
        }
    }
}