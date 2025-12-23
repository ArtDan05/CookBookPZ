namespace PZ9_Mod.DataTransferObjects
{
    public class RecipeDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public int CookingTime { get; set; }
        public int Servings { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
