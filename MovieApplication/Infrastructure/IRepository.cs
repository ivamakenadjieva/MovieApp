using MovieApplication.Domain;

namespace MovieApplication.Infrastructure
{
    public interface IRepository<T> where T : BaseEntity
    {
        // GetAll, GetById, Create, Delete, Update
        Task<T> GetById(Guid id);
        Task<IEnumerable<T>> GetAll();
        Task Add(T entity);
        Task Update(T entity);
        Task Delete(Guid id);
    }
}
