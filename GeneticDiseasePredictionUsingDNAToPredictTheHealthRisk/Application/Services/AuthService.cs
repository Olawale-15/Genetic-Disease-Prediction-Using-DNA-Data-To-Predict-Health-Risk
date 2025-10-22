using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IRepositories;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IService;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Response;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.DTOs;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Services
{
    public class AuthService:IAuthService
    {
        private readonly IUserRepository _userRepository;
       private readonly IRoleRepository _roleRepository;
        private readonly IJwtSettingService _jwtSettingService;

        public AuthService(IUserRepository userRepository, IRoleRepository roleRepository, IJwtSettingService jwtSettingService)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _jwtSettingService = jwtSettingService;
        }

        public async Task<BaseResponse<UserResponse>> Login(LoginDto loginDto)
        {
            var checkEmail = await _userRepository.GetUserAsync(x => x.Email == loginDto.Email);
            if(loginDto.Email != checkEmail.Email || checkEmail.Email == null)
            {
                return new BaseResponse<UserResponse>
                {
                    Message = "Email does not exist",
                    Status = false
                };
            }

            var password = BCrypt.Net.BCrypt.Verify(loginDto.Password, checkEmail.PasswordHash);
            if (password)
            {
                var token = _jwtSettingService.GenerateToken(checkEmail);
                return new BaseResponse<UserResponse>
                {
                    Message = "Login successful",
                    Status = true,
                    Data = new UserResponse
                    {
                        Email = checkEmail.Email,
                        UserName = checkEmail.Username,
                        Id = checkEmail.Id,
                        Token = token,
                        Roles = checkEmail.UserRoles.Select(x => x.Role.RoleName).ToList()
                    }
                };


            }


            return new BaseResponse<UserResponse>
            {
                Message = "Invalid password",
                Status = false,
            };
        }
    }
}
