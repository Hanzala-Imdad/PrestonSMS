using Microsoft.Extensions.Configuration;
using SMS.App.Database;
using SMS.App.Repositories;
using SMS.App.Services;
using SMS.App.UI;


Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.Title = "Preston University — Student Management System";
Console.Clear();

// Configuration
var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

// Dependencies
var dbHelper = new DatabaseHelper(config);
var studentRepo = new StudentRepository(dbHelper);
var studentService = new StudentService(studentRepo);
var studentMenu = new StudentMenu(studentService);
var courseRepo = new CourseRepository(dbHelper);
var courseService = new CourseService(courseRepo);
var courseMenu = new CourseMenu(courseService);
var enrollRepo = new EnrollmentRepository(dbHelper);
var enrollService = new EnrollmentService(enrollRepo, studentRepo, courseRepo);
var enrollMenu = new EnrollmentMenu(enrollService);
var gradeRepo = new GradeRepository(dbHelper);
var gradeService = new GradeService(gradeRepo, studentRepo, enrollRepo, courseRepo);
var gradeMenu = new GradeMenu(gradeService);

// ═══════════════════════════════════════════════════════════════
//  HEADER
// ═══════════════════════════════════════════════════════════════
Console.ForegroundColor = ConsoleColor.DarkCyan;
Console.WriteLine();
Console.WriteLine("  ╔══════════════════════════════════════════════════════════╗");
Console.WriteLine("  ║                                                          ║");
Console.ForegroundColor = ConsoleColor.White;
Console.WriteLine("  ║          PRESTON UNIVERSITY — ISLAMABAD                  ║");
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("  ║          Student Management System  v1.0                 ║");
Console.ForegroundColor = ConsoleColor.DarkCyan;
Console.WriteLine("  ║                                                          ║");
Console.ForegroundColor = ConsoleColor.Gray;
Console.WriteLine("  ║          Recognized by HEC Pakistan                      ║");
Console.WriteLine("  ║          Islamabad & Kohat Campus                        ║");
Console.ForegroundColor = ConsoleColor.DarkCyan;
Console.WriteLine("  ║                                                          ║");
Console.WriteLine("  ╚══════════════════════════════════════════════════════════╝");
Console.ResetColor();
Console.WriteLine();

// ═══════════════════════════════════════════════════════════════
//  DATABASE CONNECTION
// ═══════════════════════════════════════════════════════════════
Console.Write("  Connecting to database");
for (int i = 0; i < 3; i++) { await Task.Delay(300); Console.Write("."); }

bool connected = await dbHelper.TestConnectionAsync();

if (connected)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(" Connected!");
    Console.ResetColor();
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(" Failed!");
    Console.ResetColor();
    Console.WriteLine("  Please check your connection string in appsettings.json");
    Console.WriteLine("\n  Press any key to exit...");
    Console.ReadKey();
    return;
}

// ═══════════════════════════════════════════════════════════════
//  MAIN MENU
// ═══════════════════════════════════════════════════════════════
while (true)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.DarkCyan;
    Console.WriteLine();
    Console.WriteLine("  ╔══════════════════════════════════════════════════════════╗");
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("  ║          PRESTON UNIVERSITY — ISLAMABAD                  ║");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("  ║          Student Management System  v1.0                 ║");
    Console.ForegroundColor = ConsoleColor.DarkCyan;
    Console.WriteLine("  ╚══════════════════════════════════════════════════════════╝");
    Console.ResetColor();
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("  MAIN MENU");
    Console.ForegroundColor = ConsoleColor.DarkCyan;
    Console.WriteLine("  ──────────────────────────────────────────────────────────");
    Console.ResetColor();
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("     [1]  Student Management");
    Console.WriteLine("     [2]  Course Management");
    Console.WriteLine("     [3]  Enrollment Management");
    Console.WriteLine("     [4]  Grade Management");
    Console.WriteLine("     [5]  Reports");
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("     [0]  Exit");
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
        case '1':
            await studentMenu.ShowAsync();
            break;
        case '2':
            await courseMenu.ShowAsync();
            break;
        case '3':
            await enrollMenu.ShowAsync();
            break;
        case '4':
            await gradeMenu.ShowAsync();
            break;
        case '5':
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n  → Reports            [Coming Soon]");
            Console.ResetColor();
            await Task.Delay(1500);
            break;
        case '0':
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine();
            Console.WriteLine("  ╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("  ║     Thank you for using Preston University SMS!          ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
            return;
        default:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n  Invalid option! Please try again.");
            Console.ResetColor();
            await Task.Delay(1000);
            break;
    }
}