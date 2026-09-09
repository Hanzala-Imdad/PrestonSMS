namespace SMS.App.Exceptions;

public class InvalidGradeException : Exception
{
    public InvalidGradeException(double marks)
        : base($"Invalid marks: {marks}. Marks must be between 0 and 100.") { }
}