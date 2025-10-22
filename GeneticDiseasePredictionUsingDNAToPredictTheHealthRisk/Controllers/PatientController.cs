using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IService;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Response;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto request)
        {
            var register = await _patientService.CreatePatient(request);
            if (!register.Status)
            {
                return BadRequest(new BaseResponse
                {
                    Message = register.Message
                });
            }

            return Ok(new BaseResponse
            {
                Message = register.Message,
                Status = register.Status
            });
        }

        [HttpGet("delete-patient")]
        public async Task<IActionResult> DeletePatient(Guid patientId)
        {
            var result = await _patientService.DeleteStudent(patientId);
            if (!result.Status)
            {
                return BadRequest(new BaseResponse
                {
                    Message = result.Message
                });
            }
            return Ok(new BaseResponse
            {
                Message = result.Message,
                Status = result.Status
            });
        }

        [HttpGet("get-patient/{Id}")]
        public async Task<IActionResult> GetPatient(Guid Id)
        {
            var patient = await _patientService.GetPatientById(Id);
            if (!patient.Status)
            {
                return NotFound(new BaseResponse
                {
                    Message = patient.Message,
                    Status = patient.Status
                });
            }
            return Ok(patient.Data);
        }

        [HttpGet("get-all-patients")]
        public async Task<IActionResult> GetAllPatient()
        {
            var result = await _patientService.GetAllPatients();
            if (!result.Status)
            {
                return BadRequest(new BaseResponse
                {
                    Message = result.Message,
                    Status = result.Status
                });
            }
            return Ok(result.Data);
        }
    }
}
