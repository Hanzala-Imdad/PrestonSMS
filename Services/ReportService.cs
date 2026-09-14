using SMS.App.Models.DTOs;
using SMS.App.Repositories;

namespace SMS.App.Services;

public class ReportService
{
    private readonly ReportRepository _repo;

    public ReportService(ReportRepository repo)
    {
        _repo = repo;
    }

    // Academic Warning — below 2.0
    public async Task<List<StudentReportDto>> GetAcademicWarningStudentsAsync()
    {
        return await _repo.GetStudentsByGPAAsync(0.0, 1.99);
    }

    // All students with GPA
    public async Task<List<StudentReportDto>> GetAllStudentsReportAsync()
    {
        return await _repo.GetAllStudentsReportAsync();
    }

    // Program wise report
    public async Task<List<ProgramReportDto>> GetProgramReportAsync()
    {
        return await _repo.GetProgramReportAsync();
    }

    // Enrollment report by semester
    public async Task<List<CourseEnrollmentReportDto>> GetEnrollmentReportAsync(int semesterId)
    {
        return await _repo.GetEnrollmentReportAsync(semesterId);
    }
}