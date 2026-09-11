using SMS.App.Exceptions;
using SMS.App.Interfaces;
using SMS.App.Models;

namespace SMS.App.UI;

public class EnrollmentMenu
{
    private readonly IEnrollmentService _enrollService;

    public EnrollmentMenu(IEnrollmentService enrollService)
    {
        _enrollService = enrollService;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            Console.Clear();
            PrintHeader();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ENROLLMENT MANAGEMENT");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ──────────────────────────────────────────────────────────");
            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("     [1]  Enroll Student in Course");
            Console.WriteLine("     [2]  View Student Enrollments");
            Console.WriteLine("     [3]  Withdraw Student from Course");
            Console.WriteLine("     [4]  View Course Enrollments");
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
                case '1': await EnrollStudentAsync(); break;
                case '2': await ViewStudentEnrollmentsAsync(); break;
                case '3': await WithdrawStudentAsync(); break;
                case '4': await ViewCourseEnrollmentsAsync(); break;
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
    // ENROLL STUDENT
    // ═══════════════════════════════════════════════
    private async Task EnrollStudentAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  ENROLL STUDENT IN COURSE");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write("  Student RegNo       : ");
        var regNo = Console.ReadLine()?.Trim() ?? "";

        Console.Write("  Course Code         : ");
        var courseCode = Console.ReadLine()?.Trim().ToUpper() ?? "";

        // Semester select
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ── Select Semester ─────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine("     [1] Fall 2023");
        Console.WriteLine("     [2] Spring 2024");
        Console.WriteLine("     [3] Fall 2024");
        Console.WriteLine("     [4] Spring 2025");
        Console.WriteLine("     [5] Fall 2025");
        Console.WriteLine("     [6] Spring 2026  ← Active");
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
            Console.WriteLine();
            Console.Write("  Enrolling");
            for (int i = 0; i < 3; i++) { await Task.Delay(200); Console.Write("."); }

            await _enrollService.EnrollStudentAsync(regNo, courseCode, semesterId);

            Console.WriteLine();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  ╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("  ║  Student enrolled successfully!                          ║");
            Console.WriteLine($"  ║  {regNo} → {courseCode,-48}║");
            Console.WriteLine("  ╚══════════════════════════════════════════════════════════╝");
            Console.ResetColor();
        }
        catch (DuplicateEnrollmentException ex)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  Error: {ex.Message}");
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
    // VIEW STUDENT ENROLLMENTS
    // ═══════════════════════════════════════════════
    private async Task ViewStudentEnrollmentsAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  STUDENT ENROLLMENTS");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write("  Student RegNo: ");
        var regNo = Console.ReadLine()?.Trim() ?? "";

        try
        {
            var enrollments = await _enrollService.GetStudentEnrollmentsAsync(regNo);

            Console.WriteLine();
            if (enrollments.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  No enrollments found.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine($"  {"Code",-12} {"Course Name",-35} {"Semester",-15} {"Credits",-8} {"Status"}");
                Console.WriteLine($"  {"────────────",-12} {"───────────────────────────────────",-35} {"───────────────",-15} {"───────",-8} {"──────"}");
                Console.ResetColor();

                foreach (var e in enrollments)
                {
                    var color = e.Status switch
                    {
                        EnrollmentStatus.Enrolled => ConsoleColor.White,
                        EnrollmentStatus.Completed => ConsoleColor.Green,
                        EnrollmentStatus.Withdrawn => ConsoleColor.DarkGray,
                        _ => ConsoleColor.Yellow
                    };
                    Console.ForegroundColor = color;
                    Console.WriteLine($"  {e.CourseCode,-12} {e.CourseName,-35} {e.SemesterName,-15} {e.CreditHours,-8} {e.Status}");
                }

                Console.ResetColor();
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine($"  Total: {enrollments.Count} enrollment(s)");
                Console.ResetColor();
            }
        }
        catch (StudentNotFoundException)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  Student '{regNo}' not found!");
            Console.ResetColor();
        }

        Console.WriteLine();
        Console.WriteLine("  Press any key to continue...");
        Console.ReadKey();
    }

    // ═══════════════════════════════════════════════
    // WITHDRAW STUDENT
    // ═══════════════════════════════════════════════
    private async Task WithdrawStudentAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  WITHDRAW STUDENT FROM COURSE");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write("  Student RegNo : ");
        var regNo = Console.ReadLine()?.Trim() ?? "";

        Console.Write("  Course Code   : ");
        var courseCode = Console.ReadLine()?.Trim().ToUpper() ?? "";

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
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("  Are you sure you want to withdraw? (Y/N): ");
            Console.ResetColor();
            var confirm = Console.ReadKey(true);
            Console.WriteLine();

            if (confirm.KeyChar == 'Y' || confirm.KeyChar == 'y')
            {
                await _enrollService.WithdrawStudentAsync(regNo, courseCode, semesterId);
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("  Student withdrawn successfully!");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  Operation cancelled.");
                Console.ResetColor();
            }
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
    // VIEW COURSE ENROLLMENTS
    // ═══════════════════════════════════════════════
    private async Task ViewCourseEnrollmentsAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  COURSE ENROLLMENTS");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write("  Course Code: ");
        var courseCode = Console.ReadLine()?.Trim().ToUpper() ?? "";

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
            var enrollments = await _enrollService.GetCourseEnrollmentsAsync(courseCode, semesterId);

            Console.WriteLine();
            if (enrollments.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  No students enrolled in this course.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine($"  {"RegNo",-20} {"Student Name",-30} {"Status"}");
                Console.WriteLine($"  {"────────────────────",-20} {"──────────────────────────────",-30} {"──────"}");
                Console.ResetColor();

                foreach (var e in enrollments)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine($"  {e.StudentName,-20} {e.StudentName,-30} {e.Status}");
                }

                Console.ResetColor();
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine($"  Total enrolled: {enrollments.Count} student(s)");
                Console.ResetColor();
            }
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
        Console.WriteLine("  ║          PRESTON UNIVERSITY — Enrollment Management      ║");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ╚══════════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
    }
}