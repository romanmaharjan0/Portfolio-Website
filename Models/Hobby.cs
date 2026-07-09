namespace RomanPortfolio.Models;

public class Hobby
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;      // emoji or short symbol
    public string Description { get; set; } = string.Empty;

    // Web paths under wwwroot, e.g. "/images/hobbies/football-1.jpg"
    public List<string> Images { get; set; } = new();

    public string Accent { get; set; } = "#2563eb";       // per-hobby accent colour
    public int SortOrder { get; set; }
}
