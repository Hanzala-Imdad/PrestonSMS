namespace SMS.App.Models;

public class Grade
{
    public int GradeId { get; set; }
    public int EnrollmentId { get; set; }
    public double MarksObtained { get; set; }
    public string LetterGrade { get; set; } = string.Empty;
    public double GradePoints { get; set; }
    public DateTime GradedAt { get; set; } = DateTime.Now;

    // Display ke liye
    public string? CourseName { get; set; }
    public string? CourseCode { get; set; }
    public int? CreditHours { get; set; }

    // Preston grading rules
    public static (string letterGrade, double gradePoints) Calculate(double marks)
    {
        return marks switch
        {
            >= 80 => ("A", 4.0),
            >= 70 => ("B", 3.0),
            >= 60 => ("C", 2.0),
            >= 50 => ("D", 1.0),
            _ => ("F", 0.0)
        };
    }
}