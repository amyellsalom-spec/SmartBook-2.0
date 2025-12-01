using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.DTOs;
using SmartBook.Application.Interfaces;

namespace SmartBookAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize(Roles = "Admin")]//
    [AllowAnonymous]
    public class IngresosController : ControllerBase
    {
        private readonly IIngresoService _ingresoService;

        public IngresosController(IIngresoService ingresoService)
        {
            _ingresoService = ingresoService;
        }

        [HttpPost]
        public async Task<ActionResult<IngresoDto>> CreateIngreso([FromBody] CreateIngresoDto createDto)
        {
            try
            {
                /*
                Atributos y validaciones:
                • Id* (automático)
                • Fecha (Se toma del sistema) ✓
                • Libro (Un libro puede estar presente en varios lotes) ✓
                • Lote (Numero) - generado automáticamente ✓
                • Unidades ✓
                • Valor Compra (Numero mayor que 0) ✓
                • ValorVentaPublico(Numero mayor que 0) ✓
                */

                var result = await _ingresoService.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetIngreso), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "INGRESO_CREATE_ERROR" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IngresoDto>> GetIngreso(int id)
        {
            try
            {
                var result = await _ingresoService.GetByIdAsync(id);
                if (result == null)
                    return NotFound(new { message = "Ingreso no encontrado." });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "INGRESO_GET_ERROR" });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<IngresoDto>>> GetIngresos(
            [FromQuery] DateTime? desde = null,
            [FromQuery] DateTime? hasta = null,
            [FromQuery] string? lote = null,
            [FromQuery] int? libroId = null)
        {
            try
            {
                var result = await _ingresoService.SearchAsync(desde, hasta, lote, libroId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "INGRESO_SEARCH_ERROR" });
            }
        }

        [HttpGet("fecha")]
        public async Task<ActionResult<IEnumerable<IngresoDto>>> GetIngresosByFecha(
            [FromQuery] DateTime desde,
            [FromQuery] DateTime hasta)
        {
            try
            {
                var result = await _ingresoService.GetByFechaRangeAsync(desde, hasta);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "INGRESO_SEARCH_ERROR" });
            }
        }

        [HttpGet("libro/{libroId}")]
        public async Task<ActionResult<IEnumerable<IngresoDto>>> GetIngresosByLibro(int libroId)
        {
            try
            {
                var result = await _ingresoService.GetByLibroIdAsync(libroId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "INGRESO_SEARCH_ERROR" });
            }
        }
    }
}