using SMS.App.Models;

namespace SMS.App.Interfaces;

public interface IEnrollmentService
{
    Task<List<Enrollment>> GetStudentEnrollmentsAsync(string regNo);
    Task EnrollStudentAsync(string regNo, string courseCode, int semesterId);
    Task WithdrawStudentAsync(string regNo, string courseCode, int semesterId);
    Task<List<Enrollment>> GetCourseEnrollmentsAsync(string courseCode, int semesterId);
}