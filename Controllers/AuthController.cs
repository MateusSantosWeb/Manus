using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WishListAPI.Models;
using WishListAPI.DTOs;
using WishListAPI.Services;

namespace WishListAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly AuthService _authService;

        public AuthController(UserManager<User> userManager, SignInManager<User> signInManager, AuthService authService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            // Alterado de "Namorado" (string) para UserRole.Namorado (Enum)
            var user = new User 
            { 
                UserName = model.Email, 
                Email = model.Email, 
                Nome = model.Nome, 
                Role = UserRole.Namorado, // Ajustado para o seu Enum personalizado
                CreatedAt = DateTime.UtcNow 
            };

            var result = await _userManager.CreateAsync(user, model.Senha);

            if (result.Succeeded)
                return Ok(new { Message = "Usuário criado com sucesso!" });

            return BadRequest(result.Errors);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            
            if (user != null && await _userManager.CheckPasswordAsync(user, model.Senha))
            {
                var token = _authService.GenerateJwtToken(user);
                
                // Retorna os dados que o seu Frontend (WishListWeb) espera receber no Session
                return Ok(new 
                { 
                    Token = token, 
                    Nome = user.Nome, 
                    Role = user.Role.ToString() // Convertemos para string apenas na resposta do JSON
                });
            }

            return Unauthorized("E-mail ou senha inválidos");
        }
    }
}