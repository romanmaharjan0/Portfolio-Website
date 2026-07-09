namespace RomanPortfolio.Models;

public class PortfolioViewModel
{
    public Profile Profile { get; set; } = new();
    public List<Education> Education { get; set; } = new();
    public List<Experience> Experience { get; set; } = new();
    public List<Project> Projects { get; set; } = new();
    public List<SkillCategory> SkillCategories { get; set; } = new();
    public List<Certification> Certifications { get; set; } = new();
    public List<Reference> References { get; set; } = new();
    public List<Hobby> Hobbies { get; set; } = new();

    // Bound by the contact form; carries validation state on redisplay.
    public ContactMessage Contact { get; set; } = new();
}
