namespace PortofolioArpakhsad.Models
{
    public class UserProfile
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Headline { get; set; }
        public string Bio { get; set; }
        public string ProfileImageUrl { get; set; }
        public string VideoIntroUrl { get; set; }
    }
}
