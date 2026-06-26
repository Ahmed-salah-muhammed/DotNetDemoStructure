using System.ComponentModel.DataAnnotations;
using ITISystem.Models.ValidationAttributes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ITISystem.Models.ViewModels
{
    public class addNewCoursesViewModel
    {
        public Guid CourseId { get; set; }
        [Display(Name = "course Name")]
        [Required]
        [MinLength(2)]
        [MaxLength(25)]
        [Unique]
        public string corsName { get; set; }
        [Display(Name = "Degree")]
        [Range(50,100)]
        public int corsDegree { get; set; }
        [Display(Name = "Min Degree")]

        [LessThanDegree]
        public int corsMinDegree { get; set; }
        [Display(Name = "Hours")]
        [DividedByThree(ErrorMessage = "course Hours must be divided by 3")]

        [Remote(action:"checkHours",controller:"Course",ErrorMessage = "course Hours must be divided by 3")] // in mvc only
        public int corsHours { get; set; }
        [Display(Name = "Department Id")]

        public Guid? DepartmentId { get; set; }

        [Display(Name = "Instructor")]
        [Required(ErrorMessage = "Please select an instructor")]
        public Guid? InstructorId { get; set; }

        [BindNever]
        [ValidateNever]
        public virtual List<Department> Department { get; set; }

        [BindNever]
        [ValidateNever]
        public virtual List<Instructor> Instructors { get; set; }

    }
}
