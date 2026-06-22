using FluentValidation;
using LeaveManagement.Api.Application.DTOs;

namespace LeaveManagement.Api.Application.Validators;

public class CreateEmployeeDtoValidator : AbstractValidator<CreateEmployeeDto>
{
    public CreateEmployeeDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(150);

        RuleFor(x => x.Department)
            .NotEmpty()
            .MaximumLength(100);
    }
}