using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.DTOs;
using SmartBook.Application.Interfaces;

namespace SmartBookAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUsuarioService _usuarioService;

        public AuthController(IAuthService authService, IUsuarioService usuarioService)
        {
            _authService = authService;
            _usuarioService = usuarioService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto loginDto)
        {
            try
            {
                var result = await _authService.LoginAsync(loginDto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "AUTH_ERROR" });
            }
        }

        [HttpPost("register")]
        public async Task<ActionResult<UsuarioDto>> Register([FromBody] RegisterDto registerDto)
        {
            try
            {
                var result = await _usuarioService.RegisterAsync(registerDto);
                return CreatedAtAction(nameof(Register), result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "REGISTER_ERROR" });
            }
        }

        [HttpPost("confirm-email")]
        public async Task<ActionResult> ConfirmEmail([FromBody] ConfirmEmailDto confirmDto)
        {
            try
            {
                var result = await _usuarioService.ConfirmEmailAsync(confirmDto.Token);
                if (result)
                    return Ok(new { message = "Email confirmado exitosamente." });
                else
                    return BadRequest(new { message = "Token inválido o expirado." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "EMAIL_CONFIRM_ERROR" });
            }
        }

        [HttpPost("forgot-password")]
        public async Task<ActionResult> ForgotPassword([FromBody] ForgotPasswordDto forgotDto)
        {
            try
            {
                await _usuarioService.ForgotPasswordAsync(forgotDto.Email);
                return Ok(new { message = "Se ha enviado un enlace para restablecer la contraseña a su email." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "FORGOT_PASSWORD_ERROR" });
            }
        }

        [HttpPost("reset-password")]
        public async Task<ActionResult> ResetPassword([FromBody] ResetPasswordDto resetDto)
        {
            try
            {
                var result = await _usuarioService.ResetPasswordAsync(resetDto.Token, resetDto.NewPassword);
                if (result)
                    return Ok(new { message = "Contraseña restablecida exitosamente." });
                else
                    return BadRequest(new { message = "Token inválido o expirado." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "RESET_PASSWORD_ERROR" });
            }
        }
    }
}