namespace SMS.App.Models;

public enum DegreeLevel
{
    ADP,
    BS,
    BBA,
    MS,
    MBA,
    MPA,
    MPhil,
    PhD
}

public class AcademicProgram
{
    public int ProgramId { get; set; }
    public int FacultyId { get; set; }
    public string ProgramCode { get; set; } = string.Empty;
    public string ProgramName { get; set; } = string.Empty;
    public DegreeLevel DegreeLevel { get; set; }
    public int TotalCreditHours { get; set; }
    public int DurationYears { get; set; }
    public int TotalSemesters { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}