using Week4_MVC_ConsoleApp.Models;

namespace Week4_MVC_ConsoleApp.Views;

public class TeacherView
{
    public void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("===== TEACHER MANAGEMENT =====");
        Console.WriteLine("1. Add Teacher");
        Console.WriteLine("2. View All Teachers");
        Console.WriteLine("3. View Teacher By Id");
        Console.WriteLine("4. Update Teacher");
        Console.WriteLine("5. Delete Teacher");
        Console.WriteLine("6. Exit");
        Console.Write("Enter your choice: ");
    }

    public void PrintTeachers(List<Teacher> teachers)
    {
        Console.WriteLine();
        Console.WriteLine(
            "ID\tName\t\tEmail\t\t\tDesignation");

        Console.WriteLine(
            "------------------------------------------------------------");

        foreach (var teacher in teachers)
        {
            Console.WriteLine(
                $"{teacher.Id}\t" +
                $"{teacher.Name}\t\t" +
                $"{teacher.Email}\t\t" +
                $"{teacher.Designation}");
        }
    }

    public Teacher PromptForTeacher()
    {
        Console.Write("Enter Id: ");
        int id = int.Parse(Console.ReadLine()!);

        Console.Write("Enter Name: ");
        string name = Console.ReadLine()!;

        Console.Write("Enter Email: ");
        string email = Console.ReadLine()!;

        Console.Write("Enter Designation: ");
        string designation = Console.ReadLine()!;

        return new Teacher
        {
            Id = id,
            Name = name,
            Email = email,
            Designation = designation
        };
    }

    public void ShowMessage(string message)
    {
        Console.WriteLine();
        Console.WriteLine(message);
    }
}