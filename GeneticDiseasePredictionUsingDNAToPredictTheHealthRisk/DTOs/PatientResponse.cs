using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.DTOs
{
    public class PatientResponse
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = default!;
        public string Email { get; set; } = default!;
    }
}
