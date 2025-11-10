using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SupportTickets.API.Data;
using SupportTickets.API.DTOs;
using SupportTickets.API.Entities;
using SupportTickets.API.Services;
using SupportTickets.Domain.Common;
using SupportTickets.Domain.Entities;

namespace SupportTickets.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController(UserManager<ApplicationUser> userManager, TokenService tokenService, ApplicationDbContext context) : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly TokenService _tokenService = tokenService;
        private readonly ApplicationDbContext _context = context;

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email.ToUpperInvariant());
            if (user is null)
                return Unauthorized(ApiResponse<string>.Fail("Usuário não encontrado."));

            var valid = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!valid)
                return Unauthorized(ApiResponse<string>.Fail("Senha incorreta."));

            var token = _tokenService.GenerateToken(user);

            var response = new LoginResponse
            {
                Token = token,
                Role = user.Role,
                UserName = user.UserName ?? user.Email ?? ""
            };

            return Ok(ApiResponse<LoginResponse>.Ok(response, "Login realizado com sucesso."));
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest model)
        {
            // Validação de e-mail único
            if (await _userManager.FindByEmailAsync(model.Email.ToUpperInvariant()) is not null)
                return BadRequest(ApiResponse<string>.Fail("E-mail já está em uso."));

            // 2. Criar Tenant (Customer)
            var customer = new Customer
            {
                Name = model.Email.Split('@')[0],
                Email = model.Email
            };
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            // 3. Criar usuário Admin vinculado ao tenant
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                Role = "Admin",
                CustomerId = customer.Id
            };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return BadRequest(ApiResponse<string>.Fail("Falha ao registrar usuário.", errors));
            }

            return Ok(ApiResponse<string>.Ok(user.Email, "Conta criada com sucesso como Administrador."));
        }
    }
}