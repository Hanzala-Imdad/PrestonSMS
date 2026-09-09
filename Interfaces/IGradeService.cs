using SMS.App.Models;
using SMS.App.Models.DTOs;

namespace SMS.App.Interfaces;

public interface IGradeService
{
    Task AddGradeAsync(string regNo, string courseCode, int semesterId, double marks);
    Task<double> GetSemesterGPAAsync(string regNo, int semesterId);
    Task<double> GetCGPAAsync(string regNo);
    Task<TranscriptDto> GetTranscriptAsync(string regNo);
}