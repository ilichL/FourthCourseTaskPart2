using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FourthCourseTaskPart2.Models
{
    public class RemovedDto
    {
        [Range(1, int.MaxValue)]
        public int Id { get; set; }
    }
}
