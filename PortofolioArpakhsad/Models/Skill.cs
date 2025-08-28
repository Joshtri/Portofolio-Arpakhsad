namespace PortofolioArpakhsad.Models
{
    public class Skill
    {
        public Guid Id { get; set; }

        // Name of the skill (e.g., "React", "Photoshop")
        public string Title { get; set; }

        // Optional: Short description or tooltip text
        public string Description { get; set; }

        // Icon reference: could be a URL, file path, or icon class name
        public string Icon { get; set; }
        
    }
}
