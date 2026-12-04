namespace StudentManagementCRUD;

internal class Program
{
    private static void Main()
    {
        var logger = new FileLogger();
        var manager = new StudentManager(logger);
        Console.WriteLine("=== Student Management System ===");

        bool running = true;
        while (running)
        {
            Console.WriteLine("\n1. Add student  2. View all  3. Search by ID");
            Console.WriteLine("4. Update student  5. Delete student  0. Exit");
            Console.Write("Choose an option: ");
            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1": AddStudent(manager); break;
                    case "2": ViewAll(manager); break;
                    case "3": SearchStudent(manager); break;
                    case "4": UpdateStudent(manager); break;
                    case "5": DeleteStudent(manager); break;
                    case "0": running = false; Console.WriteLine("Goodbye!"); break;
                    default: Console.WriteLine("Invalid option. Please choose again."); break;
                }
            }
            catch (ArgumentException ex)
            {
                logger.Log($"Validation/input error: {ex.Message}");
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                logger.Log($"Unexpected error: {ex}");
                Console.WriteLine("An unexpected error occurred. Please try again.");
            }
        }
    }

    private static void AddStudent(StudentManager manager)
    {
        var student = ReadStudentDetails(includeId: true);
        manager.AddStudent(student);
        Console.WriteLine("Student added successfully.");
    }

    private static void ViewAll(StudentManager manager)
    {
        var students = manager.GetAllStudents();
        if (students.Count == 0) { Console.WriteLine("No student records found."); return; }
        foreach (Student student in students) Console.WriteLine(student);
    }

    private static void SearchStudent(StudentManager manager)
    {
        int id = ReadPositiveId();
        Student? student = manager.GetStudent(id);
        Console.WriteLine(student is null ? "Student not found." : student.ToString());
    }

    private static void UpdateStudent(StudentManager manager)
    {
        int id = ReadPositiveId();
        Console.Write("New name: ");
        string name = Console.ReadLine() ?? "";
        int age = ReadAge();
        Console.Write("New course: ");
        string course = Console.ReadLine() ?? "";

        Console.WriteLine(manager.UpdateStudent(id, name, age, course)
            ? "Student updated successfully." : "Student not found.");
    }

    private static void DeleteStudent(StudentManager manager)
    {
        int id = ReadPositiveId();
        Console.WriteLine(manager.DeleteStudent(id)
            ? "Student deleted successfully." : "Student not found.");
    }

    private static Student ReadStudentDetails(bool includeId)
    {
        int id = includeId ? ReadPositiveId() : 0;
        Console.Write("Name: ");
        string name = Console.ReadLine() ?? "";
        int age = ReadAge();
        Console.Write("Course: ");
        string course = Console.ReadLine() ?? "";
        return new Student { StudentId = id, Name = name, Age = age, Course = course };
    }

    private static int ReadPositiveId()
    {
        Console.Write("Student ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
            throw new ArgumentException("Enter a valid positive numeric student ID.");
        return id;
    }

    private static int ReadAge()
    {
        Console.Write("Age: ");
        if (!int.TryParse(Console.ReadLine(), out int age) || age < 1 || age > 120)
            throw new ArgumentException("Enter a valid age between 1 and 120.");
        return age;
    }
}
