using System;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using p48_lessons_asp.Data;

namespace p48_lessons_asp.Models.UserRequestModels;

public class UserLoginRequestDataModel
{
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    
}

public class UserLoginRequestDataValidator : AbstractValidator<UserLoginRequestDataModel>
{
    private readonly DataContext _db;
    public UserLoginRequestDataValidator(DataContext db)
    {
        _db = db;
        RuleFor(request => request.Login).NotNull().NotEmpty().WithMessage("Login must be included.");
        RuleFor(request => request.Login).MustAsync(async (login, token) =>
        {
           var user = await _db.Users.FirstOrDefaultAsync(u => u.Login == login);
           return user is not null; 
        }).WithMessage("User not found.");
        RuleFor(request => request.Password).NotNull().NotEmpty().WithMessage("Password must be included.");
    }
}