namespace RecipeAPI.DTOs
{
    public class CreateRatingDTO
    {
        public int Stars { get; set; }
        public string? Comment { get; set; }
    }

    public class RatingResponseDTO
    {
        public int Id { get; set; }
        public int Stars { get; set; }
        public string? Comment { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int UserId { get; set; }
        public int RecipeId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}