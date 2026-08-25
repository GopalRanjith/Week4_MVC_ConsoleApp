namespace Week4_MVC_ConsoleApp.Data;

public class InMemoryRepository<T> : IRepository<T>
{
    private readonly List<T> _items = new();

    public void Add(T entity)
    {
        _items.Add(entity);
    }

    public List<T> GetAll()
    {
        return new List<T>(_items);
    }

    public T? GetById(int id)
    {
        var property = typeof(T).GetProperty("Id");

        return _items.FirstOrDefault(item =>
        {
            var value = property?.GetValue(item);
            return value is int itemId && itemId == id;
        });
    }

    public void Update(T entity)
    {
        var property = typeof(T).GetProperty("Id");

        var idValue = property?.GetValue(entity);

        if (idValue is not int id)
        {
            return;
        }

        var existingItem = GetById(id);

        if (existingItem == null)
        {
            return;
        }

        var index = _items.IndexOf(existingItem);

        _items[index] = entity;
    }

    public void Delete(int id)
    {
        var existingItem = GetById(id);

        if (existingItem != null)
        {
            _items.Remove(existingItem);
        }
    }
}