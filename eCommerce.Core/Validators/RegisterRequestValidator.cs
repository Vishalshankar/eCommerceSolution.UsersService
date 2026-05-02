using eCommerce.Core.DTO;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.Core.Validators
{
    public class RegisterRequestValidator:AbstractValidator<RegisterRequest>
    {
        public RegisterRequestValidator()
        {
            //Email
            RuleFor(temp => temp.Email).NotEmpty().WithMessage("Email is Required").EmailAddress().WithMessage("Invalid Email Address Format");
            //Password
            RuleFor(temp => temp.Password).NotEmpty().WithMessage("Password is Required")
            .Must(PasswordValidator.IsValidPassword)
            .WithMessage("Password must be at least 8 characters and include uppercase, lowercase, number, and special character");
            //PersonName
            RuleFor(temp => temp.PersonName).NotEmpty().WithMessage("PersonName is Required").MaximumLength(50).WithMessage("Maximm lenght can be 50");
            //Gender
            RuleFor(temp => temp.Gender).IsInEnum().WithMessage("Invalid Gender Value");
        }
    }

    public static class PasswordValidator
    {
        public static bool IsValidPassword(string? password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            if (password.Length < 8)
                return false;

            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSpecial = password.Any(ch => !char.IsLetterOrDigit(ch));

            return hasUpper && hasLower && hasDigit && hasSpecial;
        }
    }
}
