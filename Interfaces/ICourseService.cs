using SMS.App.Models;

namespace SMS.App.Interfaces;

public interface ICourseService
{
    Task<Course?> GetCourseAsync(string courseCode);
    Task<List<Course>> GetAllCoursesAsync();
    Task<List<Course>> GetCoursesByProgramAsync(int programId);
    Task AddCourseAsync(Course course);
    Task UpdateCourseAsync(Course course);
    Task DeleteCourseAsync(string courseCode);
}