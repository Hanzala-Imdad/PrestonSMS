using SMS.App.Exceptions;
using SMS.App.Interfaces;
using SMS.App.Models;
using SMS.App.Models.DTOs;

namespace SMS.App.Services;

public class GradeService : IGradeService
{
    private readonly IGradeRepository _gradeRepo;
    private readonly IStudentRepository _studentRepo;
    private readonly IEnrollmentRepository _enrollRepo;
    private readonly ICourseRepository _courseRepo;

    public GradeService(
        IGradeRepository gradeRepo,
        IStudentRepository studentRepo,
        IEnrollmentRepository enrollRepo,
        ICourseRepository courseRepo)
    {
        _gradeRepo = gradeRepo;
        _studentRepo = studentRepo;
        _enrollRepo = enrollRepo;
        _courseRepo = courseRepo;
    }

    // ═══════════════════════════════════════════════
    // ADD GRADE
    // ═══════════════════════════════════════════════
    public async Task AddGradeAsync(string regNo, string courseCode, int semesterId, double marks)
    {
        // Validation
        if (marks < 0 || marks > 100)
            throw new InvalidGradeException(marks);

        // Student check
        var student = await _studentRepo.GetByRegNoAsync(regNo)
            ?? throw new StudentNotFoundException(regNo);

        // Course check
        var course = await _courseRepo.GetByCodeAsync(courseCode)
            ?? throw new CourseNotFoundException(courseCode);

        // Enrollment check
        var enrollments = await _enrollRepo.GetByStudentAndSemesterAsync(
            student.StudentId, semesterId);

        var enrollment = enrollments.FirstOrDefault(e => e.CourseId == course.CourseId)
            ?? throw new InvalidOperationException(
                $"Student '{regNo}' is not enrolled in '{courseCode}'.");

        // Preston grading
        var (letterGrade, gradePoints) = Grade.Calculate(marks);

        var grade = new Grade
        {
            EnrollmentId = enrollment.EnrollmentId,
            MarksObtained = marks,
            LetterGrade = letterGrade,
            GradePoints = gradePoints,
            GradedAt = DateTime.Now
        };

        // Check if grade already exists
        var existing = await _gradeRepo.GetByEnrollmentIdAsync(enrollment.EnrollmentId);
        if (existing != null)
        {
            grade.GradeId = existing.GradeId;
            await _gradeRepo.UpdateAsync(grade);
        }
        else
        {
            await _gradeRepo.AddAsync(grade);
        }

        // Update enrollment status
        await _enrollRepo.UpdateStatusAsync(
            enrollment.EnrollmentId, EnrollmentStatus.Completed);

        // Update student CGPA
        double newCGPA = await _gradeRepo.CalculateCGPAAsync(student.StudentId);
        student.CGPA = newCGPA;
        await _studentRepo.UpdateAsync(student);
    }

    // ═══════════════════════════════════════════════
    // GET SEMESTER GPA
    // ═══════════════════════════════════════════════
    public async Task<double> GetSemesterGPAAsync(string regNo, int semesterId)
    {
        var student = await _studentRepo.GetByRegNoAsync(regNo)
            ?? throw new StudentNotFoundException(regNo);

        return await _gradeRepo.CalculateSemesterGPAAsync(student.StudentId, semesterId);
    }

    // ═══════════════════════════════════════════════
    // GET CGPA
    // ═══════════════════════════════════════════════
    public async Task<double> GetCGPAAsync(string regNo)
    {
        var student = await _studentRepo.GetByRegNoAsync(regNo)
            ?? throw new StudentNotFoundException(regNo);

        return await _gradeRepo.CalculateCGPAAsync(student.StudentId);
    }

    // ═══════════════════════════════════════════════
    // GET TRANSCRIPT
    // ═══════════════════════════════════════════════
    public async Task<TranscriptDto> GetTranscriptAsync(string regNo)
    {
        var student = await _studentRepo.GetByRegNoAsync(regNo)
            ?? throw new StudentNotFoundException(regNo);

        return await _gradeRepo.GetTranscriptAsync(student.StudentId);
    }
}