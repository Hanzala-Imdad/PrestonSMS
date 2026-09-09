using SMS.App.Models;

namespace SMS.App.Interfaces;

public interface IStudentRepository
{
    Task<Student?> GetByIdAsync(int studentId);
    Task<Student?> GetByRegNoAsync(string regNo);
    Task<List<Student>> GetAllAsync();
    Task<List<Student>> SearchAsync(string keyword);
    Task<List<Student>> GetByProgramAsync(int programId);
    Task<int> AddAsync(Student student);
    Task<bool> UpdateAsync(Student student);
    Task<bool> DeleteAsync(int studentId);
    Task<bool> ExistsByRegNoAsync(string regNo);
    Task<bool> ExistsByCNICAsync(string cnic);
    Task<string> GenerateRegNoAsync(string programCode, int year);
}