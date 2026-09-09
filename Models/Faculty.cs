namespace SMS.App.Models;

public class Faculty
{
    public int FacultyId { get; set; }
    public string FacultyCode { get; set; } = string.Empty;
    public string FacultyName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}