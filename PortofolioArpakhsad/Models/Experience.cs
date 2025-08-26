namespace PortofolioArpakhsad.Models
{
    public class Experience
    {
        public Guid Id { get; set; }
        public string Role { get; set; }
        public string Organization { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; } // Nullable for ongoing roles
    }
}
