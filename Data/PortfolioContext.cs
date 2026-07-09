using Microsoft.EntityFrameworkCore;
using RomanPortfolio.Models;

namespace RomanPortfolio.Data;

public class PortfolioContext : DbContext
{
    public PortfolioContext(DbContextOptions<PortfolioContext> options) : base(options) { }

    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<Education> Education => Set<Education>();
    public DbSet<Experience> Experiences => Set<Experience>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<SkillCategory> SkillCategories => Set<SkillCategory>();
    public DbSet<Certification> Certifications => Set<Certification>();
    public DbSet<Reference> References => Set<Reference>();
    public DbSet<Hobby> Hobbies => Set<Hobby>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
}
