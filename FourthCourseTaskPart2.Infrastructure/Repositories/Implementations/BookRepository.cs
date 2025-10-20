using FourthCourseTaskPart2.Data;
using FourthCourseTaskPart2.Data.Entities;
using FourthCourseTaskPart2.Infrastructure.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FourthCourseTaskPart2.Infrastructure.Repositories.Implementations
{
    public class BookRepository : RepositoryBase<Book>, IBookRepository
    {
        public BookRepository(LibraryContext context) : base(context) { }

        public async Task<List<Book>> GetBooksPublishedAfter2015Async()
        {
            return await _context.Set<Book>().Where(book => book.PublishDate > new DateTime(2015, 1, 1)).ToListAsync();
        }
    }
}
