using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.Interfaces;
using SmartBook.Domain.Interfaces;

namespace SmartBookAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // [Authorize]//
    [AllowAnonymous]
    public class InventariosController : ControllerBase
    {
        private readonly ILibroRepository _libroRepository;

        public InventariosController(ILibroRepository libroRepository)
        {
            _libroRepository = libroRepository;
        }

        [HttpGet]
        public async Task<ActionResult> GetInventario()
        {
            try
            {
                var libros = await _libroRepository.GetAllAsync();
                var inventario = libros.Select(l => new
                {
                    l.Id,
                    l.Nombre,
                    l.Nivel,
                    l.Tipo,
                    l.Editorial,
                    l.Edicion,
                    l.Precio,
                    Stock = l.Stock,
                    EstadoStock = l.Stock > 10 ? "Suficiente" : l.Stock > 0 ? "Bajo" : "Agotado"
                });

                return Ok(inventario);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "INVENTARIO_GET_ERROR" });
            }
        }

        [HttpGet("{lote}")]
        public async Task<ActionResult> GetInventarioByLote(string lote)
        {
            try
            {
                var libros = await _libroRepository.GetAllAsync();
                var inventario = libros.Select(l => new
                {
                    l.Id,
                    l.Nombre,
                    l.Nivel,
                    l.Tipo,
                    l.Editorial,
                    l.Edicion,
                    l.Precio,
                    Stock = l.Stock,
                    EstadoStock = l.Stock > 10 ? "Suficiente" : l.Stock > 0 ? "Bajo" : "Agotado"
                });

                return Ok(inventario);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, code = "INVENTARIO_GET_ERROR" });
            }
        }
    }
}