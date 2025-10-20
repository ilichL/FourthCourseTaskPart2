using FourthCourseTaskPart2.Data.Entities;

namespace FourthCourseTaskPart2.Infrastructure.Repositories.Abstractions
{
    public interface IBookRepository
    {
        Task<List<Book>> GetBooksPublishedAfter2015Async();
        IQueryable<Book> GetAll();
        Task<Book?> GetByIdAsync(int id);
        Task AddAsync(Book entity);
        Task UpdateAsync(Book entity);
        Task RemoveAsync(Book entity);
    }
}
