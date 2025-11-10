using SupportTickets.Domain.Common;
using SupportTickets.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTickets.Domain.Entities
{
    public class Ticket : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TicketStatus Status { get; set; } = TicketStatus.Aberto;

        public Guid CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public Guid? TechnicalId { get; set; }
        public Technical? Technical { get; set; }
    }
}