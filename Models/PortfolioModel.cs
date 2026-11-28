namespace MVC.Models;

public class PortfolioModel
{
    public string? FullName { get; set; }
    public string? DegreeProgram { get; set; }
    public string? Description { get; set; }
    public List<string> Skills { get; set; } = [];
}