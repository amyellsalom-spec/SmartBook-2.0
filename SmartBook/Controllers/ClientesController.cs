using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.DTOs;
using SmartBook.Application.Interfaces;

namespace SmartBookAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // [Authorize]//
    [AllowAnonymous]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteService _clienteService;

        public ClientesController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpPost]
        public async Task<ActionResult<ClienteDto>> CreateCliente([FromBody] CreateClienteDto createDto)
        {
            try
            {
                var result = await _clienteService.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetClienteByIdentificacion), new { identificacion = result.Identificacion }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "CLIENTE_CREATE_ERROR" });
            }
        }

        [HttpGet("{identificacion}")]
        public async Task<ActionResult<ClienteDto>> GetClienteByIdentificacion(string identificacion)
        {
            try
            {
                var result = await _clienteService.GetByIdentificacionAsync(identificacion);
                if (result == null)
                    return NotFound(new { message = "Cliente no encontrado." });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "CLIENTE_GET_ERROR" });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClienteDto>>> GetClientes([FromQuery] string? nombres = null, [FromQuery] string? email = null)
        {
            try
            {
                var result = await _clienteService.SearchAsync(nombres, email);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "CLIENTE_SEARCH_ERROR" });
            }
        }

        [HttpPut("{identificacion}")]
        public async Task<ActionResult<ClienteDto>> UpdateCliente(string identificacion, [FromBody] UpdateClienteDto updateDto)
        {
            try
            {
                var result = await _clienteService.UpdateAsync(identificacion, updateDto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "CLIENTE_UPDATE_ERROR" });
            }
        }
    }
}