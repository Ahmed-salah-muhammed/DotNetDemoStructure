using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITISystem.Models
{
    public class Instructor
    {

        public Guid InstructorId { get; set; }
        public string Name { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }
        public string Address { get; set; }
        [ForeignKey("DepartmentId")]
        public string ImageURl { get; set; }

        public Guid? DepartmentId { get; set; }
        public virtual Department Department { get; set; }
        [ForeignKey("CourseId")]
        public Guid? CourseId { get; set; }

        public virtual Course Courses { get; set; }
        
    }
}
