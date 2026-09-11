using SMS.App.Exceptions;
using SMS.App.Interfaces;
using SMS.App.Models;

namespace SMS.App.UI;

public class CourseMenu
{
    private readonly ICourseService _courseService;

    public CourseMenu(ICourseService courseService)
    {
        _courseService = courseService;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            Console.Clear();
            PrintHeader();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  COURSE MANAGEMENT");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ──────────────────────────────────────────────────────────");
            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("     [1]  Add New Course");
            Console.WriteLine("     [2]  View All Courses");
            Console.WriteLine("     [3]  Search Course");
            Console.WriteLine("     [4]  Update Course");
            Console.WriteLine("     [5]  Delete Course");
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
                case '1': await AddCourseAsync(); break;
                case '2': await ViewAllCoursesAsync(); break;
                case '3': await SearchCourseAsync(); break;
                case '4': await UpdateCourseAsync(); break;
                case '5': await DeleteCourseAsync(); break;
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
    // ADD COURSE
    // ═══════════════════════════════════════════════
    private async Task AddCourseAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  ADD NEW COURSE");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();

        var course = new Course();

        Console.Write("  Course Code (e.g. CS-301): ");
        course.CourseCode = Console.ReadLine()?.Trim().ToUpper() ?? "";

        Console.Write("  Course Name               : ");
        course.CourseName = Console.ReadLine()?.Trim() ?? "";

        Console.Write("  Credit Hours              : ");
        if (int.TryParse(Console.ReadLine(), out int credits))
            course.CreditHours = credits;

        Console.Write("  Semester No (1-8)         : ");
        if (int.TryParse(Console.ReadLine(), out int semNo))
            course.SemesterNo = semNo;

        // Course Type
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ── Course Type ─────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine("     [1] General Education");
        Console.WriteLine("     [2] Core");
        Console.WriteLine("     [3] Elective");
        Console.WriteLine("     [4] Project");
        Console.WriteLine("     [5] Internship");
        Console.Write("  Select: ");
        var typeKey = Console.ReadKey(true);
        course.CourseType = typeKey.KeyChar switch
        {
            '1' => CourseType.GeneralEducation,
            '2' => CourseType.Core,
            '3' => CourseType.Elective,
            '4' => CourseType.Project,
            '5' => CourseType.Internship,
            _ => CourseType.Core
        };
        Console.WriteLine();

        // Program
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ── Program ─────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine("     [1] BSCS");
        Console.WriteLine("     [2] BBA");
        Console.WriteLine("     [3] BS Psychology");
        Console.WriteLine("     [4] BS Economics");
        Console.Write("  Select: ");
        var progKey = Console.ReadKey(true);
        course.ProgramId = progKey.KeyChar switch
        {
            '1' => 1,
            '2' => 3,
            '3' => 6,
            '4' => 7,
            _ => 1
        };
        Console.WriteLine();

        try
        {
            Console.WriteLine();
            Console.Write("  Saving course");
            for (int i = 0; i < 3; i++) { await Task.Delay(200); Console.Write("."); }

            await _courseService.AddCourseAsync(course);

            Console.WriteLine();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  ╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine($"  ║  Course added successfully!                              ║");
            Console.WriteLine($"  ║  Code: {course.CourseCode,-49}║");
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
    // VIEW ALL COURSES
    // ═══════════════════════════════════════════════
    private async Task ViewAllCoursesAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  ALL COURSES");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();

        var courses = await _courseService.GetAllCoursesAsync();

        if (courses.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  No courses found.");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"  {"Code",-12} {"Course Name",-35} {"Credits",-8} {"Type",-20} {"Sem"}");
            Console.WriteLine($"  {"────────────",-12} {"───────────────────────────────────",-35} {"───────",-8} {"────────────────────",-20} {"───"}");
            Console.ResetColor();

            foreach (var c in courses)
            {
                Console.ForegroundColor = c.IsActive ? ConsoleColor.White : ConsoleColor.DarkGray;
                Console.WriteLine($"  {c.CourseCode,-12} {c.CourseName,-35} {c.CreditHours,-8} {c.CourseType,-20} {c.SemesterNo}");
            }

            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"  Total: {courses.Count} course(s)");
            Console.ResetColor();
        }

