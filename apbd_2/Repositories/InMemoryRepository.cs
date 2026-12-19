using apbd_2.Models;

namespace apbd_2.Repositories;

public class InMemoryRepository<T> : IRepository<T> where T : IEntity
{
    private readonly List<T> _items = [];

    public void Add(T item) => _items.Add(item);

    public T? GetById(Guid id) => _items.FirstOrDefault(item => item.Id == id);

    public IReadOnlyList<T> GetAll() => _items.AsReadOnly();
}
