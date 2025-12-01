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
    public class VentasController : ControllerBase
    {
        private readonly IVentaService _ventaService;

        public VentasController(IVentaService ventaService)
        {
            _ventaService = ventaService;
        }

        [HttpPost]
        public async Task<ActionResult<VentaDto>> CreateVenta([FromBody] CreateVentaDto createDto)
        {
            try
            {
                // UsuarioId fijo temporalmente (ID del admin)
                var usuarioId = 1;

                var result = await _ventaService.CreateAsync(createDto, usuarioId);
                return CreatedAtAction(nameof(GetVenta), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "VENTA_CREATE_ERROR" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<VentaDto>> GetVenta(int id)
        {
            try
            {
                var result = await _ventaService.GetByIdAsync(id);
                if (result == null)
                    return NotFound(new { message = "Venta no encontrada." });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "VENTA_GET_ERROR" });
            }
        }

        [HttpGet("recibo/{numeroRecibo}")]
        public async Task<ActionResult<VentaDto>> GetVentaByRecibo(string numeroRecibo)
        {
            try
            {
                var result = await _ventaService.GetByNumeroReciboAsync(numeroRecibo);
                if (result == null)
                    return NotFound(new { message = "Venta no encontrada." });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "VENTA_GET_ERROR" });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VentaDto>>> GetVentas(
            [FromQuery] DateTime? desde = null,
            [FromQuery] DateTime? hasta = null,
            [FromQuery] string? clienteIdentificacion = null,
            [FromQuery] int? libroId = null)
        {
            try
            {
                var result = await _ventaService.SearchAsync(desde, hasta, clienteIdentificacion, libroId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "VENTA_SEARCH_ERROR" });
            }
        }
    }
}