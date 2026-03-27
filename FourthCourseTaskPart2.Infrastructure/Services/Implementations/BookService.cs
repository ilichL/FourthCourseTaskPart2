using FourthCourseTaskPart2.Data.Entities;
using FourthCourseTaskPart2.Infrastructure.Repositories.Abstractions;
using FourthCourseTaskPart2.Infrastructure.Services.Abstractions;
using FourthCourseTaskPart2.Models;
using FourthCourseTaskPart2.Models.Book;

namespace FourthCourseTaskPart2.Infrastructure.Services.Implementations
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<List<BookDto>> GetBooksPublishedAfter2015Async()
        {
            return (await _bookRepository.GetBooksPublishedAfter2015Async()).Select(book =>
            new BookDto()
            {
                Name = book.Name,
                PublishDate = book.PublishDate
            }).ToList();
        }

        public List<BookDto> GetAll()
        {
            return _bookRepository.GetAll().Select(book => new BookDto()
            {
                Name = book.Name,
                PublishDate = book.PublishDate,
            }).ToList();
        }

        public async Task<BookDto> GetByIdAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);

            if (book is null)
            {
                throw new Exception($"Book with id {id} was not found");
            }

            return new BookDto()
            {
                Name = book.Name,
                PublishDate = book.PublishDate
            };
        }

        public async Task AddAsync(BookDto book)
        {
            if (book is null)
            {
                throw new Exception($"Book was not correct");
            }

            var addBook = new Book()
            {
                Name = book.Name,
                PublishDate = book.PublishDate
            };

            await _bookRepository.AddAsync(addBook);
        }

        public async Task UpdateAsync(BookUpdateDto book)
        {
            if (book is null)
            {
                throw new Exception($"Book was not correct");
            }
            var updateBook = new Book()
            {
                Id = book.Id,
                Name = book.Name,
                PublishDate = book.PublishDate
            };

            await _bookRepository.UpdateAsync(updateBook);
        }

        public async Task RemoveAsync(RemovedDto book)
        {
            if (book is null)
            {
                throw new Exception($"Book was not correct");
            }

            var removedBook = await _bookRepository.GetByIdAsync(book.Id);
            if (removedBook is null)
            {
                throw new Exception($"Author was not found");
            }

            await _bookRepository.RemoveAsync(removedBook);
        }
    }
}
