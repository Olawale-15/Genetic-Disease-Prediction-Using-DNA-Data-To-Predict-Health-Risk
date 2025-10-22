using Microsoft.AspNetCore.SignalR;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models
{
    public class UserRole
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid RoleId { get; set; }
        public Role Role { get; set; } = default!;
        public Guid UserId { get; set; }
        public User User { get; set; } = default!;

    }
}
