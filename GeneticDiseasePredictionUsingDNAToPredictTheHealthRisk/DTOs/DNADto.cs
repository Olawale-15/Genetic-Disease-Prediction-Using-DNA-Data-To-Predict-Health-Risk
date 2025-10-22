namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.DTOs
{
    public class DNADto
    {
        public string Sequence { get; set; } = default!;
        public Guid PatientId { get; set; }
    }
}
