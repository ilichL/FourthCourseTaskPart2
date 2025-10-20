using FourthCourseTaskPart2.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FourthCourseTaskPart2.Data
{
    public class LibraryContext : DbContext
    {
        DbSet<Author> Authors { get; set; }
        DbSet<Book> Books { get; set; }

        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Author>().HasData(
                new Author()
                {
                    Id = 1,
                    Name = "Test Person",
                    DateOfBirth = new DateTime(2020, 1, 1)
                },

                new Author()
                {
                    Id = 2,
                    Name = "Test Person2",
                    DateOfBirth = new DateTime(2000, 2, 2)
                }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book()
                {
                    Id = 1,
                    Name = "Test Book 1",
                    PublishDate = new DateTime(2020, 1, 1),
                    AuthorId = 1,
                },

                new Book()
                {
                    Id = 2,
                    Name = "Test Book2",
                    PublishDate = new DateTime(2000, 1, 1),
                    AuthorId = 2,
                }
            );
        }
    }
}
