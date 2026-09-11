using Microsoft.Data.SqlClient;
using SMS.App.Database;
using SMS.App.Interfaces;
using SMS.App.Models;

namespace SMS.App.Repositories;

public class EnrollmentRepository : IEnrollmentRepository
{
    private readonly DatabaseHelper _db;

    public EnrollmentRepository(DatabaseHelper db)
    {
        _db = db;
    }

    // ═══════════════════════════════════════════════
    // GET BY ID
    // ═══════════════════════════════════════════════
    public async Task<Enrollment?> GetByIdAsync(int enrollmentId)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            SELECT e.*, s.FirstName + ' ' + s.LastName AS StudentName,
                   c.CourseName, c.CourseCode, c.CreditHours,
                   sem.Name AS SemesterName
            FROM Enrollments e
            JOIN Students  s   ON e.StudentId  = s.StudentId
            JOIN Courses   c   ON e.CourseId   = c.CourseId
            JOIN Semesters sem ON e.SemesterId = sem.SemesterId
            WHERE e.EnrollmentId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", enrollmentId);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
            return MapEnrollment(reader);

        return null;
    }

    // ═══════════════════════════════════════════════
    // GET BY STUDENT
    // ═══════════════════════════════════════════════
    public async Task<List<Enrollment>> GetByStudentAsync(int studentId)
    {
        var list = new List<Enrollment>();
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            SELECT e.*, s.FirstName + ' ' + s.LastName AS StudentName,
                   c.CourseName, c.CourseCode, c.CreditHours,
                   sem.Name AS SemesterName
            FROM Enrollments e
            JOIN Students  s   ON e.StudentId  = s.StudentId
            JOIN Courses   c   ON e.CourseId   = c.CourseId
            JOIN Semesters sem ON e.SemesterId = sem.SemesterId
            WHERE e.StudentId = @SId
            ORDER BY sem.Name, c.CourseCode", conn);
        cmd.Parameters.AddWithValue("@SId", studentId);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(MapEnrollment(reader));

        return list;
    }

    // ═══════════════════════════════════════════════
    // GET BY COURSE AND SEMESTER
    // ═══════════════════════════════════════════════
    public async Task<List<Enrollment>> GetByCourseAndSemesterAsync(int courseId, int semesterId)
    {
        var list = new List<Enrollment>();
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            SELECT e.*, s.FirstName + ' ' + s.LastName AS StudentName,
                   c.CourseName, c.CourseCode, c.CreditHours,
                   sem.Name AS SemesterName
            FROM Enrollments e
            JOIN Students  s   ON e.StudentId  = s.StudentId
            JOIN Courses   c   ON e.CourseId   = c.CourseId
            JOIN Semesters sem ON e.SemesterId = sem.SemesterId
            WHERE e.CourseId = @CId AND e.SemesterId = @SemId
            ORDER BY s.FirstName", conn);
        cmd.Parameters.AddWithValue("@CId", courseId);
        cmd.Parameters.AddWithValue("@SemId", semesterId);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(MapEnrollment(reader));

        return list;
    }

    // ═══════════════════════════════════════════════
    // GET BY STUDENT AND SEMESTER
    // ═══════════════════════════════════════════════
    public async Task<List<Enrollment>> GetByStudentAndSemesterAsync(int studentId, int semesterId)
    {
        var list = new List<Enrollment>();
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            SELECT e.*, s.FirstName + ' ' + s.LastName AS StudentName,
                   c.CourseName, c.CourseCode, c.CreditHours,
                   sem.Name AS SemesterName
            FROM Enrollments e
            JOIN Students  s   ON e.StudentId  = s.StudentId
            JOIN Courses   c   ON e.CourseId   = c.CourseId
            JOIN Semesters sem ON e.SemesterId = sem.SemesterId
            WHERE e.StudentId = @SId AND e.SemesterId = @SemId
            ORDER BY c.CourseCode", conn);
        cmd.Parameters.AddWithValue("@SId", studentId);
        cmd.Parameters.AddWithValue("@SemId", semesterId);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(MapEnrollment(reader));

        return list;
    }

    // ═══════════════════════════════════════════════
    // IS ALREADY ENROLLED
    // ═══════════════════════════════════════════════
    public async Task<bool> IsAlreadyEnrolledAsync(int studentId, int courseId, int semesterId)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            SELECT COUNT(1) FROM Enrollments
            WHERE StudentId = @SId AND CourseId = @CId AND SemesterId = @SemId", conn);
        cmd.Parameters.AddWithValue("@SId", studentId);
        cmd.Parameters.AddWithValue("@CId", courseId);
        cmd.Parameters.AddWithValue("@SemId", semesterId);
        return (int)(await cmd.ExecuteScalarAsync())! > 0;
    }

    // ═══════════════════════════════════════════════
    // ADD
    // ═══════════════════════════════════════════════
    public async Task<int> AddAsync(Enrollment enrollment)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            INSERT INTO Enrollments (StudentId, CourseId, SemesterId, Status)
            VALUES (@SId, @CId, @SemId, @Status);
            SELECT SCOPE_IDENTITY();", conn);

        cmd.Parameters.AddWithValue("@SId", enrollment.StudentId);
        cmd.Parameters.AddWithValue("@CId", enrollment.CourseId);
        cmd.Parameters.AddWithValue("@SemId", enrollment.SemesterId);
        cmd.Parameters.AddWithValue("@Status", enrollment.Status.ToString());

        var result = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    // ═══════════════════════════════════════════════
    // WITHDRAW
    // ═══════════════════════════════════════════════
    public async Task<bool> WithdrawAsync(int enrollmentId)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            UPDATE Enrollments
            SET Status = 'Withdrawn'
            WHERE EnrollmentId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", enrollmentId);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // ═══════════════════════════════════════════════
    // UPDATE STATUS
    // ═══════════════════════════════════════════════
    public async Task<bool> UpdateStatusAsync(int enrollmentId, EnrollmentStatus status)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            UPDATE Enrollments
            SET Status = @Status
            WHERE EnrollmentId = @Id", conn);
        cmd.Parameters.AddWithValue("@Status", status.ToString());
        cmd.Parameters.AddWithValue("@Id", enrollmentId);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // ═══════════════════════════════════════════════
    // MAPPER
    // ═══════════════════════════════════════════════
    private static Enrollment MapEnrollment(SqlDataReader r) => new()
    {
        EnrollmentId = r.GetInt32(r.GetOrdinal("EnrollmentId")),
        StudentId = r.GetInt32(r.GetOrdinal("StudentId")),
        CourseId = r.GetInt32(r.GetOrdinal("CourseId")),
        SemesterId = r.GetInt32(r.GetOrdinal("SemesterId")),
        EnrollDate = r.GetDateTime(r.GetOrdinal("EnrollDate")),
        Status = Enum.Parse<EnrollmentStatus>(r.GetString(r.GetOrdinal("Status"))),
        StudentName = r.IsDBNull(r.GetOrdinal("StudentName")) ? null : r.GetString(r.GetOrdinal("StudentName")),
        CourseName = r.IsDBNull(r.GetOrdinal("CourseName")) ? null : r.GetString(r.GetOrdinal("CourseName")),
        CourseCode = r.IsDBNull(r.GetOrdinal("CourseCode")) ? null : r.GetString(r.GetOrdinal("CourseCode")),
        CreditHours = r.IsDBNull(r.GetOrdinal("CreditHours")) ? null : r.GetInt32(r.GetOrdinal("CreditHours")),
        SemesterName = r.IsDBNull(r.GetOrdinal("SemesterName")) ? null : r.GetString(r.GetOrdinal("SemesterName")),
    };
}