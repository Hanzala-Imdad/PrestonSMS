namespace SMS.App.Models;

public enum CourseType
{
    GeneralEducation,
    Core,
    Elective,
    Project,
    Internship
}

public class Course
{
    public int CourseId { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public int CreditHours { get; set; }
    public CourseType CourseType { get; set; }
    public int ProgramId { get; set; }
    public int SemesterNo { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}