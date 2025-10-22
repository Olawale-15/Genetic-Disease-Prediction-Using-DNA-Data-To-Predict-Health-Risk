namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Settings
{
    public class JwtSetting
    {
        public string SecretKey { get; set; } = default!;
        public string Issuer { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public double ExpirationTime {  get; set; } = default!;
    }
}
