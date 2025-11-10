using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportTickets.API.Data;
using SupportTickets.API.Entities;
using SupportTickets.Domain.Common;
using SupportTickets.Domain.Entities;
using System.Net.Sockets;

namespace SupportTickets.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class TicketsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager) : ControllerBase
    {
        private readonly ApplicationDbContext _context = context;
        private readonly UserManager<ApplicationUser> _userManager = userManager;

        [HttpGet]
        public async Task<IActionResult> GetTickets()
        {
            var user = await _userManager.GetUserAsync(User);

            IQueryable<Ticket> query = _context.Tickets
                .Include(t => t.Customer)
                .Include(t => t.Technical);

            if (user.Role == "Customer" && user.CustomerId.HasValue)
                query = query.Where(t => t.CustomerId == user.CustomerId.Value);
            else if (user.Role == "Technical" && user.TechnicalId.HasValue)
                query = query.Where(t => t.TechnicalId == user.TechnicalId.Value);

            var tickets = await query.ToListAsync();
            return Ok(ApiResponse<IEnumerable<Ticket>>.Ok(tickets));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetTicketById(Guid id)
        {
            var user = await _userManager.GetUserAsync(User);

            var ticket = await _context.Tickets
                .Include(t => t.Customer)
                .Include(t => t.Technical)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket is null)
                return NotFound(ApiResponse<string>.Fail("Chamado não encontrado."));

            if (user.Role == "Customer" && ticket.CustomerId != user.CustomerId)
                return Forbid();

            if (user.Role == "Technical" && ticket.TechnicalId != user.TechnicalId)
                return Forbid();

            return Ok(ApiResponse<Ticket>.Ok(ticket));
        }

        [HttpPost]
        [Authorize(Roles = "Customer,Operator")]
        public async Task<IActionResult> CreateTicket([FromBody] Ticket model)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user.Role == "Customer")
                model.CustomerId = user.CustomerId!.Value;

            _context.Tickets.Add(model);
            await _context.SaveChangesAsync();

            return Ok(ApiResponse<Ticket>.Ok(model, "Chamado criado com sucesso."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Technical,Operator")]
        public async Task<IActionResult> UpdateTicket(Guid id, [FromBody] Ticket model)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket is null)
                return NotFound(ApiResponse<string>.Fail("Chamado não encontrado."));

            ticket.Title = model.Title;
            ticket.Description = model.Description;
            ticket.Status = model.Status;
            ticket.TechnicalId = model.TechnicalId;

            await _context.SaveChangesAsync();
            return Ok(ApiResponse<Ticket>.Ok(ticket, "Chamado atualizado com sucesso."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Operator")]
        public async Task<IActionResult> DeleteTicket(Guid id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket is null)
                return NotFound(ApiResponse<string>.Fail("Chamado não encontrado."));

            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();
            return Ok(ApiResponse<string>.Ok("Chamado excluído com sucesso."));
        }
    }
}