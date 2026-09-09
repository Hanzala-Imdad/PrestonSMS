using SMS.App.Models;

namespace SMS.App.Interfaces;

public interface ICourseRepository
{
    Task<Course?> GetByIdAsync(int courseId);
    Task<Course?> GetByCodeAsync(string courseCode);
    Task<List<Course>> GetAllAsync();
    Task<List<Course>> GetByProgramAsync(int programId);
    Task<int> AddAsync(Course course);
    Task<bool> UpdateAsync(Course course);
    Task<bool> DeleteAsync(int courseId);
    Task<bool> ExistsByCodeAsync(string courseCode);
}