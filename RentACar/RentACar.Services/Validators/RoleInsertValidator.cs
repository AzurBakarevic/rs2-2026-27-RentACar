using FluentValidation;
using RentACar.Model.Requests;

namespace RentACar.Services.Validators;

public class RoleInsertValidator : AbstractValidator<RoleInsertRequest>
{
    public RoleInsertValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Naziv je obavezan.")
            .MaximumLength(50).WithMessage("Naziv može imati najviše 50 znakova.");
    }
}
