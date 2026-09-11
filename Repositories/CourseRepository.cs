using Microsoft.Data.SqlClient;
using SMS.App.Database;
using SMS.App.Interfaces;
using SMS.App.Models;

namespace SMS.App.Repositories;

public class CourseRepository : ICourseRepository
{
    private readonly DatabaseHelper _db;

    public CourseRepository(DatabaseHelper db)
    {
        _db = db;
    }

    // ═══════════════════════════════════════════════
    // GET BY ID
    // ═══════════════════════════════════════════════
    public async Task<Course?> GetByIdAsync(int courseId)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(
            "SELECT * FROM Courses WHERE CourseId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", courseId);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
            return MapCourse(reader);

        return null;
    }

    // ═══════════════════════════════════════════════
    // GET BY CODE
    // ═══════════════════════════════════════════════
    public async Task<Course?> GetByCodeAsync(string courseCode)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(
            "SELECT * FROM Courses WHERE CourseCode = @Code", conn);
        cmd.Parameters.AddWithValue("@Code", courseCode);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
            return MapCourse(reader);

        return null;
    }

    // ═══════════════════════════════════════════════
    // GET ALL
    // ═══════════════════════════════════════════════
    public async Task<List<Course>> GetAllAsync()
    {
        var courses = new List<Course>();
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(
            "SELECT * FROM Courses ORDER BY CourseCode", conn);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            courses.Add(MapCourse(reader));

        return courses;
    }

    // ═══════════════════════════════════════════════
    // GET BY PROGRAM
    // ═══════════════════════════════════════════════
    public async Task<List<Course>> GetByProgramAsync(int programId)
    {
        var courses = new List<Course>();
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(
            "SELECT * FROM Courses WHERE ProgramId = @PId ORDER BY SemesterNo, CourseCode", conn);
        cmd.Parameters.AddWithValue("@PId", programId);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            courses.Add(MapCourse(reader));

        return courses;
    }

    // ═══════════════════════════════════════════════
    // ADD
    // ═══════════════════════════════════════════════
    public async Task<int> AddAsync(Course course)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            INSERT INTO Courses
                (CourseCode, CourseName, CreditHours, CourseType, ProgramId, SemesterNo)
            VALUES
                (@Code, @Name, @Credits, @Type, @ProgramId, @SemNo);
            SELECT SCOPE_IDENTITY();", conn);

        cmd.Parameters.AddWithValue("@Code", course.CourseCode);
        cmd.Parameters.AddWithValue("@Name", course.CourseName);
        cmd.Parameters.AddWithValue("@Credits", course.CreditHours);
        cmd.Parameters.AddWithValue("@Type", course.CourseType.ToString());
        cmd.Parameters.AddWithValue("@ProgramId", course.ProgramId);
        cmd.Parameters.AddWithValue("@SemNo", course.SemesterNo);

        var result = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    // ═══════════════════════════════════════════════
    // UPDATE
    // ═══════════════════════════════════════════════
    public async Task<bool> UpdateAsync(Course course)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            UPDATE Courses SET
                CourseName  = @Name,
                CreditHours = @Credits,
                CourseType  = @Type,
                SemesterNo  = @SemNo,
                IsActive    = @Active
            WHERE CourseId  = @Id", conn);

        cmd.Parameters.AddWithValue("@Name", course.CourseName);
        cmd.Parameters.AddWithValue("@Credits", course.CreditHours);
        cmd.Parameters.AddWithValue("@Type", course.CourseType.ToString());
        cmd.Parameters.AddWithValue("@SemNo", course.SemesterNo);
        cmd.Parameters.AddWithValue("@Active", course.IsActive);
        cmd.Parameters.AddWithValue("@Id", course.CourseId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // ═══════════════════════════════════════════════
    // DELETE
    // ═══════════════════════════════════════════════
    public async Task<bool> DeleteAsync(int courseId)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(
            "DELETE FROM Courses WHERE CourseId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", courseId);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // ═══════════════════════════════════════════════
    // EXISTS BY CODE
    // ═══════════════════════════════════════════════
    public async Task<bool> ExistsByCodeAsync(string courseCode)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(
            "SELECT COUNT(1) FROM Courses WHERE CourseCode = @Code", conn);
        cmd.Parameters.AddWithValue("@Code", courseCode);
        return (int)(await cmd.ExecuteScalarAsync())! > 0;
    }

    // ═══════════════════════════════════════════════
    // MAPPER
    // ═══════════════════════════════════════════════
    private static Course MapCourse(SqlDataReader r) => new()
    {
        CourseId = r.GetInt32(r.GetOrdinal("CourseId")),
        CourseCode = r.GetString(r.GetOrdinal("CourseCode")),
        CourseName = r.GetString(r.GetOrdinal("CourseName")),
        CreditHours = r.GetInt32(r.GetOrdinal("CreditHours")),
        CourseType = Enum.Parse<CourseType>(r.GetString(r.GetOrdinal("CourseType"))),
        ProgramId = r.GetInt32(r.GetOrdinal("ProgramId")),
        SemesterNo = r.GetInt32(r.GetOrdinal("SemesterNo")),
        IsActive = r.GetBoolean(r.GetOrdinal("IsActive")),
        CreatedAt = r.GetDateTime(r.GetOrdinal("CreatedAt"))
    };
}