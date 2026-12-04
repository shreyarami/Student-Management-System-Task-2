namespace StudentManagementCRUD;

/// <summary>Represents one student record.</summary>
public class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Course { get; set; } = string.Empty;

    public override string ToString() =>
        $"ID: {StudentId} | Name: {Name} | Age: {Age} | Course: {Course}";
}
