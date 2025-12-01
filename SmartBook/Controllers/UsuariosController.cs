using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.DTOs;
using SmartBook.Application.Interfaces;
using System.Security.Claims;

namespace SmartBookAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]//
    [AllowAnonymous]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UsuarioDto>> CreateUsuario([FromBody] CreateUsuarioDto createDto)
        {
            try
            {
                /*
                VALIDACIONES REQUERIDAS POR EL PDF:
                • Identificación: Debe ser único ✓
                • Contraseña: Encriptada, longitud mínima 8 caracteres ✓  
                • Nombres: No vacío, sin acentos ✓
                • Correo: Único, solo institucionales (@cecar.edu.co) ✓
                • Rol (Admin/Vendedor) ✓
                */

                var result = await _usuarioService.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetUsuarios), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "USUARIO_CREATE_ERROR" });
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<UsuarioDto>>> GetUsuarios([FromQuery] string? nombres = null, [FromQuery] string? rol = null)
        {
            try
            {
                var result = await _usuarioService.SearchAsync(nombres, rol);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "USUARIO_SEARCH_ERROR" });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UsuarioDto>> UpdateUsuario(int id, [FromBody] UpdateUsuarioDto updateDto)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var result = await _usuarioService.UpdateAsync(id, updateDto, currentUserId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "USUARIO_UPDATE_ERROR" });
            }
        }
    }
}