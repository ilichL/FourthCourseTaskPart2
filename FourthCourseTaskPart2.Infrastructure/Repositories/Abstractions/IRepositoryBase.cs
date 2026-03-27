using FourthCourseTaskPart2.Data.Abstractions;

namespace FourthCourseTaskPart2.Infrastructure.Repositories.Abstractions
{
    public interface IRepositoryBase<T> where T : BaseEntity
    {
        IQueryable<T> GetAll();
        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task RemoveAsync(T entity);
    }
}
