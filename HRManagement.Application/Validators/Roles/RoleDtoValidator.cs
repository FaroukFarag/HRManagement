using FluentValidation;
using HRManagement.Application.Dtos.Roles;

namespace HRManagement.Application.Validators.Roles;

public class RoleDtoValidator : AbstractValidator<RoleDto>
{
    public RoleDtoValidator()
    {
        RuleFor(r => r.Name)
            .NotEmpty()
            .MaximumLength(50);
    }
}
