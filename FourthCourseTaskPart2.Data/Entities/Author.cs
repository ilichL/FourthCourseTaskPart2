using FourthCourseTaskPart2.Data.Abstractions;

namespace FourthCourseTaskPart2.Data.Entities
{
    public class Author : BaseEntity
    {
        public string Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public List<Book>? Books { get; set; }
    }
}
