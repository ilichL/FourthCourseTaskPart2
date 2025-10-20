using FourthCourseTaskPart2.Data.Abstractions;

namespace FourthCourseTaskPart2.Data.Entities
{
    public class Book : BaseEntity
    {
        public string Name { get; set; }
        public int? AuthorId { get; set; }
        public DateTime PublishDate { get; set; }
        public Author? Author { get; set; }
    }
}
