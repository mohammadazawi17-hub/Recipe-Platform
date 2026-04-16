namespace RecipeAPI.DTOs
{
    public class IngredientDTO
    {
        public string Name { get; set; } = string.Empty;
        public string Quantity { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
    }

    public class StepDTO
    {
        public int StepNumber { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class CreateRecipeDTO
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int CookTime { get; set; }
        public int Servings { get; set; }
        public string? ImageUrl { get; set; }
        public List<IngredientDTO> Ingredients { get; set; } = new();
        public List<StepDTO> Steps { get; set; } = new();
    }

    public class UpdateRecipeDTO
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int CookTime { get; set; }
        public int Servings { get; set; }
        public string? ImageUrl { get; set; }
        public List<IngredientDTO> Ingredients { get; set; } = new();
        public List<StepDTO> Steps { get; set; } = new();
    }

    public class RecipeResponseDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int CookTime { get; set; }
        public int Servings { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public int AuthorId { get; set; }
        public double AverageRating { get; set; }
        public int RatingCount { get; set; }
        public List<IngredientDTO> Ingredients { get; set; } = new();
        public List<StepDTO> Steps { get; set; } = new();
    }
}