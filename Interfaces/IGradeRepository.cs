using SMS.App.Models;
using SMS.App.Models.DTOs;

namespace SMS.App.Interfaces;

public interface IGradeRepository
{
    Task<Grade?> GetByEnrollmentIdAsync(int enrollmentId);
    Task<List<Grade>> GetByStudentAsync(int studentId);
    Task<List<Grade>> GetByStudentAndSemesterAsync(int studentId, int semesterId);
    Task<int> AddAsync(Grade grade);
    Task<bool> UpdateAsync(Grade grade);
    Task<double> CalculateSemesterGPAAsync(int studentId, int semesterId);
    Task<double> CalculateCGPAAsync(int studentId);
    Task<TranscriptDto> GetTranscriptAsync(int studentId);
}