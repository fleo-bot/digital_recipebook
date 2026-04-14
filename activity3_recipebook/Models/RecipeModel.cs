namespace activity3_recipebook.Models
{
    public class RecipeModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Category { get; set; }
        public string? Description { get; set; }
        public string? Emoji { get; set; }
        public string? Difficulty { get; set; }
        public string? Time { get; set; }
        public List<string>? Ingredients { get; set; }
        public List<string>? Steps { get; set; }
    }
}