using System.ComponentModel.DataAnnotations.Schema;

namespace ITISystem.Models.ViewModels
{
    public class addnewinsmodelview
    {
        public Guid InstructorId { get; set; }
        public string instName { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal instSalary { get; set; }
        public string ImageURl { get; set; }

        public string instAddress { get; set; }
        [ForeignKey("DepartmentId")]
        public Guid? DepartmentId { get; set; }
        public List<Department> Department { get; set; }
        public Guid? CourseId { get; set; }

        public  List<Course> Courses { get; set; }
    }
}
