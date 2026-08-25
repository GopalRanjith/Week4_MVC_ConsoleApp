using Week4_MVC_ConsoleApp.Models;

namespace Week4_MVC_ConsoleApp.Services;

public interface ITeacherService
{
    bool AddTeacher(Teacher teacher);

    List<Teacher> GetAll();

    Teacher? GetById(int id);

    bool UpdateTeacher(Teacher teacher);

    bool DeleteTeacher(int id);
}   