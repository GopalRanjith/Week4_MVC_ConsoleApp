namespace Week4_MVC_ConsoleApp.Models;

public class Student
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    private int _age;

    public int Age
    {
        get => _age;
        set
        {
            if (value < 5 || value > 100)
            {
                throw new ArgumentException("Age must be between 5 and 100.");
            }

            _age = value;
        }
    }

    public string RollNumber { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}