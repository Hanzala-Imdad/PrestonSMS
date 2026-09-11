using SMS.App.Exceptions;
using SMS.App.Interfaces;
using SMS.App.Models;

namespace SMS.App.Services;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _repo;

    public CourseService(ICourseRepository repo)
    {
        _repo = repo;
    }

    // ═══════════════════════════════════════════════
    // GET COURSE
    // ═══════════════════════════════════════════════
    public async Task<Course?> GetCourseAsync(string courseCode)
    {
        var course = await _repo.GetByCodeAsync(courseCode);
        if (course == null)
            throw new CourseNotFoundException(courseCode);
        return course;
    }

    // ═══════════════════════════════════════════════
    // GET ALL
    // ═══════════════════════════════════════════════
    public async Task<List<Course>> GetAllCoursesAsync()
    {
        return await _repo.GetAllAsync();
    }

    // ═══════════════════════════════════════════════
    // GET BY PROGRAM
    // ═══════════════════════════════════════════════
    public async Task<List<Course>> GetCoursesByProgramAsync(int programId)
    {
        return await _repo.GetByProgramAsync(programId);
    }

    // ═══════════════════════════════════════════════
    // ADD COURSE
    // ═══════════════════════════════════════════════
    public async Task AddCourseAsync(Course course)
    {
        if (await _repo.ExistsByCodeAsync(course.CourseCode))
            throw new InvalidOperationException(
                $"Course '{course.CourseCode}' already exists.");

        await _repo.AddAsync(course);
    }

    // ═══════════════════════════════════════════════
    // UPDATE COURSE
    // ═══════════════════════════════════════════════
    public async Task UpdateCourseAsync(Course course)
    {
        var existing = await _repo.GetByIdAsync(course.CourseId);
        if (existing == null)
            throw new CourseNotFoundException(course.CourseId);

        await _repo.UpdateAsync(course);
    }

    // ═══════════════════════════════════════════════
    // DELETE COURSE
    // ═══════════════════════════════════════════════
    public async Task DeleteCourseAsync(string courseCode)
    {
        var course = await _repo.GetByCodeAsync(courseCode);
        if (course == null)
            throw new CourseNotFoundException(courseCode);

        await _repo.DeleteAsync(course.CourseId);
    }
}