using Microsoft.ML.Data;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models
{
    public class DNAOutput
    {
        [ColumnName("PredictedLabel")]
        public string PredictedDisease { get; set; } = default!;
        public float[] Score { get; set; } 
    }
}
