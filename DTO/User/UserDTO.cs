using System;

namespace p48_lessons_asp.DTO.User;

public class UserDTO
{
    public Guid Id{get;set;} = Guid.NewGuid();
    public string? FirstName{get;set;}
    public string? LaststName{get;set;}
    public string? BirthdayDate{get;set;}
    public string Login{get;set;} = string.Empty;
    public string PasswordHash{get;set;} = string.Empty;
    public string PasswordSalt{get;set;} = string.Empty;
    public string Role{get;set;} = string.Empty;
}
