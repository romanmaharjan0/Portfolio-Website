using Microsoft.EntityFrameworkCore;
using RomanPortfolio.Data;
using RomanPortfolio.Models;

namespace RomanPortfolio.Services;

public interface IPortfolioService
{
    Task<PortfolioViewModel> BuildViewModelAsync(ContactMessage? contact = null);
}

public class PortfolioService : IPortfolioService
{
    private readonly PortfolioContext _db;

    public PortfolioService(PortfolioContext db) => _db = db;

    public async Task<PortfolioViewModel> BuildViewModelAsync(ContactMessage? contact = null)
    {
        return new PortfolioViewModel
        {
            Profile = await _db.Profiles.AsNoTracking().FirstOrDefaultAsync() ?? new Profile(),
            Education = await _db.Education.AsNoTracking().OrderBy(e => e.SortOrder).ToListAsync(),
            Experience = await _db.Experiences.AsNoTracking().OrderBy(e => e.SortOrder).ToListAsync(),
            Projects = await _db.Projects.AsNoTracking().OrderBy(p => p.SortOrder).ToListAsync(),
            SkillCategories = await _db.SkillCategories.AsNoTracking().OrderBy(s => s.SortOrder).ToListAsync(),
            Certifications = await _db.Certifications.AsNoTracking().OrderBy(c => c.SortOrder).ToListAsync(),
            References = await _db.References.AsNoTracking().ToListAsync(),
            Hobbies = await _db.Hobbies.AsNoTracking().OrderBy(h => h.SortOrder).ToListAsync(),
            Contact = contact ?? new ContactMessage()
        };
    }
}
