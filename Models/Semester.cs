namespace SMS.App.Models;

public enum SemesterType
{
    Fall,
    Spring,
    Summer
}

public class Semester
{
    public int SemesterId { get; set; }
    public string Name { get; set; } = string.Empty;
    public SemesterType SemesterType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}