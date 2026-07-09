namespace RomanPortfolio.Models;

public class Experience
{
    public int Id { get; set; }
    public string Company { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Period { get; set; } = string.Empty;

    // EF Core 8 maps List<string> as a primitive collection (JSON column).
    public List<string> Responsibilities { get; set; } = new();

    public int SortOrder { get; set; }
}
