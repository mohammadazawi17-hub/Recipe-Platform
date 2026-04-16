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
    public class RatingsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RatingsController(AppDbContext context)
        {
            _context = context;
        }

        // GET api/ratings/recipe/5
        [HttpGet("recipe/{recipeId}")]
        public async Task<IActionResult> GetByRecipe(int recipeId)
        {
            var ratings = await _context.Ratings
                .Include(r => r.User)
                .Where(r => r.RecipeId == recipeId)
                .ToListAsync();

            return Ok(ratings.Select(r => new RatingResponseDTO
            {
                Id = r.Id,
                Stars = r.Stars,
                Comment = r.Comment,
                UserName = r.User.Name,
                UserId = r.UserId,
                RecipeId = r.RecipeId,
                CreatedAt = r.CreatedAt
            }));
        }

        // POST api/ratings/recipe/5
        [HttpPost("recipe/{recipeId}")]
        [Authorize]
        public async Task<IActionResult> Create(int recipeId, CreateRatingDTO dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Check recipe exists
            var recipe = await _context.Recipes.FindAsync(recipeId);
            if (recipe == null)
                return NotFound(new { message = "Recipe not found." });

            // Prevent rating your own recipe
            if (recipe.UserId == userId)
                return BadRequest(new { message = "You cannot rate your own recipe." });

            // Prevent duplicate ratings
            var existing = await _context.Ratings
                .AnyAsync(r => r.RecipeId == recipeId && r.UserId == userId);
            if (existing)
                return BadRequest(new { message = "You have already rated this recipe." });

            // Validate stars
            if (dto.Stars < 1 || dto.Stars > 5)
                return BadRequest(new { message = "Stars must be between 1 and 5." });

            var rating = new Rating
            {
                Stars = dto.Stars,
                Comment = dto.Comment,
                UserId = userId,
                RecipeId = recipeId
            };

            _context.Ratings.Add(rating);
            await _context.SaveChangesAsync();

            await _context.Entry(rating).Reference(r => r.User).LoadAsync();

            return Ok(new RatingResponseDTO
            {
                Id = rating.Id,
                Stars = rating.Stars,
                Comment = rating.Comment,
                UserName = rating.User.Name,
                UserId = rating.UserId,
                RecipeId = rating.RecipeId,
                CreatedAt = rating.CreatedAt
            });
        }

        // DELETE api/ratings/5
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            var rating = await _context.Ratings.FindAsync(id);

            if (rating == null)
                return NotFound(new { message = "Rating not found." });

            if (rating.UserId != userId && userRole != "Admin")
                return Forbid();

            _context.Ratings.Remove(rating);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Rating deleted successfully." });
        }
    }
}