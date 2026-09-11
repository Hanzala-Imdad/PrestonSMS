using SMS.App.Exceptions;
using SMS.App.Interfaces;
using SMS.App.Models;

namespace SMS.App.Services;

public class EnrollmentService : IEnrollmentService
{
    private readonly IEnrollmentRepository _enrollRepo;
    private readonly IStudentRepository _studentRepo;
    private readonly ICourseRepository _courseRepo;

    public EnrollmentService(
        IEnrollmentRepository enrollRepo,
        IStudentRepository studentRepo,
        ICourseRepository courseRepo)
    {
        _enrollRepo = enrollRepo;
        _studentRepo = studentRepo;
        _courseRepo = courseRepo;
    }

    // ═══════════════════════════════════════════════
    // GET STUDENT ENROLLMENTS
    // ═══════════════════════════════════════════════
    public async Task<List<Enrollment>> GetStudentEnrollmentsAsync(string regNo)
    {
        var student = await _studentRepo.GetByRegNoAsync(regNo)
            ?? throw new StudentNotFoundException(regNo);

        return await _enrollRepo.GetByStudentAsync(student.StudentId);
    }

    // ═══════════════════════════════════════════════
    // ENROLL STUDENT
    // ═══════════════════════════════════════════════
    public async Task EnrollStudentAsync(string regNo, string courseCode, int semesterId)
    {
        // Student check
        var student = await _studentRepo.GetByRegNoAsync(regNo)
            ?? throw new StudentNotFoundException(regNo);

        // Course check
        var course = await _courseRepo.GetByCodeAsync(courseCode)
            ?? throw new CourseNotFoundException(courseCode);

        // Duplicate enrollment check
        bool alreadyEnrolled = await _enrollRepo.IsAlreadyEnrolledAsync(
            student.StudentId, course.CourseId, semesterId);

        if (alreadyEnrolled)
            throw new DuplicateEnrollmentException(regNo, courseCode, semesterId.ToString());

        // Enroll
        var enrollment = new Enrollment
        {
            StudentId = student.StudentId,
            CourseId = course.CourseId,
            SemesterId = semesterId,
            Status = EnrollmentStatus.Enrolled,
            EnrollDate = DateTime.Now
        };

        await _enrollRepo.AddAsync(enrollment);
    }

    // ═══════════════════════════════════════════════
    // WITHDRAW STUDENT
    // ═══════════════════════════════════════════════
    public async Task WithdrawStudentAsync(string regNo, string courseCode, int semesterId)
    {
        var student = await _studentRepo.GetByRegNoAsync(regNo)
            ?? throw new StudentNotFoundException(regNo);

        var course = await _courseRepo.GetByCodeAsync(courseCode)
            ?? throw new CourseNotFoundException(courseCode);

        var enrollments = await _enrollRepo.GetByStudentAndSemesterAsync(
            student.StudentId, semesterId);

        var enrollment = enrollments.FirstOrDefault(e =>
            e.CourseId == course.CourseId);

        if (enrollment == null)
            throw new InvalidOperationException(
                $"Student '{regNo}' is not enrolled in '{courseCode}'.");

        await _enrollRepo.WithdrawAsync(enrollment.EnrollmentId);
    }

    // ═══════════════════════════════════════════════
    // GET COURSE ENROLLMENTS
    // ═══════════════════════════════════════════════
    public async Task<List<Enrollment>> GetCourseEnrollmentsAsync(string courseCode, int semesterId)
    {
        var course = await _courseRepo.GetByCodeAsync(courseCode)
            ?? throw new CourseNotFoundException(courseCode);

        return await _enrollRepo.GetByCourseAndSemesterAsync(course.CourseId, semesterId);
    }
}