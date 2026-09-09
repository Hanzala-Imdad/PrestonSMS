namespace SMS.App.Models;

public enum StudentStatus
{
    Active,
    Suspended,
    Expelled,
    Alumni,
    OnLeave
}

public class Student
{
    public int StudentId { get; set; }
    public string RegNo { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string CNIC { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public int ProgramId { get; set; }
    public int CampusId { get; set; }
    public StudentStatus Status { get; set; } = StudentStatus.Active;
    public double CGPA { get; set; } = 0.0;
    public DateTime AdmissionDate { get; set; } = DateTime.Now;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}