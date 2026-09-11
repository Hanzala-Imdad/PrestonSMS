using Microsoft.Data.SqlClient;
using SMS.App.Database;
using SMS.App.Interfaces;
using SMS.App.Models;
using SMS.App.Models.DTOs;

namespace SMS.App.Repositories;

public class GradeRepository : IGradeRepository
{
    private readonly DatabaseHelper _db;

    public GradeRepository(DatabaseHelper db)
    {
        _db = db;
    }

    // ═══════════════════════════════════════════════
    // GET BY ENROLLMENT ID
    // ═══════════════════════════════════════════════
    public async Task<Grade?> GetByEnrollmentIdAsync(int enrollmentId)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            SELECT g.*, c.CourseName, c.CourseCode, c.CreditHours
            FROM Grades g
            JOIN Enrollments e ON g.EnrollmentId = e.EnrollmentId
            JOIN Courses c     ON e.CourseId     = c.CourseId
            WHERE g.EnrollmentId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", enrollmentId);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
            return MapGrade(reader);

        return null;
    }

    // ═══════════════════════════════════════════════
    // GET BY STUDENT
    // ═══════════════════════════════════════════════
    public async Task<List<Grade>> GetByStudentAsync(int studentId)
    {
        var list = new List<Grade>();
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            SELECT g.*, c.CourseName, c.CourseCode, c.CreditHours
            FROM Grades g
            JOIN Enrollments e ON g.EnrollmentId = e.EnrollmentId
            JOIN Courses c     ON e.CourseId     = c.CourseId
            WHERE e.StudentId = @SId
            ORDER BY c.CourseCode", conn);
        cmd.Parameters.AddWithValue("@SId", studentId);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(MapGrade(reader));

        return list;
    }

    // ═══════════════════════════════════════════════
    // GET BY STUDENT AND SEMESTER
    // ═══════════════════════════════════════════════
    public async Task<List<Grade>> GetByStudentAndSemesterAsync(int studentId, int semesterId)
    {
        var list = new List<Grade>();
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            SELECT g.*, c.CourseName, c.CourseCode, c.CreditHours
            FROM Grades g
            JOIN Enrollments e ON g.EnrollmentId = e.EnrollmentId
            JOIN Courses c     ON e.CourseId     = c.CourseId
            WHERE e.StudentId  = @SId
              AND e.SemesterId = @SemId
            ORDER BY c.CourseCode", conn);
        cmd.Parameters.AddWithValue("@SId", studentId);
        cmd.Parameters.AddWithValue("@SemId", semesterId);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(MapGrade(reader));

        return list;
    }

    // ═══════════════════════════════════════════════
    // ADD GRADE
    // ═══════════════════════════════════════════════
    public async Task<int> AddAsync(Grade grade)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
        INSERT INTO Grades (EnrollmentId, MarksObtained, LetterGrade, GradePoints)
        VALUES (@EnrollId, @Marks, @Letter, @Points);
        SELECT SCOPE_IDENTITY();", conn);

        cmd.Parameters.Add("@EnrollId", System.Data.SqlDbType.Int).Value = grade.EnrollmentId;
        cmd.Parameters.Add("@Marks", System.Data.SqlDbType.Decimal).Value = (decimal)grade.MarksObtained;
        cmd.Parameters.Add("@Letter", System.Data.SqlDbType.NVarChar).Value = grade.LetterGrade;
        cmd.Parameters.Add("@Points", System.Data.SqlDbType.Decimal).Value = (decimal)grade.GradePoints;

        var result = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    // ═══════════════════════════════════════════════
    // UPDATE GRADE
    // ═══════════════════════════════════════════════
    public async Task<bool> UpdateAsync(Grade grade)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            UPDATE Grades SET
                MarksObtained = @Marks,
                LetterGrade   = @Letter,
                GradePoints   = @Points
            WHERE GradeId     = @Id", conn);

        cmd.Parameters.AddWithValue("@Marks", grade.MarksObtained);
        cmd.Parameters.AddWithValue("@Letter", grade.LetterGrade);
        cmd.Parameters.AddWithValue("@Points", grade.GradePoints);
        cmd.Parameters.AddWithValue("@Id", grade.GradeId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // ═══════════════════════════════════════════════
    // CALCULATE SEMESTER GPA
    // Preston: GPA = Sum(GradePoints x CreditHours) / Sum(CreditHours)
    // ═══════════════════════════════════════════════
    public async Task<double> CalculateSemesterGPAAsync(int studentId, int semesterId)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
        SELECT SUM(CAST(g.GradePoints AS FLOAT) * CAST(c.CreditHours AS FLOAT)) AS QualityPoints,
               SUM(c.CreditHours) AS TotalCredits
        FROM Grades g
        JOIN Enrollments e ON g.EnrollmentId = e.EnrollmentId
        JOIN Courses c     ON e.CourseId     = c.CourseId
        WHERE e.StudentId  = @SId
          AND e.SemesterId = @SemId
          AND g.LetterGrade NOT IN ('W', 'I')", conn);
        cmd.Parameters.AddWithValue("@SId", studentId);
        cmd.Parameters.AddWithValue("@SemId", semesterId);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            if (reader.IsDBNull(0)) return 0.0;
            double qualityPoints = Convert.ToDouble(reader[0]);
            double totalCredits = Convert.ToDouble(reader[1]);
            return totalCredits > 0 ? Math.Round(qualityPoints / totalCredits, 2) : 0.0;
        }
        return 0.0;
    }
    // ═══════════════════════════════════════════════
    // CALCULATE CGPA
    // ═══════════════════════════════════════════════
    public async Task<double> CalculateCGPAAsync(int studentId)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
        SELECT SUM(CAST(g.GradePoints AS FLOAT) * CAST(c.CreditHours AS FLOAT)) AS QualityPoints,
               SUM(c.CreditHours) AS TotalCredits
        FROM Grades g
        JOIN Enrollments e ON g.EnrollmentId = e.EnrollmentId
        JOIN Courses c     ON e.CourseId     = c.CourseId
        WHERE e.StudentId = @SId
          AND g.LetterGrade NOT IN ('W', 'I')", conn);
        cmd.Parameters.AddWithValue("@SId", studentId);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            if (reader.IsDBNull(0)) return 0.0;
            double qualityPoints = Convert.ToDouble(reader[0]);
            double totalCredits = Convert.ToDouble(reader[1]);
            return totalCredits > 0 ? Math.Round(qualityPoints / totalCredits, 2) : 0.0;
        }
        return 0.0;
    }
    // ═══════════════════════════════════════════════
    // GET TRANSCRIPT
    // ═══════════════════════════════════════════════
    public async Task<TranscriptDto> GetTranscriptAsync(int studentId)
    {
        await using var conn = await _db.GetOpenConnectionAsync();
        var cmd = new SqlCommand(@"
            SELECT s.RegNo, s.FirstName + ' ' + s.LastName AS StudentName,
                   p.ProgramName, cam.CampusName,
                   sem.Name AS SemesterName,
                   c.CourseCode, c.CourseName, c.CreditHours,
                   g.MarksObtained, g.LetterGrade, g.GradePoints
            FROM Students s
            JOIN Programs p    ON s.ProgramId  = p.ProgramId
            JOIN Campuses cam  ON s.CampusId   = cam.CampusId
            JOIN Enrollments e ON s.StudentId  = e.StudentId
            JOIN Semesters sem ON e.SemesterId = sem.SemesterId
            JOIN Courses c     ON e.CourseId   = c.CourseId
            LEFT JOIN Grades g ON e.EnrollmentId = g.EnrollmentId
            WHERE s.StudentId  = @SId
            ORDER BY sem.Name, c.CourseCode", conn);
        cmd.Parameters.AddWithValue("@SId", studentId);

        var transcript = new TranscriptDto();
        var semesterDict = new Dictionary<string, SemesterResult>();

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            transcript.RegNo = reader.GetString(reader.GetOrdinal("RegNo"));
            transcript.StudentName = reader.GetString(reader.GetOrdinal("StudentName"));
            transcript.ProgramName = reader.GetString(reader.GetOrdinal("ProgramName"));
            transcript.CampusName = reader.GetString(reader.GetOrdinal("CampusName"));

            var semName = reader.GetString(reader.GetOrdinal("SemesterName"));
            if (!semesterDict.ContainsKey(semName))
                semesterDict[semName] = new SemesterResult { SemesterName = semName };

            var courseResult = new CourseResult
            {
                CourseCode = reader.GetString(reader.GetOrdinal("CourseCode")),
                CourseName = reader.GetString(reader.GetOrdinal("CourseName")),
                CreditHours = reader.GetInt32(reader.GetOrdinal("CreditHours")),
                MarksObtained = reader.IsDBNull(reader.GetOrdinal("MarksObtained")) ? 0
                                : (double)reader.GetDecimal(reader.GetOrdinal("MarksObtained")),
                LetterGrade = reader.IsDBNull(reader.GetOrdinal("LetterGrade")) ? "-"
                                : reader.GetString(reader.GetOrdinal("LetterGrade")),
                GradePoints = reader.IsDBNull(reader.GetOrdinal("GradePoints")) ? 0
                                : (double)reader.GetDecimal(reader.GetOrdinal("GradePoints"))
            };

            semesterDict[semName].Courses.Add(courseResult);
        }

        // Calculate semester GPAs
        foreach (var sem in semesterDict.Values)
        {
            int totalCr = sem.Courses.Sum(c => c.CreditHours);
            double qp = sem.Courses.Sum(c => c.GradePoints * c.CreditHours);
            sem.CreditHoursAttempted = totalCr;
            sem.CreditHoursEarned = sem.Courses
                .Where(c => c.LetterGrade != "F" && c.LetterGrade != "W")
                .Sum(c => c.CreditHours);
            sem.SemesterGPA = totalCr > 0 ? Math.Round(qp / totalCr, 2) : 0;
        }

        transcript.SemesterResults = semesterDict.Values.ToList();
        transcript.CGPA = await CalculateCGPAAsync(studentId);
        transcript.TotalCreditHoursEarned = transcript.SemesterResults
            .Sum(s => s.CreditHoursEarned);

        return transcript;
    }

    // ═══════════════════════════════════════════════
    // MAPPER
    // ═══════════════════════════════════════════════
    private static Grade MapGrade(SqlDataReader r) => new()
    {
        GradeId = r.GetInt32(r.GetOrdinal("GradeId")),
        EnrollmentId = r.GetInt32(r.GetOrdinal("EnrollmentId")),
        MarksObtained = Convert.ToDouble(r.GetDecimal(r.GetOrdinal("MarksObtained"))),
        LetterGrade = r.GetString(r.GetOrdinal("LetterGrade")),
        GradePoints = Convert.ToDouble(r.GetDecimal(r.GetOrdinal("GradePoints"))),
        GradedAt = r.GetDateTime(r.GetOrdinal("GradedAt")),
        CourseName = r.IsDBNull(r.GetOrdinal("CourseName")) ? null : r.GetString(r.GetOrdinal("CourseName")),
        CourseCode = r.IsDBNull(r.GetOrdinal("CourseCode")) ? null : r.GetString(r.GetOrdinal("CourseCode")),
        CreditHours = r.IsDBNull(r.GetOrdinal("CreditHours")) ? null : Convert.ToInt32(r.GetValue(r.GetOrdinal("CreditHours")))
    };
}