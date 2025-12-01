using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.DTOs;
using SmartBook.Application.Interfaces;

namespace SmartBookAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]//
    [AllowAnonymous]
    public class LibrosController : ControllerBase
    {
        private readonly ILibroService _libroService;

        public LibrosController(ILibroService libroService)
        {
            _libroService = libroService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<LibroDto>> CreateLibro([FromBody] CreateLibroDto createDto)
        {
            try
            {
                var result = await _libroService.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetLibro), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "LIBRO_CREATE_ERROR" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LibroDto>> GetLibro(int id)
        {
            try
            {
                var result = await _libroService.GetByIdAsync(id);
                if (result == null)
                    return NotFound(new { message = "Libro no encontrado." });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "LIBRO_GET_ERROR" });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LibroDto>>> GetLibros([FromQuery] string? nombre = null, [FromQuery] string? nivel = null, [FromQuery] string? tipo = null, [FromQuery] string? editorial = null, [FromQuery] string? edicion = null)
        {
            try
            {
                var result = await _libroService.SearchAsync(nombre, nivel, tipo, editorial, edicion);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "LIBRO_SEARCH_ERROR" });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<LibroDto>> UpdateLibro(int id, [FromBody] UpdateLibroDto updateDto)
        {
            try
            {
                var result = await _libroService.UpdateAsync(id, updateDto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "LIBRO_UPDATE_ERROR" });
            }
        }

        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<LibroDto>>> GetAllLibros()
        {
            try
            {
                var result = await _libroService.GetAllAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "LIBRO_GET_ALL_ERROR" });
            }
        }
    }
}