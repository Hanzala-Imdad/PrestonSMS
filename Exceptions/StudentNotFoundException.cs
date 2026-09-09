namespace SMS.App.Exceptions;

public class StudentNotFoundException : Exception
{
    public StudentNotFoundException(string regNo)
        : base($"Student not found: '{regNo}'") { }

    public StudentNotFoundException(int studentId)
        : base($"Student with ID {studentId} not found.") { }
}