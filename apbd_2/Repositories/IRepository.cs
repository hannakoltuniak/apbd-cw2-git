using apbd_2.Models;

namespace apbd_2.Repositories;

public interface IRepository<T> where T : IEntity
{
    void Add(T item);
    T? GetById(Guid id);
    IReadOnlyList<T> GetAll();
}
