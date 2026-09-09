using Microsoft.Data.SqlClient;
using SMS.App.Database;
using SMS.App.Interfaces;
using SMS.App.Models;

namespace SMS.App.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly DatabaseHelper _db;

    public StudentRepository(DatabaseHelper db)
    {
        _db = db;
    }

    // ═══════════════════════════════════════════════
    // GET BY ID
    // ═══════════════════════════════════════════════
    public async Task<Student?> GetByIdAsync(int studentId)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(
            "SELECT * FROM Students WHERE StudentId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", studentId);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
            return MapStudent(reader);

        return null;
    }

    // ═══════════════════════════════════════════════
    // GET BY REGNO
    // ═══════════════════════════════════════════════
    public async Task<Student?> GetByRegNoAsync(string regNo)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(
            "SELECT * FROM Students WHERE RegNo = @RegNo", conn);
        cmd.Parameters.AddWithValue("@RegNo", regNo);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
            return MapStudent(reader);

        return null;
    }

    // ═══════════════════════════════════════════════
    // GET ALL
    // ═══════════════════════════════════════════════
    public async Task<List<Student>> GetAllAsync()
    {
        var students = new List<Student>();
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(
            "SELECT * FROM Students ORDER BY FirstName", conn);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            students.Add(MapStudent(reader));

        return students;
    }

    // ═══════════════════════════════════════════════
    // SEARCH
    // ═══════════════════════════════════════════════
    public async Task<List<Student>> SearchAsync(string keyword)
    {
        var students = new List<Student>();
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            SELECT * FROM Students
            WHERE FirstName LIKE @kw
               OR LastName  LIKE @kw
               OR RegNo     LIKE @kw
               OR CNIC      LIKE @kw
            ORDER BY FirstName", conn);
        cmd.Parameters.AddWithValue("@kw", $"%{keyword}%");

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            students.Add(MapStudent(reader));

        return students;
    }

    // ═══════════════════════════════════════════════
    // GET BY PROGRAM
    // ═══════════════════════════════════════════════
    public async Task<List<Student>> GetByProgramAsync(int programId)
    {
        var students = new List<Student>();
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(
            "SELECT * FROM Students WHERE ProgramId = @PId ORDER BY FirstName", conn);
        cmd.Parameters.AddWithValue("@PId", programId);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            students.Add(MapStudent(reader));

        return students;
    }

    // ═══════════════════════════════════════════════
    // ADD
    // ═══════════════════════════════════════════════
    public async Task<int> AddAsync(Student student)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            INSERT INTO Students
                (RegNo, FirstName, LastName, Email, Phone, CNIC,
                 DateOfBirth, ProgramId, CampusId, Status, AdmissionDate)
            VALUES
                (@RegNo, @First, @Last, @Email, @Phone, @CNIC,
                 @DOB, @ProgramId, @CampusId, @Status, @AdmDate);
            SELECT SCOPE_IDENTITY();", conn);

        cmd.Parameters.AddWithValue("@RegNo", student.RegNo);
        cmd.Parameters.AddWithValue("@First", student.FirstName);
        cmd.Parameters.AddWithValue("@Last", student.LastName);
        cmd.Parameters.AddWithValue("@Email", student.Email);
        cmd.Parameters.AddWithValue("@Phone", student.Phone);
        cmd.Parameters.AddWithValue("@CNIC", student.CNIC);
        cmd.Parameters.AddWithValue("@DOB", student.DateOfBirth);
        cmd.Parameters.AddWithValue("@ProgramId", student.ProgramId);
        cmd.Parameters.AddWithValue("@CampusId", student.CampusId);
        cmd.Parameters.AddWithValue("@Status", student.Status.ToString());
        cmd.Parameters.AddWithValue("@AdmDate", student.AdmissionDate);

        var result = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    // ═══════════════════════════════════════════════
    // UPDATE
    // ═══════════════════════════════════════════════
    public async Task<bool> UpdateAsync(Student student)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            UPDATE Students SET
                FirstName   = @First,
                LastName    = @Last,
                Email       = @Email,
                Phone       = @Phone,
                Status      = @Status
            WHERE StudentId = @Id", conn);

        cmd.Parameters.AddWithValue("@First", student.FirstName);
        cmd.Parameters.AddWithValue("@Last", student.LastName);
        cmd.Parameters.AddWithValue("@Email", student.Email);
        cmd.Parameters.AddWithValue("@Phone", student.Phone);
        cmd.Parameters.AddWithValue("@Status", student.Status.ToString());
        cmd.Parameters.AddWithValue("@Id", student.StudentId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // ═══════════════════════════════════════════════
    // DELETE
    // ═══════════════════════════════════════════════
    public async Task<bool> DeleteAsync(int studentId)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(
            "DELETE FROM Students WHERE StudentId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", studentId);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // ═══════════════════════════════════════════════
    // EXISTS BY REGNO
    // ═══════════════════════════════════════════════
    public async Task<bool> ExistsByRegNoAsync(string regNo)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(
            "SELECT COUNT(1) FROM Students WHERE RegNo = @RegNo", conn);
        cmd.Parameters.AddWithValue("@RegNo", regNo);
        return (int)(await cmd.ExecuteScalarAsync())! > 0;
    }

    // ═══════════════════════════════════════════════
    // EXISTS BY CNIC
    // ═══════════════════════════════════════════════
    public async Task<bool> ExistsByCNICAsync(string cnic)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(
            "SELECT COUNT(1) FROM Students WHERE CNIC = @CNIC", conn);
        cmd.Parameters.AddWithValue("@CNIC", cnic);
        return (int)(await cmd.ExecuteScalarAsync())! > 0;
    }

    // ═══════════════════════════════════════════════
    // GENERATE REGNO — PU-2024-BSCS-001
    // ═══════════════════════════════════════════════
    public async Task<string> GenerateRegNoAsync(string programCode, int year)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            SELECT COUNT(1) FROM Students
            WHERE RegNo LIKE @Pattern", conn);
        cmd.Parameters.AddWithValue("@Pattern", $"PU-{year}-{programCode}-%");

        int count = (int)(await cmd.ExecuteScalarAsync())!;
        return $"PU-{year}-{programCode}-{(count + 1):D3}";
    }

    // ═══════════════════════════════════════════════
    // MAPPER
    // ═══════════════════════════════════════════════
    private static Student MapStudent(SqlDataReader r) => new()
    {
        StudentId = r.GetInt32(r.GetOrdinal("StudentId")),
        RegNo = r.GetString(r.GetOrdinal("RegNo")),
        FirstName = r.GetString(r.GetOrdinal("FirstName")),
        LastName = r.GetString(r.GetOrdinal("LastName")),
        Email = r.GetString(r.GetOrdinal("Email")),
        Phone = r.GetString(r.GetOrdinal("Phone")),
        CNIC = r.GetString(r.GetOrdinal("CNIC")),
        DateOfBirth = r.GetDateTime(r.GetOrdinal("DateOfBirth")),
        ProgramId = r.GetInt32(r.GetOrdinal("ProgramId")),
        CampusId = r.GetInt32(r.GetOrdinal("CampusId")),
        Status = Enum.Parse<StudentStatus>(r.GetString(r.GetOrdinal("Status"))),
        CGPA = r.IsDBNull(r.GetOrdinal("CGPA")) ? 0 : (double)r.GetDecimal(r.GetOrdinal("CGPA")),
        AdmissionDate = r.GetDateTime(r.GetOrdinal("AdmissionDate")),
        CreatedAt = r.GetDateTime(r.GetOrdinal("CreatedAt"))
    };
}