using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FourthCourseTaskPart2.Models.Author
{
    public class AuthorDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Author name must be from 2 to 100 characters")]
        public string Name { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }
    }
}
