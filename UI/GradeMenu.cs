using SMS.App.Exceptions;
using SMS.App.Interfaces;

namespace SMS.App.UI;

public class GradeMenu
{
    private readonly IGradeService _gradeService;

    public GradeMenu(IGradeService gradeService)
    {
        _gradeService = gradeService;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            Console.Clear();
            PrintHeader();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  GRADE MANAGEMENT");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ──────────────────────────────────────────────────────────");
            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("     [1]  Add / Update Grade");
            Console.WriteLine("     [2]  View Semester GPA");
            Console.WriteLine("     [3]  View CGPA");
            Console.WriteLine("     [4]  View Full Transcript");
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
                case '1': await AddGradeAsync(); break;
                case '2': await ViewSemesterGPAAsync(); break;
                case '3': await ViewCGPAAsync(); break;
                case '4': await ViewTranscriptAsync(); break;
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
    // ADD GRADE
    // ═══════════════════════════════════════════════
    private async Task AddGradeAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  ADD / UPDATE GRADE");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write("  Student RegNo        : ");
        var regNo = Console.ReadLine()?.Trim() ?? "";

        Console.Write("  Course Code          : ");
        var courseCode = Console.ReadLine()?.Trim().ToUpper() ?? "";

        // Semester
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

        Console.Write("  Marks (0-100)        : ");
        if (!double.TryParse(Console.ReadLine(), out double marks))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("  Invalid marks!");
            Console.ResetColor();
            Console.ReadKey();
            return;
        }

        // Preview grade
        var (letter, points) = SMS.App.Models.Grade.Calculate(marks);
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ── Grade Preview ───────────────────────────────────────");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"  Marks        : {marks}");
        Console.ForegroundColor = points >= 3.0 ? ConsoleColor.Green :
                                  points >= 2.0 ? ConsoleColor.Yellow : ConsoleColor.Red;
        Console.WriteLine($"  Letter Grade : {letter}");
        Console.WriteLine($"  Grade Points : {points}");
        Console.ResetColor();
        Console.WriteLine();
        Console.Write("  Confirm? (Y/N): ");
        var confirm = Console.ReadKey(true);
        Console.WriteLine();

        if (confirm.KeyChar != 'Y' && confirm.KeyChar != 'y')
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  Operation cancelled.");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("  Press any key to continue...");
            Console.ReadKey();
            return;
        }

        try
        {
            Console.WriteLine();
            Console.Write("  Saving grade");
            for (int i = 0; i < 3; i++) { await Task.Delay(200); Console.Write("."); }

            await _gradeService.AddGradeAsync(regNo, courseCode, semesterId, marks);

            Console.WriteLine();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  ╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("  ║  Grade saved successfully!                               ║");
            Console.WriteLine($"  ║  {regNo} — {courseCode} — {letter} ({points}){new string(' ', 30 - regNo.Length - courseCode.Length)}║");
            Console.WriteLine("  ╚══════════════════════════════════════════════════════════╝");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  Error: {ex.Message}");
            Console.ResetColor();
        }

        Console.WriteLine();
        Console.WriteLine("  Press any key to continue...");
        Console.ReadKey();
    }

    // ═══════════════════════════════════════════════
    // VIEW SEMESTER GPA
    // ═══════════════════════════════════════════════
    private async Task ViewSemesterGPAAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  SEMESTER GPA");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write("  Student RegNo: ");
        var regNo = Console.ReadLine()?.Trim() ?? "";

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

        try
        {
            double gpa = await _gradeService.GetSemesterGPAAsync(regNo, semesterId);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ──────────────────────────────────────────────────────────");
            Console.ResetColor();
            Console.ForegroundColor = gpa >= 3.0 ? ConsoleColor.Green :
                                      gpa >= 2.0 ? ConsoleColor.Yellow : ConsoleColor.Red;
            Console.WriteLine($"  Semester GPA : {gpa:F2} / 4.00");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ──────────────────────────────────────────────────────────");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  Error: {ex.Message}");
            Console.ResetColor();
        }

        Console.WriteLine();
        Console.WriteLine("  Press any key to continue...");
        Console.ReadKey();
    }

    // ═══════════════════════════════════════════════
    // VIEW CGPA
    // ═══════════════════════════════════════════════
    private async Task ViewCGPAAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  CGPA");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write("  Student RegNo: ");
        var regNo = Console.ReadLine()?.Trim() ?? "";

        try
        {
            double cgpa = await _gradeService.GetCGPAAsync(regNo);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ──────────────────────────────────────────────────────────");
            Console.ResetColor();
            Console.ForegroundColor = cgpa >= 3.0 ? ConsoleColor.Green :
                                      cgpa >= 2.0 ? ConsoleColor.Yellow : ConsoleColor.Red;
            Console.WriteLine($"  CGPA         : {cgpa:F2} / 4.00");
            Console.ResetColor();
            Console.ForegroundColor = cgpa >= 2.0 ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine($"  Standing     : {(cgpa >= 2.0 ? "Good Standing" : "⚠ Academic Warning")}");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ──────────────────────────────────────────────────────────");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  Error: {ex.Message}");
            Console.ResetColor();
        }

        Console.WriteLine();
        Console.WriteLine("  Press any key to continue...");
        Console.ReadKey();
    }

    // ═══════════════════════════════════════════════
    // VIEW TRANSCRIPT
    // ═══════════════════════════════════════════════
    private async Task ViewTranscriptAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  STUDENT TRANSCRIPT");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write("  Student RegNo: ");
        var regNo = Console.ReadLine()?.Trim() ?? "";

        try
        {
            var transcript = await _gradeService.GetTranscriptAsync(regNo);

            Console.Clear();
            PrintHeader();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("  ║                    OFFICIAL TRANSCRIPT                   ║");
            Console.WriteLine("  ╠══════════════════════════════════════════════════════════╣");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  ║  Student  : {transcript.StudentName,-44}║");
            Console.WriteLine($"  ║  Reg No   : {transcript.RegNo,-44}║");
            Console.WriteLine($"  ║  Program  : {transcript.ProgramName,-44}║");
            Console.WriteLine($"  ║  Campus   : {transcript.CampusName,-44}║");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ╚══════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            foreach (var sem in transcript.SemesterResults)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"  {sem.SemesterName}");
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine($"  {"─────────────────────────────────────────────────────────"}");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"  {"Code",-12} {"Course Name",-30} {"Cr",-4} {"Marks",-7} {"Grade",-6} {"Points"}");
                Console.ResetColor();

                foreach (var c in sem.Courses)
                {
                    Console.ForegroundColor = c.LetterGrade == "F" ? ConsoleColor.Red :
                                              c.LetterGrade == "A" ? ConsoleColor.Green :
                                              ConsoleColor.White;
                    Console.WriteLine($"  {c.CourseCode,-12} {c.CourseName,-30} {c.CreditHours,-4} {c.MarksObtained,-7:F1} {c.LetterGrade,-6} {c.GradePoints}");
                }

                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine($"  Semester GPA: {sem.SemesterGPA:F2}  |  Credits: {sem.CreditHoursAttempted}");
                Console.WriteLine();
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ══════════════════════════════════════════════════════════");
            Console.ResetColor();
            Console.ForegroundColor = transcript.CGPA >= 2.0 ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine($"  CGPA: {transcript.CGPA:F2} / 4.00  |  Credits Earned: {transcript.TotalCreditHoursEarned}");
            Console.WriteLine($"  Academic Standing: {transcript.AcademicStanding}");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ══════════════════════════════════════════════════════════");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  Error: {ex.Message}");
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
        Console.WriteLine("  ║          PRESTON UNIVERSITY — Grade Management           ║");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ╚══════════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
    }
}