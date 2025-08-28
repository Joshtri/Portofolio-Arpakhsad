using Microsoft.EntityFrameworkCore;
using PortofolioArpakhsad.Models;

namespace PortofolioArpakhsad.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    //set the models. based on what we had. 
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ContactInfo> ContactInfos => Set<ContactInfo>();
    public DbSet<Experience> Experiences => Set<Experience>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<Skill> Skills => Set<Skill>();
}