using Ecommerce.Api.Entities;

namespace Ecommerce.Api.Contracts;
public interface IBaseService<T>
{
    T GetById(int id);
    List<T> GetAll();
    bool Add(T item);
    bool Update(T item);
    bool Delete(int id);
}