namespace StudentManagementCRUD;

/// <summary>Provides validated CRUD operations for student records.</summary>
public class StudentManager
{
    private readonly List<Student> _students = new();
    private readonly FileLogger _logger;

    public StudentManager(FileLogger logger)
    {
        _logger = logger;
    }

    public bool AddStudent(Student student)
    {
        ValidateStudent(student);
        if (_students.Any(s => s.StudentId == student.StudentId))
            throw new ArgumentException("A student with this ID already exists.");

        _students.Add(student);
        _logger.Log($"Created student record. ID={student.StudentId}, Name={student.Name}");
        return true;
    }

    public Student? GetStudent(int studentId) =>
        _students.FirstOrDefault(s => s.StudentId == studentId);

    public IReadOnlyList<Student> GetAllStudents() => _students.AsReadOnly();

    public bool UpdateStudent(int studentId, string name, int age, string course)
    {
        Student? student = GetStudent(studentId);
        if (student is null) return false;

        var updated = new Student { StudentId = studentId, Name = name, Age = age, Course = course };
        ValidateStudent(updated);

        student.Name = updated.Name;
        student.Age = updated.Age;
        student.Course = updated.Course;
        _logger.Log($"Updated student record. ID={studentId}");
        return true;
    }

    public bool DeleteStudent(int studentId)
    {
        Student? student = GetStudent(studentId);
        if (student is null) return false;

        _students.Remove(student);
        _logger.Log($"Deleted student record. ID={studentId}, Name={student.Name}");
        return true;
    }

    private static void ValidateStudent(Student student)
    {
        if (student.StudentId <= 0)
            throw new ArgumentException("Student ID must be a positive number.");
        if (string.IsNullOrWhiteSpace(student.Name))
            throw new ArgumentException("Student name cannot be empty.");
        if (student.Age < 1 || student.Age > 120)
            throw new ArgumentException("Age must be between 1 and 120.");
        if (string.IsNullOrWhiteSpace(student.Course))
            throw new ArgumentException("Course cannot be empty.");
    }
}
