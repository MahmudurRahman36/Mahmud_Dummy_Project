namespace Mahmud_Dummy_Project.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Height { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
