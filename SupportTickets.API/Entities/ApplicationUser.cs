using Microsoft.AspNetCore.Identity;

namespace SupportTickets.API.Entities
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string Role { get; set; } = string.Empty;

        public Guid? CustomerId { get; set; }
        public Guid? TechnicalId { get; set; }
        public Guid? OperatorId { get; set; }
    }
}