using SMS.App.Services;

namespace SMS.App.UI;

public class ReportMenu
{
    private readonly ReportService _reportService;

    public ReportMenu(ReportService reportService)
    {
        _reportService = reportService;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            Console.Clear();
            PrintHeader();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  REPORTS");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ──────────────────────────────────────────────────────────");
            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("     [1]  Academic Warning Students (CGPA below 2.0)");
            Console.WriteLine("     [2]  All Students Report");
            Console.WriteLine("     [3]  Program Wise Report");
            Console.WriteLine("     [4]  Course Enrollment Report");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("     [0]  Back to Main Menu");
            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ──────────────────────────────────────────────────────────");
            Console.ResetColor();
            Console.Write("  Select option: ");

            var key = Console.ReadKey(true);
            Console.WriteLine();

            switch (key.KeyChar)
            {
                case '1': await AcademicWarningReportAsync(); break;
                case '2': await AllStudentsReportAsync(); break;
                case '3': await ProgramReportAsync(); break;
                case '4': await EnrollmentReportAsync(); break;
                case '0': return;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("  Invalid option!");
                    Console.ResetColor();
                    await Task.Delay(1000);
                    break;
            }
        }
    }

    // ═══════════════════════════════════════════════
    // ACADEMIC WARNING REPORT
    // ═══════════════════════════════════════════════
    private async Task AcademicWarningReportAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  ACADEMIC WARNING — Students below CGPA 2.0");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();

        var students = await _reportService.GetAcademicWarningStudentsAsync();

        if (students.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  ✅ No students on academic warning!");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"  {"RegNo",-20} {"Name",-25} {"Program",-20} {"CGPA",-6} {"Status"}");
            Console.WriteLine($"  {"────────────────────",-20} {"─────────────────────────",-25} {"────────────────────",-20} {"────",-6} {"──────"}");
            Console.ResetColor();

            foreach (var s in students)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  {s.RegNo,-20} {s.StudentName,-25} {s.ProgramName,-20} {s.CGPA,-6:F2} {s.Status}");
            }

            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ⚠ Total students on warning: {students.Count}");
            Console.ResetColor();
        }

        Console.WriteLine();
        Console.WriteLine("  Press any key to continue...");
        Console.ReadKey();
    }

    // ═══════════════════════════════════════════════
    // ALL STUDENTS REPORT
    // ═══════════════════════════════════════════════
    private async Task AllStudentsReportAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  ALL STUDENTS REPORT");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();

        var students = await _reportService.GetAllStudentsReportAsync();

        if (students.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  No students found.");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"  {"RegNo",-20} {"Name",-25} {"Program",-20} {"CGPA",-6} {"Standing"}");
            Console.WriteLine($"  {"────────────────────",-20} {"─────────────────────────",-25} {"────────────────────",-20} {"────",-6} {"────────"}");
            Console.ResetColor();

            foreach (var s in students)
            {
                Console.ForegroundColor = s.CGPA >= 3.0 ? ConsoleColor.Green :
                                          s.CGPA >= 2.0 ? ConsoleColor.White :
                                          ConsoleColor.Red;
                Console.WriteLine($"  {s.RegNo,-20} {s.StudentName,-25} {s.ProgramName,-20} {s.CGPA,-6:F2} {s.AcademicStanding}");
            }

            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"  Total: {students.Count} student(s)");
            Console.ResetColor();
        }

        Console.WriteLine();
        Console.WriteLine("  Press any key to continue...");
        Console.ReadKey();
    }

    // ═══════════════════════════════════════════════
    // PROGRAM REPORT
    // ═══════════════════════════════════════════════
    private async Task ProgramReportAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  PROGRAM WISE REPORT");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();

        var programs = await _reportService.GetProgramReportAsync();

        if (programs.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  No data found.");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"  {"Program",-35} {"Faculty",-20} {"Total",-7} {"Active",-7} {"Avg CGPA"}");
            Console.WriteLine($"  {"───────────────────────────────────",-35} {"────────────────────",-20} {"─────",-7} {"──────",-7} {"────────"}");
            Console.ResetColor();

            string lastFaculty = "";
            foreach (var p in programs)
            {
                if (p.FacultyName != lastFaculty)
                {
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"  {p.FacultyName}");
                    Console.ResetColor();
                    lastFaculty = p.FacultyName;
                }
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"  {p.ProgramName,-35} {"",-20} {p.TotalStudents,-7} {p.ActiveStudents,-7} {p.AverageCGPA:F2}");
            }

            Console.ResetColor();
        }

        Console.WriteLine();
        Console.WriteLine("  Press any key to continue...");
        Console.ReadKey();
    }

    // ═══════════════════════════════════════════════
    // ENROLLMENT REPORT
    // ═══════════════════════════════════════════════
    private async Task EnrollmentReportAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  COURSE ENROLLMENT REPORT");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ── Select Semester ─────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine("     [1] Fall 2023    [2] Spring 2024");
        Console.WriteLine("     [3] Fall 2024    [4] Spring 2025");
        Console.WriteLine("     [5] Fall 2025    [6] Spring 2026");
        Console.Write("  Select: ");
        var semKey = Console.ReadKey(true);
        int semesterId = semKey.KeyChar switch
        {
            '1' => 1,
            '2' => 2,
            '3' => 3,
            '4' => 4,
            '5' => 5,
            '6' => 6,
            _ => 6
        };
        Console.WriteLine();
        Console.WriteLine();

        var report = await _reportService.GetEnrollmentReportAsync(semesterId);

        if (report.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  No enrollments found for this semester.");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"  {"Code",-12} {"Course Name",-30} {"Enrolled",-10} {"Completed",-10} {"Withdrawn",-10} {"Avg Marks"}");
            Console.WriteLine($"  {"────────────",-12} {"──────────────────────────────",-30} {"────────",-10} {"─────────",-10} {"─────────",-10} {"─────────"}");
            Console.ResetColor();

            foreach (var r in report)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"  {r.CourseCode,-12} {r.CourseName,-30} {r.TotalEnrolled,-10} {r.TotalCompleted,-10} {r.TotalWithdrawn,-10} {r.AverageMarks:F1}");
            }

            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"  Total courses: {report.Count}");
            Console.ResetColor();
        }

        Console.WriteLine();
        Console.WriteLine("  Press any key to continue...");
        Console.ReadKey();
    }

    // ═══════════════════════════════════════════════
    // HEADER
    // ═══════════════════════════════════════════════
    private static void PrintHeader()
    {
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine();
        Console.WriteLine("  ╔══════════════════════════════════════════════════════════╗");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("  ║          PRESTON UNIVERSITY — Reports                    ║");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ╚══════════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
    }
}