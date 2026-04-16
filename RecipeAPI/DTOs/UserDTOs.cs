namespace RecipeAPI.DTOs
{
    public class UserProfileDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int RecipeCount { get; set; }
        public int FavoriteCount { get; set; }
    }

    public class UpdateProfileDTO
    {
        public string Name { get; set; } = string.Empty;
        public string? CurrentPassword { get; set; }
        public string? NewPassword { get; set; }
    }
}