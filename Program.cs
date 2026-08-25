using Microsoft.Extensions.DependencyInjection;
using Week4_MVC_ConsoleApp.Controllers;
using Week4_MVC_ConsoleApp.Data;
using Week4_MVC_ConsoleApp.Models;
using Week4_MVC_ConsoleApp.Services;
using Week4_MVC_ConsoleApp.Views;




// ========================================
// Task 4.1 - Model Validation
// ========================================

Console.WriteLine("===== TASK 4.1 =====");

var testStudent = new Student
{
    Id = 1,
    Name = "Ranjith",
    Age = 20,
    RollNumber = "ST001",
    Email = "ranjith@example.com"
};

Console.WriteLine(
    $"Student: {testStudent.Name}, Age: {testStudent.Age}");

try
{
    testStudent.Age = 120;
}
catch (ArgumentException ex)
{
    Console.WriteLine(
        $"Validation failed: {ex.Message}");
}


// ========================================
// Task 4.2 - Repository
// ========================================

Console.WriteLine("\n===== TASK 4.2 =====");

var repository = new InMemoryRepository<Student>();

repository.Add(new Student
{
    Id = 1,
    Name = "Ranjith",
    Age = 25,
    RollNumber = "ST001",
    Email = "ranjith@example.com"
});

repository.Add(new Student
{
    Id = 2,
    Name = "Arun",
    Age = 24,
    RollNumber = "ST002",
    Email = "arun@example.com"
});

repository.Add(new Student
{
    Id = 3,
    Name = "Shivani",
    Age = 23,
    RollNumber = "ST003",
    Email = "shivani@example.com"
});

Console.WriteLine("All Students:");

foreach (var student in repository.GetAll())
{
    Console.WriteLine(
        $"{student.Id} - {student.Name} - " +
        $"{student.Age} - {student.RollNumber}");
}


// ========================================
// Task 4.3 + 4.4 - Student Service
// ========================================

Console.WriteLine("\n===== TASK 4.3 / 4.4 =====");

var serviceRepository = new InMemoryRepository<Student>();

IStudentService studentService =
    new StudentService(serviceRepository);


// ========================================
// Add Student - Success
// ========================================

var newStudent = new Student
{
    Id = 1,
    Name = "Kumar",
    Age = 22,
    RollNumber = "ST101",
    Email = "kumar@example.com"
};

bool addResult =
    studentService.AddStudent(newStudent);

Console.WriteLine(
    $"Add Student: {addResult}");


// ========================================
// Add Student - Duplicate Roll Number
// ========================================

var duplicateStudent = new Student
{
    Id = 2,
    Name = "Another Student",
    Age = 23,
    RollNumber = "ST101",
    Email = "another@example.com"
};

bool duplicateResult =
    studentService.AddStudent(duplicateStudent);

Console.WriteLine(
    $"Add Duplicate Roll Number: {duplicateResult}");


// ========================================
// Add Student - Empty Name
// ========================================

var invalidStudent = new Student
{
    Id = 3,
    Name = "",
    Age = 21,
    RollNumber = "ST103",
    Email = "invalid@example.com"
};

bool invalidAddResult =
    studentService.AddStudent(invalidStudent);

Console.WriteLine(
    $"Add Empty Name: {invalidAddResult}");


// ========================================
// GetAll
// ========================================

Console.WriteLine("\nGetAll:");

var students = studentService.GetAll();

foreach (var student in students)
{
    Console.WriteLine(
        $"{student.Id} - {student.Name} - " +
        $"{student.RollNumber}");
}


// ========================================
// GetById - Existing Student
// ========================================

Console.WriteLine("\nGetById - Existing:");

var foundStudent =
    studentService.GetById(1);

if (foundStudent != null)
{
    Console.WriteLine(
        $"Found: {foundStudent.Name}");
}
else
{
    Console.WriteLine("Student not found.");
}


// ========================================
// GetById - Non-existing Student
// ========================================

Console.WriteLine("\nGetById - Non-existing:");

var missingStudent =
    studentService.GetById(99);

if (missingStudent != null)
{
    Console.WriteLine(
        $"Found: {missingStudent.Name}");
}
else
{
    Console.WriteLine(
        "Student not found. Returned null.");
}


// ========================================
// Update - Success
// ========================================

var updatedStudent = new Student
{
    Id = 1,
    Name = "Kumar Updated",
    Age = 23,
    RollNumber = "ST101",
    Email = "updated@example.com"
};

bool updateResult =
    studentService.UpdateStudent(updatedStudent);

Console.WriteLine(
    $"\nUpdate Student: {updateResult}");


// ========================================
// Update - Non-existing Student
// ========================================

var nonExistingStudent = new Student
{
    Id = 99,
    Name = "Unknown",
    Age = 25,
    RollNumber = "ST999",
    Email = "unknown@example.com"
};

bool failedUpdateResult =
    studentService.UpdateStudent(nonExistingStudent);

