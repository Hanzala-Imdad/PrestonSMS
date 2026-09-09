namespace SMS.App.Models.DTOs;

public class StudentReportDto
{
    public string RegNo { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string ProgramName { get; set; } = string.Empty;
    public double CGPA { get; set; }
    public string Status { get; set; } = string.Empty;
    public string AcademicStanding => CGPA >= 2.0 ? "Good Standing" : "⚠ Academic Warning";
}

public class CourseEnrollmentReportDto
{
    public string CourseCode { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string SemesterName { get; set; } = string.Empty;
    public int TotalEnrolled { get; set; }
    public int TotalWithdrawn { get; set; }
    public int TotalCompleted { get; set; }
    public double AverageMarks { get; set; }
}

public class ProgramReportDto
{
    public string ProgramName { get; set; } = string.Empty;
    public string FacultyName { get; set; } = string.Empty;
    public int TotalStudents { get; set; }
    public int ActiveStudents { get; set; }
    public double AverageCGPA { get; set; }
}