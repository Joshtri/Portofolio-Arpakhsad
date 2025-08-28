

namespace PortofolioArpakhsad.Models
{
    public class Project
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public List<string> TechStack { get; set; } // Consider a separate table if needed
        public string? ImageUrl { get; set; }
        public string? Link { get; set; }
        public int Year { get; set; }
    }
}
