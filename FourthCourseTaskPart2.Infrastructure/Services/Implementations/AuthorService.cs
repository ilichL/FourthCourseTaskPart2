using FourthCourseTaskPart2.Data.Entities;
using FourthCourseTaskPart2.Infrastructure.Repositories.Abstractions;
using FourthCourseTaskPart2.Infrastructure.Services.Abstractions;
using FourthCourseTaskPart2.Models;
using FourthCourseTaskPart2.Models.Author;
using FourthCourseTaskPart2.Models.Book;

namespace FourthCourseTaskPart2.Infrastructure.Services.Implementations
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository;
        public AuthorService (IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public async Task<List<AuthorWithBooksDto>> GetAuthorsWithBooksAsync()
        {
            return (await _authorRepository.GetAuthorsWithBooksAsync()).Select(author =>
                new AuthorWithBooksDto()
                {
                    Name = author.Name,
                    DateOfBirth = author.DateOfBirth,
                    Books = new List<BookDto>().Select(book => new BookDto()
                    {
                        Name = book.Name,
                        PublishDate = book.PublishDate
                    }).ToList()
                }).ToList();
        }

        public async Task<AuthorDto?> GetAuthorByNameAsync(string authorName)
        {
            var author = await _authorRepository.GetAuthorByNameAsync(authorName);
            if(author is null)
            {
                return null;
            }

            return new AuthorDto()
            {
                Name = author.Name,
                DateOfBirth = author.DateOfBirth
            };
        }

        public List<AuthorDto> GetAll()
        {
            return _authorRepository.GetAll().Select(author => new AuthorDto()
            {
                Name = author.Name,
                DateOfBirth = author.DateOfBirth,
            }).ToList();
        }

        public async Task<AuthorDto?> GetByIdAsync (int id)
        {
            var author = await _authorRepository.GetByIdAsync(id);

            if(author is null)
            {
                throw new Exception($"Author with id {id} was not found");
            }

            return new AuthorDto()
            {
                Name = author.Name,
                DateOfBirth= author.DateOfBirth
            };
        }

        public async Task AddAsync(AuthorDto author)
        {
            if(author is null)
            {
                throw new Exception($"Author was not correct");
            }

            var addAuthor = new Author()
            {
                Name = author.Name,
                DateOfBirth = author.DateOfBirth
            };

            await _authorRepository.AddAsync(addAuthor);
        }

        public async Task UpdateAsync(AuthorUpdateDto author)
        {
            if(author is null)
            {
                throw new Exception($"Author was not correct");
            }
            var updateAuthor = new Author()
            {
                Id = author.Id,
                Name = author.Name,
                DateOfBirth = author.DateOfBirth
            };

            await _authorRepository.UpdateAsync(updateAuthor);
        }

        public async Task RemoveAsync(RemovedDto author)
        {
            if(author is null)
            {
                throw new Exception($"Author was not correct");
            }

            var removedAuthor = await _authorRepository.GetByIdAsync(author.Id);
            if (removedAuthor is null)
            {
                throw new Exception($"Author was not found");
            }

            await _authorRepository.RemoveAsync(removedAuthor);
        }
    }
}
