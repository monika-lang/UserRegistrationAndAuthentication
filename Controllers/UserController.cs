using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using p48_lessons_asp.Services.Token;
using p48_lessons_asp.Models.UserRequestModels;
using FluentValidation;
using p48_lessons_asp.Services.FluentValidation;
using Microsoft.Identity.Client.NativeInterop;
using p48_lessons_asp.Data.Entity;
using p48_lessons_asp.Services.Random;
using p48_lessons_asp.Services.Kdf;
using p48_lessons_asp.Data.Enum;
using p48_lessons_asp.Data;
using p48_lessons_asp.DTO.User;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace p48_lessons_asp.Controllers
{


    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ITokenService _tokenService;
        private readonly IValidator<UserRegisterRequestDataModel> _registerValidator;
        private readonly IValidator<UserLoginRequestDataModel> _loginValidator;
        private readonly IRandomService _randomService;
        private readonly IKdfService _kdfService;
        private readonly DataContext _dataContext;
        private readonly IMapper _mapper;

        public UserController(ITokenService tokenService, IValidator<UserRegisterRequestDataModel> registerValidator, IValidator<UserLoginRequestDataModel> loginValidator, IRandomService randomService, IKdfService kdfService, DataContext dataContext, IMapper mapper)
        {
            _tokenService = tokenService;
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;
            _randomService = randomService;
            _kdfService = kdfService;
            _dataContext = dataContext;
            _mapper = mapper;
        }

        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> Register([FromForm] UserRegisterRequestDataModel model)
        {
            var errors = await _registerValidator.GetErrorsAsync(model);
            if (errors is not null)
            {
                return new ObjectResult(errors) {StatusCode=400};
            }
            DateTime? birthdate = null;
            if (model.BirthDate is not null)
            {
                var split_numbers = model.BirthDate.Split("/").Select(str => Convert.ToInt32(str)).ToList();
                birthdate = new DateTime(split_numbers[2], split_numbers[0], split_numbers[1]);
            }
            Random random = new();
            string salt = _randomService.RandomString(random.Next(15, 99));
            var user = new User
            {
                FirstName = model.FirstName,
                LaststName = model.LastName,
                BirthdayDate = birthdate,
                Login = model.Login,
                PasswordHash = _kdfService.GetDerivedKey(model.Password, salt),
                PasswordSalt = salt,
                Role = model.isAdmin ? UserRole.Admin : UserRole.Default
            };
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Login),
                new(ClaimTypes.Role, user.Role.ToString()),
            };
            if (user.FirstName is not null)
            {
                claims.Add(new(ClaimTypes.Name, user.FirstName));
            }
            if (user.LaststName is not null)
            {
                claims.Add(new(ClaimTypes.Surname, user.LaststName));
            }
            try{
                await _dataContext.Users.AddAsync(user);
                await _dataContext.SaveChangesAsync();
                var accessToken = _tokenService.GenerateAccessToken(claims);
                var refreshToken = _tokenService.GeenerateRefreshToken();
                return new ObjectResult(new
                {
                    StatusCode = 201,
                    Message = "Created",
                    accessToken,
                    refreshToken,
                    Data = _mapper.Map<UserDTO>(user)
                }){StatusCode = 201};
            }
            catch(OperationCanceledException ex)
            {
                System.Console.WriteLine($"Register user error: {ex.Message}");
                return new ObjectResult(new
                {
                    StatusCode = 503,
                    Message = "Service is unavaliable",
                    Data = (object)null!
                })
                { StatusCode = 503 };
            }

        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginRequestDataModel model)
        {
            var errors = await _loginValidator.GetErrorsAsync(model);
            if (errors is not null)
            {
                return new ObjectResult(errors) {StatusCode=400};
            }
            var user = await _dataContext.Users.FirstAsync(u=>u.Login == model.Login);
            var hashed_password = _kdfService.GetDerivedKey(model.Password, user.PasswordSalt);
            if (user.PasswordHash != hashed_password)
            {
                return new ObjectResult(new
                {
                    StatusCode = 401,
                    Message="Incorrect password."
                }){StatusCode=401};
            } 
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Login),
                new(ClaimTypes.Role, user.Role.ToString()),
            };
            if (user.FirstName is not null)
            {
                claims.Add(new(ClaimTypes.Name, user.FirstName));
            }
            if (user.LaststName is not null)
            {
                claims.Add(new(ClaimTypes.Surname, user.LaststName));
            }

            var accessToken = _tokenService.GenerateAccessToken(claims);
            var refreshToken = _tokenService.GeenerateRefreshToken();

            return new ObjectResult(new
            {
                StatusCode=200,
                Message="Success",
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                data = _mapper.Map<UserDTO>(user)
            });
        }
    }
}
