using SMS.App.Exceptions;
using SMS.App.Interfaces;
using SMS.App.Models;

namespace SMS.App.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repo;

    public StudentService(IStudentRepository repo)
    {
        _repo = repo;
    }

    // ═══════════════════════════════════════════════
    // GET STUDENT
    // ═══════════════════════════════════════════════
    public async Task<Student?> GetStudentAsync(string regNo)
    {
        var student = await _repo.GetByRegNoAsync(regNo);
        if (student == null)
            throw new StudentNotFoundException(regNo);
        return student;
    }

    // ═══════════════════════════════════════════════
    // GET ALL
    // ═══════════════════════════════════════════════
    public async Task<List<Student>> GetAllStudentsAsync()
    {
        return await _repo.GetAllAsync();
    }

    // ═══════════════════════════════════════════════
    // SEARCH
    // ═══════════════════════════════════════════════
    public async Task<List<Student>> SearchStudentsAsync(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            throw new ArgumentException("Search keyword cannot be empty.");
        return await _repo.SearchAsync(keyword);
    }

    // ═══════════════════════════════════════════════
    // ADD STUDENT
    // ═══════════════════════════════════════════════
    public async Task<string> AddStudentAsync(Student student)
    {
        // CNIC duplicate check
        if (await _repo.ExistsByCNICAsync(student.CNIC))
            throw new InvalidOperationException($"Student with CNIC '{student.CNIC}' already exists.");

        // Auto generate RegNo — PU-2024-BSCS-001
        string programCode = "BSCS"; // Phase 3 mein dynamic hoga
        student.RegNo = await _repo.GenerateRegNoAsync(programCode, DateTime.Now.Year);

        await _repo.AddAsync(student);
        return student.RegNo;
    }

    // ═══════════════════════════════════════════════
    // UPDATE STUDENT
    // ═══════════════════════════════════════════════
    public async Task UpdateStudentAsync(Student student)
    {
        var existing = await _repo.GetByIdAsync(student.StudentId);
        if (existing == null)
            throw new StudentNotFoundException(student.StudentId);

        await _repo.UpdateAsync(student);
    }

    // ═══════════════════════════════════════════════
    // DELETE STUDENT
    // ═══════════════════════════════════════════════
    public async Task DeleteStudentAsync(string regNo)
    {
        var student = await _repo.GetByRegNoAsync(regNo);
        if (student == null)
            throw new StudentNotFoundException(regNo);

        await _repo.DeleteAsync(student.StudentId);
    }

    // ═══════════════════════════════════════════════
    // VALIDATE CNIC
    // ═══════════════════════════════════════════════
    public async Task<bool> ValidateCNICAsync(string cnic)
    {
        // CNIC 13 digits honi chahiye
        if (cnic.Length != 13 || !cnic.All(char.IsDigit))
            return false;

        // Duplicate check
        if (await _repo.ExistsByCNICAsync(cnic))
            return false;

        return true;
    }
}