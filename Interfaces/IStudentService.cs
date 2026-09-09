using SMS.App.Models;

namespace SMS.App.Interfaces;

public interface IStudentService
{
    Task<Student?> GetStudentAsync(string regNo);
    Task<List<Student>> GetAllStudentsAsync();
    Task<List<Student>> SearchStudentsAsync(string keyword);
    Task<string> AddStudentAsync(Student student);
    Task UpdateStudentAsync(Student student);
    Task DeleteStudentAsync(string regNo);
    Task<bool> ValidateCNICAsync(string cnic);
}