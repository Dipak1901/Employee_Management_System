using Employee_Management_System.DTOs;
using FluentValidation;

namespace Employee_Management_System.Validators
{
    public class CreateEmployeeDtoValidator : AbstractValidator<CreateEmployeeDto>
    {
        public CreateEmployeeDtoValidator()
        {
            RuleFor(e => e.FirstName).NotEmpty().MaximumLength(50);
            RuleFor(e => e.LastName).NotEmpty().MaximumLength(50);
            RuleFor(e => e.Email).NotEmpty().EmailAddress();
            RuleFor(e => e.Phone).Matches(@"^\d{10}$").When(e => !string.IsNullOrEmpty(e.Phone));
            RuleFor(e => e.HireDate).LessThanOrEqualTo(DateTime.Today);
            RuleFor(e => e.Salary).GreaterThan(0);
        }
    }
}
