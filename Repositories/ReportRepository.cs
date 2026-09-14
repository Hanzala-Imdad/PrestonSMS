using Microsoft.Data.SqlClient;
using SMS.App.Database;
using SMS.App.Models.DTOs;

namespace SMS.App.Repositories;

public class ReportRepository
{
    private readonly DatabaseHelper _db;

    public ReportRepository(DatabaseHelper db)
    {
        _db = db;
    }

    // ═══════════════════════════════════════════════
    // STUDENTS BY GPA (Below 2.0 — Academic Warning)
    // ═══════════════════════════════════════════════
    public async Task<List<StudentReportDto>> GetStudentsByGPAAsync(double minGPA, double maxGPA)
    {
        var list = new List<StudentReportDto>();
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            SELECT s.RegNo,
                   s.FirstName + ' ' + s.LastName AS StudentName,
                   p.ProgramName,
                   CAST(s.CGPA AS FLOAT) AS CGPA,
                   s.Status
            FROM Students s
            JOIN Programs p ON s.ProgramId = p.ProgramId
            WHERE CAST(s.CGPA AS FLOAT) >= @Min
              AND CAST(s.CGPA AS FLOAT) <= @Max
            ORDER BY s.CGPA ASC", conn);

        cmd.Parameters.AddWithValue("@Min", minGPA);
        cmd.Parameters.AddWithValue("@Max", maxGPA);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new StudentReportDto
            {
                RegNo = reader.GetString(reader.GetOrdinal("RegNo")),
                StudentName = reader.GetString(reader.GetOrdinal("StudentName")),
                ProgramName = reader.GetString(reader.GetOrdinal("ProgramName")),
                CGPA = Convert.ToDouble(reader["CGPA"]),
                Status = reader.GetString(reader.GetOrdinal("Status"))
            });
        }
        return list;
    }

    // ═══════════════════════════════════════════════
    // STUDENTS BY PROGRAM
    // ═══════════════════════════════════════════════
    public async Task<List<ProgramReportDto>> GetProgramReportAsync()
    {
        var list = new List<ProgramReportDto>();
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            SELECT p.ProgramName,
                   f.FacultyName,
                   COUNT(s.StudentId)                        AS TotalStudents,
                   SUM(CASE WHEN s.Status = 'Active' THEN 1 ELSE 0 END) AS ActiveStudents,
                   ISNULL(AVG(CAST(s.CGPA AS FLOAT)), 0)    AS AverageCGPA
            FROM Programs p
            JOIN Faculties f ON p.FacultyId  = f.FacultyId
            LEFT JOIN Students s ON s.ProgramId = p.ProgramId
            GROUP BY p.ProgramName, f.FacultyName
            ORDER BY f.FacultyName, p.ProgramName", conn);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new ProgramReportDto
            {
                ProgramName = reader.GetString(reader.GetOrdinal("ProgramName")),
                FacultyName = reader.GetString(reader.GetOrdinal("FacultyName")),
                TotalStudents = reader.GetInt32(reader.GetOrdinal("TotalStudents")),
                ActiveStudents = reader.GetInt32(reader.GetOrdinal("ActiveStudents")),
                AverageCGPA = Convert.ToDouble(reader["AverageCGPA"])
            });
        }
        return list;
    }

    // ═══════════════════════════════════════════════
    // ENROLLMENT REPORT BY SEMESTER
    // ═══════════════════════════════════════════════
    public async Task<List<CourseEnrollmentReportDto>> GetEnrollmentReportAsync(int semesterId)
    {
        var list = new List<CourseEnrollmentReportDto>();
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            SELECT c.CourseCode,
                   c.CourseName,
                   sem.Name AS SemesterName,
                   COUNT(e.EnrollmentId) AS TotalEnrolled,
                   SUM(CASE WHEN e.Status = 'Withdrawn'  THEN 1 ELSE 0 END) AS TotalWithdrawn,
                   SUM(CASE WHEN e.Status = 'Completed'  THEN 1 ELSE 0 END) AS TotalCompleted,
                   ISNULL(AVG(CAST(g.MarksObtained AS FLOAT)), 0) AS AverageMarks
            FROM Courses c
            JOIN Enrollments e  ON c.CourseId   = e.CourseId
            JOIN Semesters sem  ON e.SemesterId = sem.SemesterId
            LEFT JOIN Grades g  ON e.EnrollmentId = g.EnrollmentId
            WHERE e.SemesterId  = @SemId
            GROUP BY c.CourseCode, c.CourseName, sem.Name
            ORDER BY c.CourseCode", conn);

        cmd.Parameters.AddWithValue("@SemId", semesterId);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new CourseEnrollmentReportDto
            {
                CourseCode = reader.GetString(reader.GetOrdinal("CourseCode")),
                CourseName = reader.GetString(reader.GetOrdinal("CourseName")),
                SemesterName = reader.GetString(reader.GetOrdinal("SemesterName")),
                TotalEnrolled = reader.GetInt32(reader.GetOrdinal("TotalEnrolled")),
                TotalWithdrawn = reader.GetInt32(reader.GetOrdinal("TotalWithdrawn")),
                TotalCompleted = reader.GetInt32(reader.GetOrdinal("TotalCompleted")),
                AverageMarks = Convert.ToDouble(reader["AverageMarks"])
            });
        }
        return list;
    }

    // ═══════════════════════════════════════════════
    // ALL STUDENTS REPORT
    // ═══════════════════════════════════════════════
    public async Task<List<StudentReportDto>> GetAllStudentsReportAsync()
    {
        var list = new List<StudentReportDto>();
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            SELECT s.RegNo,
                   s.FirstName + ' ' + s.LastName AS StudentName,
                   p.ProgramName,
                   CAST(s.CGPA AS FLOAT) AS CGPA,
                   s.Status
            FROM Students s
            JOIN Programs p ON s.ProgramId = p.ProgramId
            ORDER BY p.ProgramName, s.FirstName", conn);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new StudentReportDto
            {
                RegNo = reader.GetString(reader.GetOrdinal("RegNo")),
                StudentName = reader.GetString(reader.GetOrdinal("StudentName")),
                ProgramName = reader.GetString(reader.GetOrdinal("ProgramName")),
                CGPA = Convert.ToDouble(reader["CGPA"]),
                Status = reader.GetString(reader.GetOrdinal("Status"))
            });
        }
        return list;
    }
}