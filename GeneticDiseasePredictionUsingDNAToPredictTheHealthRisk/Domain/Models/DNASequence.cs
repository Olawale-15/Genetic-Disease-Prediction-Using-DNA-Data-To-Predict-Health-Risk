namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models
{
    public class DNASequence
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Sequence { get; set; } = default!;
        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = default!;
    }
}
