using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeAPI.Data;
using RecipeAPI.DTOs;
using System.Security.Claims;

namespace RecipeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        // GET api/users/me
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetMyProfile()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var user = await _context.Users
                .Include(u => u.Recipes)
                .Include(u => u.Favorites)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return NotFound(new { message = "User not found." });

            return Ok(new UserProfileDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                CreatedAt = user.CreatedAt,
                RecipeCount = user.Recipes.Count,
                FavoriteCount = user.Favorites.Count
            });
        }

        // GET api/users/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _context.Users
                .Include(u => u.Recipes)
                .Include(u => u.Favorites)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound(new { message = "User not found." });

            return Ok(new UserProfileDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                CreatedAt = user.CreatedAt,
                RecipeCount = user.Recipes.Count,
                FavoriteCount = user.Favorites.Count
            });
        }

        // GET api/users/5/recipes
        [HttpGet("{id}/recipes")]
        public async Task<IActionResult> GetUserRecipes(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "User not found." });

            var recipes = await _context.Recipes
                .Include(r => r.User)
                .Include(r => r.Ingredients)
                .Include(r => r.Steps)
                .Include(r => r.Ratings)
                .Where(r => r.UserId == id)
                .ToListAsync();

            return Ok(recipes.Select(r => new RecipeResponseDTO
            {
                Id = r.Id,
                Title = r.Title,
                Description = r.Description,
                Category = r.Category,
                CookTime = r.CookTime,
                Servings = r.Servings,
                ImageUrl = r.ImageUrl,
                CreatedAt = r.CreatedAt,
                AuthorName = r.User?.Name ?? "Unknown",
                AuthorId = r.UserId,
                AverageRating = r.Ratings.Any() ? r.Ratings.Average(rt => rt.Stars) : 0,
                RatingCount = r.Ratings.Count,
                Ingredients = r.Ingredients.Select(i => new IngredientDTO
                {
                    Name = i.Name,
                    Quantity = i.Quantity,
                    Unit = i.Unit
                }).ToList(),
                Steps = r.Steps.OrderBy(s => s.StepNumber).Select(s => new StepDTO
                {
                    StepNumber = s.StepNumber,
                    Description = s.Description
                }).ToList()
            }));
        }

        // PUT api/users/me
        [HttpPut("me")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile(UpdateProfileDTO dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound(new { message = "User not found." });

            // Update name
            user.Name = dto.Name;

            // Update password if provided
            if (!string.IsNullOrEmpty(dto.NewPassword))
            {
                if (string.IsNullOrEmpty(dto.CurrentPassword))
                    return BadRequest(new { message = "Current password is required." });

                if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
                    return BadRequest(new { message = "Current password is incorrect." });

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Profile updated successfully." });
        }

        // ── Admin endpoints ──────────────────────────────────────────

        // GET api/users (Admin only)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users
                .Include(u => u.Recipes)
                .Include(u => u.Favorites)
                .ToListAsync();

            return Ok(users.Select(u => new UserProfileDTO
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Role = u.Role,
                CreatedAt = u.CreatedAt,
                RecipeCount = u.Recipes.Count,
                FavoriteCount = u.Favorites.Count
            }));
        }

        // DELETE api/users/5 (Admin only)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "User not found." });

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User deleted successfully." });
        }

        // PUT api/users/5/role (Admin only)
        [HttpPut("{id}/role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateUserRole(int id, [FromBody] string role)
        {
            if (role != "User" && role != "Admin")
                return BadRequest(new { message = "Role must be 'User' or 'Admin'." });

            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "User not found." });

            user.Role = role;
            await _context.SaveChangesAsync();

            return Ok(new { message = $"User role updated to {role}." });
        }
    }
}