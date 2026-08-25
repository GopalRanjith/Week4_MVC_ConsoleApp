using Week4_MVC_ConsoleApp.Data;
using Week4_MVC_ConsoleApp.Models;

namespace Week4_MVC_ConsoleApp.Services;

public class StudentService : IStudentService
{
    private readonly IRepository<Student> _repository;

    // Private history keeps the transaction log encapsulated.
    private readonly List<string> _transactionHistory = new();

    public StudentService(IRepository<Student> repository)
    {
        _repository = repository;
    }

    public bool AddStudent(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.Name))
        {
            return false;
        }

        var existingStudent = _repository.GetAll()
            .FirstOrDefault(s =>
                s.RollNumber == student.RollNumber);

        if (existingStudent != null)
        {
            return false;
        }

        _repository.Add(student);

        _transactionHistory.Add(
            $"ADD - Student Id: {student.Id}, Name: {student.Name}");

        return true;
    }

    public List<Student> GetAll()
    {
        return _repository.GetAll();
    }

    public Student? GetById(int id)
    {
        return _repository.GetById(id);
    }

    public bool UpdateStudent(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.Name))
        {
            return false;
        }

        var existingStudent = _repository.GetById(student.Id);

        if (existingStudent == null)
        {
            return false;
        }

        var duplicateRollNumber = _repository.GetAll()
            .Any(s =>
                s.RollNumber == student.RollNumber &&
                s.Id != student.Id);

        if (duplicateRollNumber)
        {
            return false;
        }

        _repository.Update(student);

        _transactionHistory.Add(
            $"UPDATE - Student Id: {student.Id}, Name: {student.Name}");

        return true;
    }

    public bool DeleteStudent(int id)
    {
        var student = _repository.GetById(id);

        if (student == null)
        {
            return false;
        }

        _repository.Delete(id);

        _transactionHistory.Add(
            $"DELETE - Student Id: {id}, Name: {student.Name}");

        return true;
    }

    public List<string> GetTransactionHistory()
    {
        return new List<string>(_transactionHistory);
    }
}