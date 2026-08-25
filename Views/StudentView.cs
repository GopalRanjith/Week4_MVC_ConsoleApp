using Week4_MVC_ConsoleApp.Models;

namespace Week4_MVC_ConsoleApp.Views;

public class StudentView
{
    public void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("===== STUDENT MANAGEMENT =====");
        Console.WriteLine("1. Add Student");
        Console.WriteLine("2. View All Students");
        Console.WriteLine("3. View Student By Id");
        Console.WriteLine("4. Update Student");
        Console.WriteLine("5. Delete Student");
        Console.WriteLine("6. View Transaction History");
        Console.WriteLine("7. Exit");
        Console.Write("Enter your choice: ");
    }
    public void PrintTransactionHistory(List<string> history)
    {
        Console.WriteLine();
        Console.WriteLine("===== TRANSACTION HISTORY =====");

        if (history.Count == 0)
        {
            Console.WriteLine("No transactions found.");
            return;
        }

        foreach (var transaction in history)
        {
            Console.WriteLine(transaction);
        }
    }

    public void PrintStudents(List<Student> students)
    {
        Console.WriteLine();
        Console.WriteLine(
            "ID\tName\t\tAge\tRoll Number\tEmail");

        Console.WriteLine(
            "------------------------------------------------------------");

        foreach (var student in students)
        {
            Console.WriteLine(
                $"{student.Id}\t" +
                $"{student.Name}\t\t" +
                $"{student.Age}\t" +
                $"{student.RollNumber}\t\t" +
                $"{student.Email}");
        }
    }

    public Student PromptForStudent()
    {
        Console.Write("Enter Id: ");
        int id = int.Parse(Console.ReadLine()!);

        Console.Write("Enter Name: ");
        string name = Console.ReadLine()!;

        Console.Write("Enter Age: ");
        int age = int.Parse(Console.ReadLine()!);

        Console.Write("Enter Roll Number: ");
        string rollNumber = Console.ReadLine()!;

        Console.Write("Enter Email: ");
        string email = Console.ReadLine()!;

        return new Student
        {
            Id = id,
            Name = name,
            Age = age,
            RollNumber = rollNumber,
            Email = email
        };
    }

    public void ShowMessage(string message)
    {
        Console.WriteLine();
        Console.WriteLine(message);
    }
}