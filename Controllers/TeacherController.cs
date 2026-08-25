using Week4_MVC_ConsoleApp.Services;
using Week4_MVC_ConsoleApp.Views;

namespace Week4_MVC_ConsoleApp.Controllers;

public class TeacherController
{
    private readonly ITeacherService _teacherService;
    private readonly TeacherView _teacherView;

    public TeacherController(
        ITeacherService teacherService,
        TeacherView teacherView)
    {
        _teacherService = teacherService;
        _teacherView = teacherView;
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            _teacherView.ShowMenu();

            string choice =
                Console.ReadLine() ?? string.Empty;

            switch (choice)
            {
                case "1":
                    AddTeacher();
                    break;

                case "2":
                    ShowAllTeachers();
                    break;

                case "3":
                    ShowTeacherById();
                    break;

                case "4":
                    UpdateTeacher();
                    break;

                case "5":
                    DeleteTeacher();
                    break;

                case "6":
                    running = false;
                    break;

                default:
                    _teacherView.ShowMessage(
                        "Invalid choice.");
                    break;
            }
        }
    }

    private void AddTeacher()
    {
        try
        {
            var newTeacher =
                _teacherView.PromptForTeacher();

            bool success =
                _teacherService.AddTeacher(newTeacher);

            _teacherView.ShowMessage(
                success
                    ? "Teacher added successfully."
                    : "Teacher could not be added.");
        }
        catch (ArgumentException ex)
        {
            _teacherView.ShowMessage(
                $"Validation failed: {ex.Message}");
        }
    }

    private void ShowAllTeachers()
    {
        var teachers =
            _teacherService.GetAll();

        _teacherView.PrintTeachers(teachers);
    }

    private void ShowTeacherById()
    {
        Console.Write("Enter Teacher Id: ");

        if (!int.TryParse(
                Console.ReadLine(),
                out int teacherId))
        {
            _teacherView.ShowMessage(
                "Invalid Id.");

            return;
        }

        var teacher =
            _teacherService.GetById(teacherId);

        if (teacher == null)
        {
            _teacherView.ShowMessage(
                "Teacher not found.");

            return;
        }

        _teacherView.PrintTeachers(
            new List<Models.Teacher> { teacher });
    }

    private void UpdateTeacher()
    {
        try
        {
            var teacherToUpdate =
                _teacherView.PromptForTeacher();

            bool success =
                _teacherService.UpdateTeacher(
                    teacherToUpdate);

            _teacherView.ShowMessage(
                success
                    ? "Teacher updated successfully."
                    : "Teacher could not be updated.");
        }
        catch (ArgumentException ex)
        {
            _teacherView.ShowMessage(
                $"Validation failed: {ex.Message}");
        }
    }

    private void DeleteTeacher()
    {
        Console.Write("Enter Teacher Id: ");

        if (!int.TryParse(
                Console.ReadLine(),
                out int teacherId))
        {
            _teacherView.ShowMessage(
                "Invalid Id.");

            return;
        }

        bool success =
            _teacherService.DeleteTeacher(teacherId);

        _teacherView.ShowMessage(
            success
                ? "Teacher deleted successfully."
                : "Teacher not found.");
    }
}