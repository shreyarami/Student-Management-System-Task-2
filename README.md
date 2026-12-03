# Student Management System (C# CRUD Console Application)

## Overview
This .NET 8 console application manages student records using an in-memory `List<Student>`. Each record contains a student ID, name, age, and course.

## Requirements
- .NET 8 SDK
- Windows, macOS, or Linux terminal

## Run the application
1. Extract the ZIP folder.
2. Open a terminal in the `StudentManagementCRUD` project folder (the folder containing the `.csproj` file).
3. Run:
   ```bash
   dotnet build
   dotnet run
   ```

## Menu functionality
- **Create:** Add a student with ID, name, age, and course.
- **Read:** View all students or search by student ID.
- **Update:** Change a student's name, age, and course using the ID.
- **Delete:** Remove a student record using the ID.
- **Exit:** Close the application.

## Validation and error handling
The application rejects non-positive or duplicate student IDs, blank names or course names, and ages outside 1–120. It handles invalid menu choices and invalid numeric input, reports missing records, and catches input/validation and unexpected runtime errors so the menu can continue.

## File-based logging
The `FileLogger` class appends timestamped create, update, delete, validation-error, and unexpected-error entries to `student-management.log` in the current working directory. Logging I/O errors are handled without terminating the application.

## Source files
- `Program.cs` — menu and user interaction
- `Student.cs` — student data model
- `StudentManager.cs` — CRUD operations and validation
- `FileLogger.cs` — file-based logging
- `StudentManagementCRUD.csproj` — .NET project configuration

## Sample manual test cases
1. Add ID `101`, name `Asha`, age `20`, course `BCA`; confirm success.
2. Add ID `101` again; confirm duplicate-ID validation.
3. Search for ID `101`; confirm the record is displayed.
4. Update ID `101` with a new course; view it to confirm the change.
5. Delete ID `101`; search again and confirm it is not found.
6. Enter age `0`, a blank name, or a non-numeric ID; confirm validation messages.
7. Open `student-management.log`; confirm timestamped activity entries are present.

## Storage note
Records are held in memory as requested, so they are reset when the program exits. The log file remains on disk.
