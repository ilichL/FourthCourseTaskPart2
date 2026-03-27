using FourthCourseTaskPart2.Models;
using FourthCourseTaskPart2.Models.Book;

namespace FourthCourseTaskPart2.Infrastructure.Services.Abstractions
{
    public interface IBookService
    {
        Task<List<BookDto>> GetBooksPublishedAfter2015Async();
        List<BookDto> GetAll();
        Task<BookDto> GetByIdAsync(int id);
        Task AddAsync(BookDto book);
        Task UpdateAsync(BookUpdateDto book);
        Task RemoveAsync(RemovedDto book);
    }
}
