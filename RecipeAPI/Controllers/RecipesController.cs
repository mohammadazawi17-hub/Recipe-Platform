using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeAPI.Data;
using RecipeAPI.DTOs;
using RecipeAPI.Models;
using System.Security.Claims;
using System.Threading;

namespace RecipeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecipesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RecipesController(AppDbContext context)
        {
            _context = context;
        }

        // GET api/recipes
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? category,
            [FromQuery] string? search,
            [FromQuery] int? maxCookTime)
        {
            var query = _context.Recipes
                .Include(r => r.User)
                .Include(r => r.Ingredients)
                .Include(r => r.Steps)
                .Include(r => r.Ratings)
                .AsQueryable();

            if (!string.IsNullOrEmpty(category))
                query = query.Where(r => r.Category == category);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(r => r.Title.Contains(search) ||
                                         r.Description.Contains(search));

            if (maxCookTime.HasValue)
                query = query.Where(r => r.CookTime <= maxCookTime.Value);

            var recipes = await query.ToListAsync();

            return Ok(recipes.Select(r => MapToResponse(r)));
        }

        // GET api/recipes/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var recipe = await _context.Recipes
                .Include(r => r.User)
                .Include(r => r.Ingredients)
                .Include(r => r.Steps)
                .Include(r => r.Ratings)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null)
                return NotFound(new { message = "Recipe not found." });

            return Ok(MapToResponse(recipe));
        }

        // POST api/recipes
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(CreateRecipeDTO dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var recipe = new Recipe
            {
                Title = dto.Title,
                Description = dto.Description,
                Category = dto.Category,
                CookTime = dto.CookTime,
                Servings = dto.Servings,
                ImageUrl = dto.ImageUrl,
                UserId = userId,
                Ingredients = dto.Ingredients.Select(i => new Ingredient
                {
                    Name = i.Name,
                    Quantity = i.Quantity,
                    Unit = i.Unit
                }).ToList(),
                Steps = dto.Steps.Select(s => new Step
                {
                    StepNumber = s.StepNumber,
                    Description = s.Description
                }).ToList()
            };

            _context.Recipes.Add(recipe);
            await _context.SaveChangesAsync();

            // Reload with user info
            await _context.Entry(recipe).Reference(r => r.User).LoadAsync();

            return CreatedAtAction(nameof(GetById), new { id = recipe.Id }, MapToResponse(recipe));
        }

        // PUT api/recipes/5
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, UpdateRecipeDTO dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var recipe = await _context.Recipes
                .Include(r => r.Ingredients)
                .Include(r => r.Steps)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null)
                return NotFound(new { message = "Recipe not found." });

            if (recipe.UserId != userId)
                return Forbid();

            // Update fields
            recipe.Title = dto.Title;
            recipe.Description = dto.Description;
            recipe.Category = dto.Category;
            recipe.CookTime = dto.CookTime;
            recipe.Servings = dto.Servings;
            recipe.ImageUrl = dto.ImageUrl;

            // Replace ingredients and steps
            _context.Ingredients.RemoveRange(recipe.Ingredients);
            _context.Steps.RemoveRange(recipe.Steps);

            recipe.Ingredients = dto.Ingredients.Select(i => new Ingredient
            {
                Name = i.Name,
                Quantity = i.Quantity,
                Unit = i.Unit
            }).ToList();

            recipe.Steps = dto.Steps.Select(s => new Step
            {
                StepNumber = s.StepNumber,
                Description = s.Description
            }).ToList();

            await _context.SaveChangesAsync();

            return Ok(new { message = "Recipe updated successfully." });
        }

        // DELETE api/recipes/5
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            var recipe = await _context.Recipes.FindAsync(id);

            if (recipe == null)
                return NotFound(new { message = "Recipe not found." });

            // Only the author or an admin can delete
            if (recipe.UserId != userId && userRole != "Admin")
                return Forbid();

            _context.Recipes.Remove(recipe);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Recipe deleted successfully." });
        }

        // Helper to map Recipe to RecipeResponseDTO
        private static RecipeResponseDTO MapToResponse(Recipe r) => new()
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
        };
    }
}