Console.WriteLine(
    $"Update Non-existing Student: {failedUpdateResult}");


// ========================================
// Delete - Success
// ========================================

bool deleteResult =
    studentService.DeleteStudent(1);

Console.WriteLine(
    $"\nDelete Student: {deleteResult}");


// ========================================
// Delete - Non-existing Student
// ========================================

bool failedDeleteResult =
    studentService.DeleteStudent(99);

Console.WriteLine(
    $"Delete Non-existing Student: {failedDeleteResult}");

// ========================================
// Task 4.5 - Student View
// ========================================

Console.WriteLine("\n===== TASK 4.5 =====");

var view = new StudentView();


// Test ShowMenu()

view.ShowMenu();


// Create students specifically for View testing

var viewStudents = new List<Student>
{
    new Student
    {
        Id = 1,
        Name = "Ranjith",
        Age = 25,
        RollNumber = "ST001",
        Email = "ranjith@example.com"
    },

    new Student
    {
        Id = 2,
        Name = "Arun",
        Age = 24,
        RollNumber = "ST002",
        Email = "arun@example.com"
    },

    new Student
    {
        Id = 3,
        Name = "Shivani",
        Age = 23,
        RollNumber = "ST003",
        Email = "shivani@example.com"
    }
};


// Test PrintStudents()

view.PrintStudents(viewStudents);


// Test ShowMessage()

view.ShowMessage(
    "Student View is working successfully.");

// Task 4.6 - Controller

var controllerRepository =
    new InMemoryRepository<Student>();

var controllerService =
    new StudentService(controllerRepository);

var controllerView =
    new StudentView();

var studentController =
    new StudentController(
        controllerService,
        controllerView);

studentController.Run();

// ========================================
// Task 4.7 - Manual Dependency Injection
// ========================================

// Change ONLY this line to swap the repository.
IRepository<Student> manualRepository =
    new SecondInMemoryRepository();

var manualService =
    new StudentService(manualRepository);

var manualView =
    new StudentView();

var manualController =
    new StudentController(
        manualService,
        manualView);

manualController.Run();
// ========================================
// Task 4.8 - Microsoft DI Container
// ========================================

var services = new ServiceCollection();

// ----------------------------------------
// Student DI Registration
// ----------------------------------------

services.AddSingleton<
    IRepository<Student>,
    InMemoryRepository<Student>>();

services.AddTransient<
    IStudentService,
    StudentService>();

services.AddTransient<StudentView>();

services.AddTransient<StudentController>();


// ----------------------------------------
// Task 4.10 - Teacher DI Registration
// ----------------------------------------

services.AddSingleton<
    IRepository<Teacher>,
    InMemoryRepository<Teacher>>();

services.AddTransient<
    ITeacherService,
    TeacherService>();

services.AddTransient<TeacherView>();

services.AddTransient<TeacherController>();


// ----------------------------------------
// Build DI Container
// ----------------------------------------

var serviceProvider =
    services.BuildServiceProvider();


// ========================================
// Task 4.9 - Transaction Log Test
// ========================================

var logRepository =
    new InMemoryRepository<Student>();

var logService =
    new StudentService(logRepository);

var logStudent = new Student
{
    Id = 101,
    Name = "Log Test Student",
    Age = 25,
    RollNumber = "LOG101",
    Email = "log@example.com"
};

logService.AddStudent(logStudent);

var logUpdatedStudent = new Student
{
    Id = 101,
    Name = "Updated Log Student",
    Age = 26,
    RollNumber = "LOG101",
    Email = "updatedlog@example.com"
};

logService.UpdateStudent(logUpdatedStudent);

logService.DeleteStudent(101);

var transactionHistory =
    logService.GetTransactionHistory();

Console.WriteLine("\n===== TASK 4.9 TEST =====");

foreach (var transaction in transactionHistory)
{
    Console.WriteLine(transaction);
}


// ========================================
// Task 4.10 - Entity Selection
// ========================================

var studentControllerFinal =
    serviceProvider.GetRequiredService<StudentController>();

var teacherControllerFinal =
    serviceProvider.GetRequiredService<TeacherController>();

bool applicationRunning = true;

while (applicationRunning)
{
    Console.WriteLine();
    Console.WriteLine("===== SCHOOL MANAGEMENT =====");
    Console.WriteLine("1. Student Management");
    Console.WriteLine("2. Teacher Management");
    Console.WriteLine("3. Exit");
    Console.Write("Enter your choice: ");

    string entityChoice =
        Console.ReadLine() ?? string.Empty;

    switch (entityChoice)
    {
        case "1":
            studentControllerFinal.Run();
            break;

        case "2":
            teacherControllerFinal.Run();
            break;

        case "3":
            applicationRunning = false;
            Console.WriteLine("Application closed.");
            break;

        default:
            Console.WriteLine("Invalid choice.");
            break;
    }
}