using FourthCourseTaskPart2.Data.Entities;

namespace FourthCourseTaskPart2.Infrastructure.Repositories.Abstractions
{
    public interface IAuthorRepository
    {
        Task<List<Author>> GetAuthorsWithBooksAsync();
        Task<Author?> GetAuthorByNameAsync(string name);
        IQueryable<Author> GetAll();
        Task<Author?> GetByIdAsync(int id);
        Task AddAsync(Author entity);
        Task UpdateAsync(Author entity);
        Task RemoveAsync(Author entity);
    }
}
