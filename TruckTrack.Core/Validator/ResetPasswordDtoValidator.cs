using FluentValidation;
using System.Text;
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Validator
{
    public class ResetPasswordDtoValidator
        : AbstractValidator<ResetPasswordDto>
    {
        public ResetPasswordDtoValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Token)
                .NotEmpty()
                .WithMessage("Invalid or expired reset link.");

            RuleFor(x => x.NewPassword)
                .NotEmpty()
                .WithMessage("New password is required.")
                .MinimumLength(8)
                .WithMessage("Password must contain at least 8 characters.")
                .Must(password => Encoding.UTF8.GetByteCount(password) <= 72)
                .WithMessage("Password is too long.");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty()
                .WithMessage("Confirm password is required.")
                .Equal(x => x.NewPassword)
                .WithMessage("Passwords do not match.");
        }
    }
}