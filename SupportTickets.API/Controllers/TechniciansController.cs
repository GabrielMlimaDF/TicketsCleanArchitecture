using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportTickets.API.Data;
using SupportTickets.API.DTOs;
using SupportTickets.API.Entities;
using SupportTickets.Domain.Common;
using SupportTickets.Domain.Entities;

namespace SupportTickets.API.Controllers
{
    [ApiController]
    [Route("api/v1/technicians")]
    [Authorize(Roles = "Admin,Operator")]
    public class TechniciansController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly ApplicationDbContext _context = context;

        // 🔹 Lista todos os técnicos do tenant do operador logado
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customerIdClaim = User.FindFirst("CustomerId")?.Value;
            if (string.IsNullOrEmpty(customerIdClaim))
                return Forbid("CustomerId não encontrado no token.");

            var tenantId = Guid.Parse(customerIdClaim);

            var technicians = await _userManager.Users
                .Where(u => u.CustomerId == tenantId && u.Role == "Technical")
                .Select(u => new { u.Id, u.Email, u.UserName, u.Role })
                .ToListAsync();

            return Ok(ApiResponse<object>.Ok(technicians));
        }

        // 🔹 Cria um novo técnico vinculado ao tenant
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RegisterRequest model)
        {
            // 1️⃣ Garante que o e-mail seja único
            if (await _userManager.FindByEmailAsync(model.Email.ToUpperInvariant()) is not null)
                return BadRequest(ApiResponse<string>.Fail("E-mail já está em uso."));

            // 2️⃣ Obtém o CustomerId do operador logado
            var customerIdClaim = User.FindFirst("CustomerId")?.Value;
            if (string.IsNullOrEmpty(customerIdClaim))
                return Forbid("CustomerId não encontrado no token.");

            var tenantId = Guid.Parse(customerIdClaim);

            // 3️⃣ Cria o usuário com Role = Technical
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                Role = "Technical",
                CustomerId = tenantId
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return BadRequest(ApiResponse<string>.Fail("Falha ao criar técnico.", errors));
            }

            return Ok(ApiResponse<string>.Ok(user.Email, "Técnico criado com sucesso."));
        }

        // 🔹 Deleta um técnico vinculado ao tenant
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var customerIdClaim = User.FindFirst("CustomerId")?.Value;
            if (string.IsNullOrEmpty(customerIdClaim))
                return Forbid("CustomerId não encontrado no token.");

            var tenantId = Guid.Parse(customerIdClaim);

            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.Id == id && u.CustomerId == tenantId && u.Role == "Technical");

            if (user is null)
                return NotFound(ApiResponse<string>.Fail("Técnico não encontrado."));

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
                return BadRequest(ApiResponse<string>.Fail("Falha ao excluir técnico."));

            return Ok(ApiResponse<string>.Ok("Técnico excluído com sucesso."));
        }
    }
}