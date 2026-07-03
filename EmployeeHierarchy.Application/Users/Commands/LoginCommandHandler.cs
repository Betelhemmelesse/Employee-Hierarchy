using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BCrypt.Net;
using EmployeeHierarchy.Application.Users.Queries;
using EmployeeHierarchy.Application.Users.Queries.Models;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace EmployeeHierarchy.Application.Users.Commands
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, UserQueryModel>
    {
        private readonly IUserQuery _userQuery;
        private readonly IConfiguration _configuration;

        public LoginCommandHandler(IUserQuery userQuery, IConfiguration configuration)
        {
            _userQuery = userQuery ?? throw new ArgumentNullException(nameof(userQuery));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public async Task<UserQueryModel> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            // Username may be a username or an email (same as GetByUsernameOrEmailAsync).
            var usernameOrEmail = request.Username?.Trim() ?? string.Empty;

            var user = await _userQuery.GetByUsernameOrEmailAsync(usernameOrEmail);
            if (user == null || string.IsNullOrEmpty(request.Password) || string.IsNullOrEmpty(user.PasswordHash)
                || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Invalid username/email or password.");
            }

            var token = GenerateToken(user.Id.ToString(), user.Username, user.Email, user.Role);
            return new UserQueryModel
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                CreatedAt = user.CreatedAt,
                PasswordHash = null,
                AdditionalData = user.AdditionalData,
                Token = token
            };
        }

        private string GenerateToken(string userId, string username, string email, string role)
        {
            var jwtKey = _configuration["JwtSettings:Key"] ?? throw new InvalidOperationException("JwtSettings:Key is missing.");
            var issuer = _configuration["JwtSettings:Issuer"] ?? string.Empty;
            var audience = _configuration["JwtSettings:Audience"] ?? string.Empty;

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId),
                new Claim(JwtRegisteredClaimNames.UniqueName, username ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Email, email ?? string.Empty),
                new Claim(ClaimTypes.Role, role ?? "User")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var jwt = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(8),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }
    }

    public class LoginCommand : IRequest<UserQueryModel>
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
    }
}
