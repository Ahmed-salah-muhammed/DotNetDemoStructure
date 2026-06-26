using System.ComponentModel.DataAnnotations;

namespace ITISystem.Models.ValidationAttributes
{
    public class DividedByThreeAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            return value is int hours && hours % 3 == 0;
        }
    }
}
