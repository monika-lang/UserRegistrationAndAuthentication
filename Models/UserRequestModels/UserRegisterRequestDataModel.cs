using System;
using FluentValidation;

namespace p48_lessons_asp.Models.UserRequestModels;

public class UserRegisterRequestDataModel
{
    public string? FirstName {get;set;}
    public string? LastName{get;set;}
    public string? BirthDate{get;set;}
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool isAdmin {get;set;}
}

public class UserRegisterRequestDataValidator : AbstractValidator<UserRegisterRequestDataModel>
{
    public UserRegisterRequestDataValidator()
    {
        RuleFor(urrdm => urrdm.Login).NotEmpty().WithMessage("Login must be included");
        RuleFor(urrdm => urrdm.Login).MinimumLength(5).WithMessage("Login must be at least 5 characters long.");
        RuleFor(urrdm => urrdm.Login).Matches(@"\S").WithMessage("Login must not have any whitespace characters");
        RuleFor(urrdm => urrdm.Password).Matches(@"\S").WithMessage("Password must not have any whitespace characters.");
        RuleFor(uurdm => uurdm.FirstName).Matches(@"\S").WithMessage("First name must not include any whitespace characters").When(firstName => firstName is not null);
        RuleFor(uurdm => uurdm.LastName).Matches(@"\S").WithMessage("Last name cannot have any whitespace characters").When(lastname => lastname is not null);
        RuleFor(uurdm => uurdm.LastName).Matches(@"\S").WithMessage("Last name must not include any whitespace characters").When(lastName => lastName is not null);
    }
}
