namespace HRManagementSystem.Application.DTOs;

public class OrgChartNodeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string? Department { get; set; }
    public string? ProfilePicture { get; set; }
    public string Type { get; set; } = "employee"; // "department", "manager", "employee"
    public List<OrgChartNodeDto> Children { get; set; } = new();
}
