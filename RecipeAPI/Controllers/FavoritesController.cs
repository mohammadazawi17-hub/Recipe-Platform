using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeAPI.Data;
using RecipeAPI.DTOs;
using RecipeAPI.Models;
using System.Security.Claims;

namespace RecipeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FavoritesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FavoritesController(AppDbContext context)
        {
            _context = context;
        }

        // GET api/favorites
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetMyFavorites()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var favorites = await _context.Favorites
                .Include(f => f.Recipe)
                    .ThenInclude(r => r.User)
                .Include(f => f.Recipe)
                    .ThenInclude(r => r.Ratings)
                .Include(f => f.Recipe)
                    .ThenInclude(r => r.Ingredients)
                .Include(f => f.Recipe)
                    .ThenInclude(r => r.Steps)
                .Where(f => f.UserId == userId)
                .ToListAsync();

            return Ok(favorites.Select(f => new
            {
                favoriteId = f.Id,
                recipe = new RecipeResponseDTO
                {
                    Id = f.Recipe.Id,
                    Title = f.Recipe.Title,
                    Description = f.Recipe.Description,
                    Category = f.Recipe.Category,
                    CookTime = f.Recipe.CookTime,
                    Servings = f.Recipe.Servings,
                    ImageUrl = f.Recipe.ImageUrl,
                    CreatedAt = f.Recipe.CreatedAt,
                    AuthorName = f.Recipe.User?.Name ?? "Unknown",
                    AuthorId = f.Recipe.UserId,
                    AverageRating = f.Recipe.Ratings.Any()
                        ? f.Recipe.Ratings.Average(r => r.Stars) : 0,
                    RatingCount = f.Recipe.Ratings.Count,
                    Ingredients = f.Recipe.Ingredients.Select(i => new IngredientDTO
                    {
                        Name = i.Name,
                        Quantity = i.Quantity,
                        Unit = i.Unit
                    }).ToList(),
                    Steps = f.Recipe.Steps.OrderBy(s => s.StepNumber)
                        .Select(s => new StepDTO
                        {
                            StepNumber = s.StepNumber,
                            Description = s.Description
                        }).ToList()
                }
            }));
        }

        // POST api/favorites/recipe/5
        [HttpPost("recipe/{recipeId}")]
        [Authorize]
        public async Task<IActionResult> AddFavorite(int recipeId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Check recipe exists
            var recipe = await _context.Recipes.FindAsync(recipeId);
            if (recipe == null)
                return NotFound(new { message = "Recipe not found." });

            // Check already favorited
            var existing = await _context.Favorites
                .AnyAsync(f => f.RecipeId == recipeId && f.UserId == userId);
            if (existing)
                return BadRequest(new { message = "Recipe already in favorites." });

            var favorite = new Favorite
            {
                UserId = userId,
                RecipeId = recipeId
            };

            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Recipe added to favorites." });
        }

        // DELETE api/favorites/recipe/5
        [HttpDelete("recipe/{recipeId}")]
        [Authorize]
        public async Task<IActionResult> RemoveFavorite(int recipeId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.RecipeId == recipeId && f.UserId == userId);

            if (favorite == null)
                return NotFound(new { message = "Favorite not found." });

            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Recipe removed from favorites." });
        }
    }
}