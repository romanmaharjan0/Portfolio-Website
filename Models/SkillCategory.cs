namespace RomanPortfolio.Models;

public class SkillCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<string> Items { get; set; } = new();
    public bool IsSoftSkill { get; set; }
    public int SortOrder { get; set; }
}
