using System.ComponentModel.DataAnnotations;

namespace SpaceNews.api.Configuration;

public class MinDateAttribute(string minDate) : ValidationAttribute
{
    private readonly DateTime _minDate = DateTime.Parse(minDate);

    protected override ValidationResult? IsValid(object? dateTime, ValidationContext validationContext)
    {
        return dateTime switch
        {
            null => ValidationResult.Success,
            DateTime date when date < _minDate => new ValidationResult(
                $"{validationContext.MemberName} must be on or after {_minDate:yyyy-MM-dd}"),
            _ => ValidationResult.Success
        };
    }
}