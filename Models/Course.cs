using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITISystem.Models
{
    public class Course
    {
        public Guid CourseId { get; set; }
        
        public string Name { get; set; }
        public int Degree { get; set; }
        public int MinDegree { get; set; }

        public int Hours { get; set; }

        public Guid? DepartmentId { get; set; }
        public virtual Department? Department { get; set; }

        public virtual ICollection<Instructor>? Instructors { get; set; }
    }


}

