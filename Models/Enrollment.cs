using System;
using System.Collections.Generic;

namespace SMS.App.Models;

public enum EnrollmentStatus
{
    Enrolled,
    Withdrawn,
    Completed,
    Incomplete
}

public class Enrollment
{
    public int EnrollmentId { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public int SemesterId { get; set; }
    public DateTime EnrollDate { get; set; } = DateTime.Now;
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Enrolled;

    // Display ke liye
    public string? StudentName { get; set; }
    public string? CourseName { get; set; }
    public string? CourseCode { get; set; }
    public string? SemesterName { get; set; }
    public int? CreditHours { get; set; }
}