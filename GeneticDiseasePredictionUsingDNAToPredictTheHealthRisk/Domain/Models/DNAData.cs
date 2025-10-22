using Microsoft.ML.Data;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models
{
    public class DNAData
    {
        [LoadColumn(0)] public float A_Count { get; set; }
        [LoadColumn(1)] public float T_Count { get; set; }
        [LoadColumn(2)] public float C_Count { get; set; }
        [LoadColumn(3)] public float G_Count { get; set; }
        [LoadColumn(4)] public string Label { get; set; } = default!;
    }
}
