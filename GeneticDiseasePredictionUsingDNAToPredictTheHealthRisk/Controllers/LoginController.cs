using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IService;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Response;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IAuthService _authService;

        public LoginController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var chechEmail = await _authService.Login(loginDto);
            if (!chechEmail.Status)
            {
                return BadRequest(new BaseResponse<UserResponse>
                {
                    Message = chechEmail.Message,
                });
            }

            return Ok(chechEmail.Data);
        }
    }
}
