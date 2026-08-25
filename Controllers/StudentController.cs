using Week4_MVC_ConsoleApp.Models;
using Week4_MVC_ConsoleApp.Services;
using Week4_MVC_ConsoleApp.Views;

namespace Week4_MVC_ConsoleApp.Controllers;

public class StudentController
{
    private readonly IStudentService _studentService;
    private readonly StudentView _studentView;

    public StudentController(
        IStudentService studentService,
        StudentView studentView)
    {
        _studentService = studentService;
        _studentView = studentView;
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            _studentView.ShowMenu();

            string choice = Console.ReadLine() ?? string.Empty;

            switch (choice)
            {
                case "1":
                    AddStudent();
                    break;

                case "2":
                    ShowAllStudents();
                    break;

                case "3":
                    ShowStudentById();
                    break;

                case "4":
                    UpdateStudent();
                    break;

                case "5":
                    DeleteStudent();
                    break;

                case "6":
                    ShowTransactionHistory();
                    break;

                case "7":
                    running = false;
                    _studentView.ShowMessage(
                        "Exiting application.");
                    break;

                default:
                    _studentView.ShowMessage(
                        "Invalid choice.");
                    break;
            }
        }
    }
    private void ShowTransactionHistory()
    {
        var transactionHistory =
            _studentService.GetTransactionHistory();

        _studentView.PrintTransactionHistory(
            transactionHistory);
    }

    private void AddStudent()
    {
        try
        {
            var inputStudent = _studentView.PromptForStudent();

            bool addSuccessful =
                _studentService.AddStudent(inputStudent);

            if (addSuccessful)
            {
                _studentView.ShowMessage(
                    "Student added successfully.");
            }
            else
            {
                _studentView.ShowMessage(
                    "Student could not be added.");
            }
        }
        catch (ArgumentException ex)
        {
            _studentView.ShowMessage(
                $"Validation failed: {ex.Message}");
        }
    }

    private void ShowAllStudents()
    {
        var allStudents = _studentService.GetAll();

        _studentView.PrintStudents(allStudents);
    }

    private void ShowStudentById()
    {
        Console.Write("Enter Student Id: ");

        if (!int.TryParse(Console.ReadLine(), out int searchId))
        {
            _studentView.ShowMessage("Invalid Id.");
            return;
        }

        var searchedStudent =
            _studentService.GetById(searchId);

        if (searchedStudent == null)
        {
            _studentView.ShowMessage(
                "Student not found.");
            return;
        }

        _studentView.PrintStudents(
            new List<Student> { searchedStudent });
    }

    private void UpdateStudent()
    {
        try
        {
            var updatedInput =
                _studentView.PromptForStudent();

            bool updateSuccessful =
                _studentService.UpdateStudent(updatedInput);

            if (updateSuccessful)
            {
                _studentView.ShowMessage(
                    "Student updated successfully.");
            }
            else
            {
                _studentView.ShowMessage(
                    "Student could not be updated.");
            }
        }
        catch (ArgumentException ex)
        {
            _studentView.ShowMessage(
                $"Validation failed: {ex.Message}");
        }
    }

    private void DeleteStudent()
    {
        Console.Write("Enter Student Id: ");

        if (!int.TryParse(Console.ReadLine(), out int deleteId))
        {
            _studentView.ShowMessage("Invalid Id.");
            return;
        }

        bool deleteSuccessful =
            _studentService.DeleteStudent(deleteId);

        if (deleteSuccessful)
        {
            _studentView.ShowMessage(
                "Student deleted successfully.");
        }
        else
        {
            _studentView.ShowMessage(
                "Student not found.");
        }
    }
}