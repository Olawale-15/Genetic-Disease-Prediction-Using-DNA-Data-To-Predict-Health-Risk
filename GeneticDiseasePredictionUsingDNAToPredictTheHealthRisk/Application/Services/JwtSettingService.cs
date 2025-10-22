using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IRepositories;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IService;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Settings;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Services
{
    public class JwtSettingService : IJwtSettingService
    {
        private readonly IUserRepository _userRepository;
        private readonly JwtSetting _jwtSetting;

        public JwtSettingService(IUserRepository userRepository,IOptions<JwtSetting> jwtSetting)
        {
            _userRepository = userRepository;
            _jwtSetting = jwtSetting.Value;
        }

        public string GenerateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.GivenName, user.Username),
                new Claim("PatientId", user.Id.ToString())
            };
            foreach(var role in user.UserRoles)
            {
                claims.Add(new Claim("role", role.Role.RoleName));
            }

            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSetting.SecretKey));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);
            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwtSetting.Issuer,
                audience: _jwtSetting.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSetting.ExpirationTime),
                signingCredentials: signingCredentials
            );

            return new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
        }

        public async Task<User?> GetUserById(Guid Id)
        {
            var user = await _userRepository.GetUserByIdAsync(Id);
            return user;
        }
    }
}
