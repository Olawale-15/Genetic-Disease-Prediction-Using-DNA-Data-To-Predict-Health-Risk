namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models
{
    public class Patient
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public ICollection<DNASequence> DNASequences { get; set; } = [];
    }
}
