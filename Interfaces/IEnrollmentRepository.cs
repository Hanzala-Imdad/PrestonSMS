using SMS.App.Models;

namespace SMS.App.Interfaces;

public interface IEnrollmentRepository
{
    Task<Enrollment?> GetByIdAsync(int enrollmentId);
    Task<List<Enrollment>> GetByStudentAsync(int studentId);
    Task<List<Enrollment>> GetByCourseAndSemesterAsync(int courseId, int semesterId);
    Task<List<Enrollment>> GetByStudentAndSemesterAsync(int studentId, int semesterId);
    Task<bool> IsAlreadyEnrolledAsync(int studentId, int courseId, int semesterId);
    Task<int> AddAsync(Enrollment enrollment);
    Task<bool> WithdrawAsync(int enrollmentId);
    Task<bool> UpdateStatusAsync(int enrollmentId, EnrollmentStatus status);
}