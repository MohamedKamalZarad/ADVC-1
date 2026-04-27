
// Q6: What is a generic interface? Write IRepository<T>
namespace advanced_c__1.Interfaces;

internal interface IRepository<T>
{
    void Add(T entity);
    T GetById(int id);
    IEnumerable<T> GetAll();
    void Update(T entity);
    void Delete(int id);
}
