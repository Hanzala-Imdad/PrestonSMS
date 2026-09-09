namespace SMS.App.Exceptions;

public class DuplicateEnrollmentException : Exception
{
    public DuplicateEnrollmentException(string studentRegNo, string courseCode, string semesterName)
        : base($"Student '{studentRegNo}' is already enrolled in '{courseCode}' for {semesterName}.") { }
}