using FluentValidation;
using MeterInfoAPI.Models;

namespace MeterInfoAPI.Validators;

/// <summary>Validates meter details for POST and PUT requests.</summary>
public class MeterInfoValidator : AbstractValidator<MeterInfo>
{
    /// <summary>Defines the rules for meter identifiers, readings and contact details.</summary>
    public MeterInfoValidator()
    {
        RuleFor(x => x.SerialNumber)
            .NotEmpty()
            .Matches(@"^MTR-[0-9]{6}$");
        
        RuleFor(x => x.MeterName)
            .NotEmpty()
            .MinimumLength(3);
        
        RuleFor(x => x.Reading)
            .InclusiveBetween(0 ,100000);
        
        RuleFor(x => x.MeterType)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(type => type is "Domestic" or "Commercial")
            .WithMessage("Meter type must be Domestic or Commercial (case-sensitive).");

        RuleFor(x => x.Reading)
            .GreaterThan(100)
            .WithMessage("Commercial meter readings must be greater than 100.")
            .When(x => x.MeterType == "Commercial");
        
        RuleFor(x => x.InstallationDate)
            .Must(date => date == null || date.Value.Date <= DateTime.Today)
            .WithMessage("Installation Date cannot be in future");
        
        RuleFor(x => x.Email)
            .EmailAddress();
    }
}