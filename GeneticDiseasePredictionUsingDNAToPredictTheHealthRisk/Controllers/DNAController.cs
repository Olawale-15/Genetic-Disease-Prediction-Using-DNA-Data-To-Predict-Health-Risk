using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IService;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Services;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DNAController : ControllerBase
    {
        private readonly IDNAPredictionService _predictionService;

        public DNAController(IDNAPredictionService predictionService)
        {
            _predictionService = predictionService;
        }
        [HttpPost("upload")]
        public async Task<IActionResult> UploadDNASequence([FromBody] DNADto dnaDto)
        {
            var result = await _predictionService.UploadDNASequenceAsync(dnaDto);
            return Ok(result);
        }

        [HttpPost("predict/{dnaId}")]
        public async Task<IActionResult> Predict(Guid dnaId)
        {
            var result = await _predictionService.PredictDisease(dnaId);
            if (result == null)
                return NotFound("DNA sequence not found");

            return Ok(result);
        }
    }
}
