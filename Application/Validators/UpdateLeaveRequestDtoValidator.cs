using FluentValidation;
using LeaveManagement.Api.Application.DTOs;

namespace LeaveManagement.Api.Application.Validators;

public class UpdateLeaveRequestDtoValidator : AbstractValidator<UpdateLeaveRequestDto>
{
    public UpdateLeaveRequestDtoValidator()
    {
        RuleFor(x => x.StartDate)
            .NotEmpty();

        RuleFor(x => x.EndDate)
            .NotEmpty();

        RuleFor(x => x)
            .Must(x => x.EndDate >= x.StartDate)
            .WithMessage("EndDate must be greater than or equal StartDate.");

        RuleFor(x => x.Reason)
            .NotEmpty()
            .MaximumLength(500);
    }
}