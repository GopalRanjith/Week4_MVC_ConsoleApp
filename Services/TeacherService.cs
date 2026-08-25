using Week4_MVC_ConsoleApp.Data;
using Week4_MVC_ConsoleApp.Models;

namespace Week4_MVC_ConsoleApp.Services;

public class TeacherService : ITeacherService
{
    private readonly IRepository<Teacher> _repository;

    public TeacherService(IRepository<Teacher> repository)
    {
        _repository = repository;
    }

    public bool AddTeacher(Teacher teacher)
    {
        if (string.IsNullOrWhiteSpace(teacher.Name))
        {
            return false;
        }

        var existingTeacher = _repository.GetAll()
            .FirstOrDefault(t => t.Id == teacher.Id);

        if (existingTeacher != null)
        {
            return false;
        }

        _repository.Add(teacher);

        return true;
    }

    public List<Teacher> GetAll()
    {
        return _repository.GetAll();
    }

    public Teacher? GetById(int id)
    {
        return _repository.GetById(id);
    }

    public bool UpdateTeacher(Teacher teacher)
    {
        if (string.IsNullOrWhiteSpace(teacher.Name))
        {
            return false;
        }

        var existingTeacher =
            _repository.GetById(teacher.Id);

        if (existingTeacher == null)
        {
            return false;
        }

        _repository.Update(teacher);

        return true;
    }

    public bool DeleteTeacher(int id)
    {
        var existingTeacher =
            _repository.GetById(id);

        if (existingTeacher == null)
        {
            return false;
        }

        _repository.Delete(id);

        return true;
    }
}