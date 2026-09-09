namespace SMS.App.Models.DTOs;

public class TranscriptDto
{
    public string RegNo { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string ProgramName { get; set; } = string.Empty;
    public string CampusName { get; set; } = string.Empty;
    public List<SemesterResult> SemesterResults { get; set; } = new();
    public double CGPA { get; set; }
    public int TotalCreditHoursEarned { get; set; }
    public string AcademicStanding => CGPA >= 2.0 ? "Good Standing" : "Academic Warning";
}

public class SemesterResult
{
    public string SemesterName { get; set; } = string.Empty;
    public List<CourseResult> Courses { get; set; } = new();
    public double SemesterGPA { get; set; }
    public int CreditHoursAttempted { get; set; }
    public int CreditHoursEarned { get; set; }
}

public class CourseResult
{
    public string CourseCode { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public int CreditHours { get; set; }
    public double MarksObtained { get; set; }
    public string LetterGrade { get; set; } = string.Empty;
    public double GradePoints { get; set; }
}