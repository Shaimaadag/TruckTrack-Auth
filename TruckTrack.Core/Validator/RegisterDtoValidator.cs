using FluentValidation;
using System.Text;
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Validator
{
    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.FullName)
                .NotEmpty()
                .WithMessage("Full name is required.")
                .MaximumLength(150)
                .WithMessage("Full name cannot exceed 150 characters.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email is required.")
                .MaximumLength(254)
                .EmailAddress()
                .WithMessage("Invalid email format.")
                .Matches(@"^[^@\s.]+(?:\.[^@\s.]+)*@[^@\s.]+(?:\.[^@\s.]+)+$")
                .WithMessage("Invalid email format.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessage("Phone number is required.")
                .MaximumLength(30)
                .Matches(@"^\+?(?:[0-9][ ()-]*){6,14}[0-9]$")
                .WithMessage("Invalid phone number.");

            RuleFor(x => x.RequestedRole)
                .NotEmpty()
                .WithMessage("Role is required.")
                .Must(role => role == "Driver" || role == "Dispatcher")
                .WithMessage("Role must be Driver or Dispatcher.");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Password is required.")
                .MinimumLength(8)
                .WithMessage("Password must contain at least 8 characters.")
                .Must(password => Encoding.UTF8.GetByteCount(password) <= 72)
                .WithMessage("Password is too long.");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty()
                .WithMessage("Confirm password is required.")
                .Equal(x => x.Password)
                .WithMessage("Passwords do not match.");
        }
    }
}