using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FourthCourseTaskPart2.Models.Book
{
    public class BookDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "The book title must be from 2 to 100 characters")]
        public string Name { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime PublishDate { get; set; }
    }
}
