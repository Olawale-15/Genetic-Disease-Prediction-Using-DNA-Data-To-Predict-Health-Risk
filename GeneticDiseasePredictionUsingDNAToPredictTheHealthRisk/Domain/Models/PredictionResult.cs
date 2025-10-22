namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models
{
    public class PredictionResult
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid DNASequenceId { get; set; }
        public DNASequence DNASequence { get; set; } = default!;
        public string PredictedLabel { get; set; } = default!;
        public string PredictedDisease { get; set; } = default!;
        public float[] Probability { get; set; }

    }
}
