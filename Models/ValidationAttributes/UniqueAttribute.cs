using ITISystem.Data;
using ITISystem.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ITISystem.Models.ValidationAttributes
{
    public class UniqueAttribute : ValidationAttribute
    {

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // Empty values are handled by [Required]; don't flag them here.
            if (value is not string name || string.IsNullOrWhiteSpace(name))
                return ValidationResult.Success;

            if (validationContext.ObjectInstance is not addNewCoursesViewModel vm)
                return ValidationResult.Success;

            AppDbContext context = validationContext.GetRequiredService<AppDbContext>();
            bool exists = context.Courses.Any(c => c.Name == name && c.DepartmentId == vm.DepartmentId); // unique per department
            return exists
                ? new ValidationResult("This Name Already Exist")
                : ValidationResult.Success;
        }
    }
}
