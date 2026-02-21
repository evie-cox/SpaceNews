using System.ComponentModel.DataAnnotations;

namespace SpaceNews.api.Configuration;

public class MaxDateAttribute : ValidationAttribute
{
    private readonly DateTime maxDate = DateTime.Today;

    protected override ValidationResult? IsValid(object? dateTime, ValidationContext validationContext)
    {
        return dateTime switch
        {
            null => ValidationResult.Success,
            DateTime date when date > maxDate => new ValidationResult(
                $"{validationContext.MemberName} must be today or earlier {maxDate:yyyy-MM-dd}"),
            _ => ValidationResult.Success
        };
    }
}