using SMS.App.Exceptions;
using SMS.App.Interfaces;
using SMS.App.Models;

namespace SMS.App.UI;

public class StudentMenu
{
    private readonly IStudentService _studentService;

    public StudentMenu(IStudentService studentService)
    {
        _studentService = studentService;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            Console.Clear();
            PrintHeader();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  STUDENT MANAGEMENT");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ──────────────────────────────────────────────────────────");
            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("     [1]  Add New Student");
            Console.WriteLine("     [2]  View All Students");
            Console.WriteLine("     [3]  Search Student");
            Console.WriteLine("     [4]  Update Student");
            Console.WriteLine("     [5]  Delete Student");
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
                case '1': await AddStudentAsync(); break;
                case '2': await ViewAllStudentsAsync(); break;
                case '3': await SearchStudentAsync(); break;
                case '4': await UpdateStudentAsync(); break;
                case '5': await DeleteStudentAsync(); break;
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
    // ADD STUDENT
    // ═══════════════════════════════════════════════
    private async Task AddStudentAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  ADD NEW STUDENT");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();

        var student = new Student();

        Console.Write("  First Name     : ");
        student.FirstName = Console.ReadLine()?.Trim() ?? "";

        Console.Write("  Last Name      : ");
        student.LastName = Console.ReadLine()?.Trim() ?? "";

        Console.Write("  Email          : ");
        student.Email = Console.ReadLine()?.Trim() ?? "";

        Console.Write("  Phone          : ");
        student.Phone = Console.ReadLine()?.Trim() ?? "";

        Console.Write("  CNIC (13 digits): ");
        student.CNIC = Console.ReadLine()?.Trim() ?? "";

        Console.Write("  Date of Birth (DD-MM-YYYY): ");
        var dobStr = Console.ReadLine()?.Trim() ?? "";
        if (DateTime.TryParseExact(dobStr, "dd-MM-yyyy",
            null, System.Globalization.DateTimeStyles.None, out var dob))
            student.DateOfBirth = dob;

        // Program select
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ── Select Program ──────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine("     [1] BSCS   — Bachelor of Computer Science");
        Console.WriteLine("     [2] BBA    — Bachelor of Business Administration");
        Console.WriteLine("     [3] BSPSYC — Bachelor of Psychology");
        Console.WriteLine("     [4] BSECO  — Bachelor of Economics");
        Console.Write("  Select: ");
        var prog = Console.ReadKey(true);
        student.ProgramId = prog.KeyChar switch
        {
            '1' => 1,
            '2' => 3,
            '3' => 6,
            '4' => 7,
            _ => 1
        };
        Console.WriteLine();

        // Campus select
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ── Select Campus ───────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine("     [1] Islamabad Campus");
        Console.WriteLine("     [2] Kohat Campus");
        Console.Write("  Select: ");
        var camp = Console.ReadKey(true);
        student.CampusId = camp.KeyChar == '2' ? 2 : 1;
        Console.WriteLine();

        try
        {
            Console.WriteLine();
            Console.Write("  Saving student");
            for (int i = 0; i < 3; i++) { await Task.Delay(200); Console.Write("."); }

            string regNo = await _studentService.AddStudentAsync(student);

            Console.WriteLine();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  ╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine($"  ║  Student added successfully!                             ║");
            Console.WriteLine($"  ║  Registration No: {regNo,-38}║");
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
    // VIEW ALL STUDENTS
    // ═══════════════════════════════════════════════
    private async Task ViewAllStudentsAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  ALL STUDENTS");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();

        var students = await _studentService.GetAllStudentsAsync();

        if (students.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  No students found.");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"  {"RegNo",-20} {"Name",-25} {"Email",-30} {"CGPA",-6} {"Status"}");
            Console.WriteLine($"  {"─────────────────────",-20} {"─────────────────────────",-25} {"──────────────────────────────",-30} {"────",-6} {"──────"}");
            Console.ResetColor();

            foreach (var s in students)
            {
                Console.ForegroundColor = s.Status == StudentStatus.Active
                    ? ConsoleColor.White : ConsoleColor.DarkGray;
                Console.WriteLine($"  {s.RegNo,-20} {s.FullName,-25} {s.Email,-30} {s.CGPA,-6:F2} {s.Status}");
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
    // SEARCH STUDENT
    // ═══════════════════════════════════════════════
    private async Task SearchStudentAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  SEARCH STUDENT");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();
        Console.Write("  Enter Name / RegNo / CNIC: ");
        var keyword = Console.ReadLine()?.Trim() ?? "";

        try
        {
            var results = await _studentService.SearchStudentsAsync(keyword);

            Console.WriteLine();
            if (results.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  No students found.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine($"  {"RegNo",-20} {"Name",-25} {"CGPA",-6} {"Status"}");
                Console.WriteLine($"  {"─────────────────────",-20} {"─────────────────────────",-25} {"────",-6} {"──────"}");
                Console.ResetColor();

                foreach (var s in results)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine($"  {s.RegNo,-20} {s.FullName,-25} {s.CGPA,-6:F2} {s.Status}");
                    Console.ResetColor();
                }
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine($"  Found: {results.Count} student(s)");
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
    // UPDATE STUDENT
    // ═══════════════════════════════════════════════
    private async Task UpdateStudentAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  UPDATE STUDENT");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();
        Console.Write("  Enter RegNo: ");
        var regNo = Console.ReadLine()?.Trim() ?? "";

        try
        {
            var student = await _studentService.GetStudentAsync(regNo);
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  Student: {student!.FullName}");
            Console.ResetColor();
            Console.WriteLine();

            Console.Write($"  First Name [{student.FirstName}]: ");
            var first = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(first)) student.FirstName = first;

            Console.Write($"  Last Name [{student.LastName}]: ");
            var last = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(last)) student.LastName = last;

            Console.Write($"  Email [{student.Email}]: ");
            var email = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(email)) student.Email = email;

            Console.Write($"  Phone [{student.Phone}]: ");
            var phone = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(phone)) student.Phone = phone;

            await _studentService.UpdateStudentAsync(student);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  Student updated successfully!");
            Console.ResetColor();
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
    // DELETE STUDENT
    // ═══════════════════════════════════════════════
    private async Task DeleteStudentAsync()
    {
        Console.Clear();
        PrintHeader();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  DELETE STUDENT");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ──────────────────────────────────────────────────────────");
        Console.ResetColor();
        Console.WriteLine();
        Console.Write("  Enter RegNo: ");
        var regNo = Console.ReadLine()?.Trim() ?? "";

        try
        {
            var student = await _studentService.GetStudentAsync(regNo);
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  Student: {student!.FullName} ({student.RegNo})");
            Console.WriteLine();
            Console.Write("  Are you sure? (Y/N): ");
            Console.ResetColor();

            var confirm = Console.ReadKey(true);
            Console.WriteLine();

            if (confirm.KeyChar == 'Y' || confirm.KeyChar == 'y')
            {
                await _studentService.DeleteStudentAsync(regNo);
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("  Student deleted successfully!");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  Operation cancelled.");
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
    // HEADER
    // ═══════════════════════════════════════════════
    private static void PrintHeader()
    {
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine();
        Console.WriteLine("  ╔══════════════════════════════════════════════════════════╗");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("  ║          PRESTON UNIVERSITY — Student Management         ║");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  ╚══════════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
    }
}