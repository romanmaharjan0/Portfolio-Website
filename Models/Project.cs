namespace RomanPortfolio.Models;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; // Academic / Non-Academic
    public string Description { get; set; } = string.Empty;
    public List<string> Technologies { get; set; } = new();
    public List<string> Skills { get; set; } = new();
    public string GithubUrl { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}