        Console.WriteLine();
        Console.WriteLine("  Press any key to continue...");
        Console.ReadKey();
    }

    // ═══════════════════════════════════════════════
    // SEARCH COURSE
    // ═══════════════════════════════════════════════
    private async Task SearchCourseAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  SEARCH COURSE");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();
        Console.Write("  Enter Course Code (e.g. CS-301): ");
        var code = Console.ReadLine()?.Trim().ToUpper() ?? "";

        try
        {
            var course = await _courseService.GetCourseAsync(code);
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ──────────────────────────────────────────────────────────");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  Code        : {course!.CourseCode}");
            Console.WriteLine($"  Name        : {course.CourseName}");
            Console.WriteLine($"  Credit Hours: {course.CreditHours}");
            Console.WriteLine($"  Type        : {course.CourseType}");
            Console.WriteLine($"  Semester    : {course.SemesterNo}");
            Console.WriteLine($"  Status      : {(course.IsActive ? "Active" : "Inactive")}");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ──────────────────────────────────────────────────────────");
            Console.ResetColor();
        }
        catch (CourseNotFoundException)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  Course '{code}' not found!");
            Console.ResetColor();
        }

        Console.WriteLine();
        Console.WriteLine("  Press any key to continue...");
        Console.ReadKey();
    }

    // ═══════════════════════════════════════════════
    // UPDATE COURSE
    // ═══════════════════════════════════════════════
    private async Task UpdateCourseAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  UPDATE COURSE");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();
        Console.Write("  Enter Course Code: ");
        var code = Console.ReadLine()?.Trim().ToUpper() ?? "";

        try
        {
            var course = await _courseService.GetCourseAsync(code);
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  Course: {course!.CourseName}");
            Console.ResetColor();
            Console.WriteLine();

            Console.Write($"  Course Name [{course.CourseName}]: ");
            var name = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(name)) course.CourseName = name;

            Console.Write($"  Credit Hours [{course.CreditHours}]: ");
            var cr = Console.ReadLine()?.Trim();
            if (int.TryParse(cr, out int newCr)) course.CreditHours = newCr;

            Console.Write($"  Semester No [{course.SemesterNo}]: ");
            var sn = Console.ReadLine()?.Trim();
            if (int.TryParse(sn, out int newSn)) course.SemesterNo = newSn;

            await _courseService.UpdateCourseAsync(course);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  Course updated successfully!");
            Console.ResetColor();
        }
        catch (CourseNotFoundException)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  Course '{code}' not found!");
            Console.ResetColor();
        }

        Console.WriteLine();
        Console.WriteLine("  Press any key to continue...");
        Console.ReadKey();
    }

    // ═══════════════════════════════════════════════
    // DELETE COURSE
    // ═══════════════════════════════════════════════
    private async Task DeleteCourseAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  DELETE COURSE");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();
        Console.Write("  Enter Course Code: ");
        var code = Console.ReadLine()?.Trim().ToUpper() ?? "";

        try
        {
            var course = await _courseService.GetCourseAsync(code);
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  Course: {course!.CourseName} ({course.CourseCode})");
            Console.WriteLine();
            Console.Write("  Are you sure? (Y/N): ");
            Console.ResetColor();

            var confirm = Console.ReadKey(true);
            Console.WriteLine();

            if (confirm.KeyChar == 'Y' || confirm.KeyChar == 'y')
            {
                await _courseService.DeleteCourseAsync(code);
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("  Course deleted successfully!");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  Operation cancelled.");
                Console.ResetColor();
            }
        }
        catch (CourseNotFoundException)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  Course '{code}' not found!");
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
        Console.WriteLine("  ║          PRESTON UNIVERSITY — Course Management          ║");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ╚══════════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
    }
}