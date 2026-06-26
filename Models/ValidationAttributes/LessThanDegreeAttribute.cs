using ITISystem.Models.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace ITISystem.Models.ValidationAttributes
{
    public class LessThanDegreeAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (validationContext.ObjectInstance is not addNewCoursesViewModel vm)
                return ValidationResult.Success;

            if (value is not int corsMinDegree)
                return ValidationResult.Success;

            return corsMinDegree < vm.corsDegree
                ? ValidationResult.Success
                : new ValidationResult("min degree must be less than course degree");
        }
    }
}
