namespace Week4_MVC_ConsoleApp.Data;

public interface IRepository<T>
{
    void Add(T entity);

    List<T> GetAll();

    T? GetById(int id);

    void Update(T entity);

    void Delete(int id);
}