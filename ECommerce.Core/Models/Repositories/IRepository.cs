using System.Collections.Generic;

namespace ECommerce.Core.Repositories
{
    public interface IRepository<T>
    {
        bool Add(T item);
        bool Update(T item);
        bool Delete(int id);
        IEnumerable<T> GetAll();
        T? GetById(int id);
    }
}