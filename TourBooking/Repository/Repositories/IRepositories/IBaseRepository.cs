

using Domain.Common;

namespace Repository.Repositories.IRepositories
{
    public interface IBaseRepository<T> where T : BaseEntity
    {
        void Add(T entity);
        void Delete(T entity);
        void Update(T entity);
        T? GetById(int id, params string[] includes);
        List<T> GetAll(params string[] includes);
    }
}
