namespace SMS.App.Exceptions;

public class CourseNotFoundException : Exception
{
    public CourseNotFoundException(string courseCode)
        : base($"Course not found: '{courseCode}'") { }

    public CourseNotFoundException(int courseId)
        : base($"Course with ID {courseId} not found.") { }
}