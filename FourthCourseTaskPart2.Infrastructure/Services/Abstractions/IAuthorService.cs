using FourthCourseTaskPart2.Models;
using FourthCourseTaskPart2.Models.Author;

namespace FourthCourseTaskPart2.Infrastructure.Services.Abstractions
{
    public interface IAuthorService
    {
        Task<List<AuthorWithBooksDto>> GetAuthorsWithBooksAsync();
        Task<AuthorDto?> GetAuthorByNameAsync(string authorName);
        List<AuthorDto> GetAll();
        Task<AuthorDto> GetByIdAsync(int id);
        Task AddAsync(AuthorDto author);
        Task UpdateAsync(AuthorUpdateDto author);
        Task RemoveAsync(RemovedDto author);
    }
}
