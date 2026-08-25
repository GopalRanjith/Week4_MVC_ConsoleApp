using Week4_MVC_ConsoleApp.Models;

namespace Week4_MVC_ConsoleApp.Services;

public interface IStudentService
{
    bool AddStudent(Student student);

    List<Student> GetAll();

    Student? GetById(int id);

    bool UpdateStudent(Student student);

    bool DeleteStudent(int id);

    List<string> GetTransactionHistory();
}