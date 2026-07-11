using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using WebApplication1.Configuration;
using WebApplication1.DTOs.Auth.Request;
using WebApplication1.DTOs.Auth.Response;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppSettings _settings;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IUnitOfWork unitOfWork,
            IOptions<AppSettings> settings,
            ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _unitOfWork = unitOfWork;
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task<bool> RegisterStudentAsync(RegisterStudentRequest request)
        {
            _logger.LogInformation("Registering student: {Email}", request.Email);

            var user = new AppUser
            {
                UserName = request.Name,
                Email = request.Email,
                Role = UserRole.Student
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogWarning("Student registration failed: {Errors}", errors);
                throw new InvalidOperationException($"Failed to create user: {errors}");
            }

            var roleResult = await _userManager.AddToRoleAsync(user, "student");
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException("Failed to assign student role");
            }

            var nameParts = request.Name.Split(' ', 2);
            var fname = nameParts[0];
            var lname = nameParts.Length > 1 ? nameParts[1] : "";

            var student = new Student
            {
                StFname = fname.Length > 50 ? fname.Substring(0, 50) : fname,
                StLname = lname.Length > 10 ? lname.Substring(0, 10) : lname,
                StAge = request.Age,
                StAddress = request.Address,
                StEmail = request.Email,
                AppUserId = user.Id
            };

            await _unitOfWork.Students.AddAsync(student);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Student successfully registered");
            return true;
        }

        public async Task<bool> RegisterInstructorAsync(RegisterInstructorRequest request)
        {
            _logger.LogInformation("Registering instructor: {Email}", request.Email);

            var user = new AppUser
            {
                UserName = request.Name,
                Email = request.Email,
                Role = UserRole.Instructor
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogWarning("Instructor registration failed: {Errors}", errors);
                throw new InvalidOperationException($"Failed to create user: {errors}");
            }

            var roleResult = await _userManager.AddToRoleAsync(user, "instructor");
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException("Failed to assign instructor role");
            }

            int nextId = 1;
            var allInstructors = await _unitOfWork.Instructors.GetAllAsync();
            if (allInstructors.Any())
            {
                nextId = allInstructors.Max(i => i.InsId) + 1;
            }

            var instructor = new Instructor
            {
                InsId = nextId,
                InsName = request.Name.Length > 50 ? request.Name.Substring(0, 50) : request.Name,
                InsDegree = request.Degree.Length > 50 ? request.Degree.Substring(0, 50) : request.Degree,
                Salary = request.Salary,
                DeptId = request.DeptId,
                AppUserId = user.Id
            };

            await _unitOfWork.Instructors.AddAsync(instructor);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Instructor successfully registered");
            return true;
        }

        public async Task<AuthResponse?> LoginAsync(LoginRequest request)
        {
            _logger.LogInformation("Attempting login for user: {Username}", request.UserName);

            var loginResult = await _signInManager.PasswordSignInAsync(request.UserName, request.Password, false, false);
            if (!loginResult.Succeeded)
            {
                _logger.LogWarning("Login failed for user: {Username}", request.UserName);
                return null;
            }

            var user = await _userManager.FindByNameAsync(request.UserName);
            if (user == null) return null;

            var secret = _settings.Jwt_Secret;
            var securityKey = new SymmetricSecurityKey(Encoding.Latin1.GetBytes(secret));
            var signCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var jwtPayload = new List<Claim>
            {
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim(ClaimTypes.Name, user.UserName ?? ""),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim("role_enum", user.Role.ToString())
            };

            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                jwtPayload.Add(new Claim(ClaimTypes.Role, role));
            }

            var token = new JwtSecurityToken(
                claims: jwtPayload,
                expires: DateTime.Now.AddDays(3),
                signingCredentials: signCredentials
            );

            var stringToken = new JwtSecurityTokenHandler().WriteToken(token);

            _logger.LogInformation("Login successful, token generated");

            return new AuthResponse
            {
                Token = stringToken,
                Username = user.UserName ?? "",
                Email = user.Email ?? "",
                Role = user.Role.ToString()
            };
        }
    }
}
