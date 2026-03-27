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
    public class AuthorRepository : RepositoryBase<Author>, IAuthorRepository
    {

        public AuthorRepository (LibraryContext context ) : base(context ) { }

        public async Task<List<Author>> GetAuthorsWithBooksAsync()
        {
            return await _context.Set<Author>().Include(author => author.Books).ToListAsync();
        }
        
        public async Task<Author?> GetAuthorByNameAsync(string name)
        {
            return await _context.Set<Author>().FirstOrDefaultAsync(author => author.Name.Contains(name));
        }

    }
}
