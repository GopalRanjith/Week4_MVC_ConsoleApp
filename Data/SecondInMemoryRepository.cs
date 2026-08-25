using Week4_MVC_ConsoleApp.Models;

namespace Week4_MVC_ConsoleApp.Data;

public class SecondInMemoryRepository : IRepository<Student>
{
    private readonly List<Student> _students = new();

    public void Add(Student entity)
    {
        _students.Add(entity);
    }

    public List<Student> GetAll()
    {
        return new List<Student>(_students);
    }

    public Student? GetById(int id)
    {
        return _students.FirstOrDefault(student => student.Id == id);
    }

    public void Update(Student entity)
    {
        var existingStudent = GetById(entity.Id);

        if (existingStudent == null)
        {
            return;
        }

        var index = _students.IndexOf(existingStudent);

        _students[index] = entity;
    }

    public void Delete(int id)
    {
        var existingStudent = GetById(id);

        if (existingStudent != null)
        {
            _students.Remove(existingStudent);
        }
    }
}