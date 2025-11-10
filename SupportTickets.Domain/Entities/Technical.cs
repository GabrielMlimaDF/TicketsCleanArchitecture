using SupportTickets.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTickets.Domain.Entities
{
    public class Technical : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Relação 1:N — Technical pode atender vários Tickets
        public ICollection<Ticket> Tickets { get; set; } = [];
    }
}