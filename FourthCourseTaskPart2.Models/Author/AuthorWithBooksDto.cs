using FourthCourseTaskPart2.Models.Book;
using System.ComponentModel.DataAnnotations;

namespace FourthCourseTaskPart2.Models.Author
{
    public class AuthorWithBooksDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Author name must be from 2 to 100 characters")]
        public string Name { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }
        public List<BookDto>? Books { get; set; }
    }
}
