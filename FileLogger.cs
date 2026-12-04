namespace StudentManagementCRUD;

/// <summary>Writes application activity and errors to a text log.</summary>
public class FileLogger
{
    private readonly string _logFilePath;

    public FileLogger(string logFilePath = "student-management.log")
    {
        _logFilePath = logFilePath;
    }

    public void Log(string message)
    {
        try
        {
            string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";
            File.AppendAllText(_logFilePath, entry);
        }
        catch (IOException ex)
        {
            // Logging failure should not crash the student-management application.
            Console.WriteLine($"Warning: Could not write to log file: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Warning: Log file access denied: {ex.Message}");
        }
    }
}
