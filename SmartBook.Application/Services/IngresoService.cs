using AutoMapper;
using SmartBook.Application.DTOs;
using SmartBook.Application.Interfaces;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Exceptions;
using SmartBook.Domain.Interfaces;

namespace SmartBook.Application.Services
{
    public class IngresoService : IIngresoService
    {
        private readonly IIngresoRepository _ingresoRepository;
        private readonly ILibroRepository _libroRepository;
        private readonly IMapper _mapper;

        public IngresoService(IIngresoRepository ingresoRepository, ILibroRepository libroRepository, IMapper mapper)
        {
            _ingresoRepository = ingresoRepository;
            _libroRepository = libroRepository;
            _mapper = mapper;
        }

        public async Task<IngresoDto> CreateAsync(CreateIngresoDto createDto)
        {
            // Validar que el libro existe
            var libro = await _libroRepository.GetByIdAsync(createDto.LibroId);
            if (libro == null)
                throw new BusinesException("Libro no encontrado.", "LIBRO_NO_ENCONTRADO");

            // Validar valores positivos
            if (createDto.Unidades <= 0)
                throw new BusinesException("Las unidades deben ser mayores a 0.", "UNIDADES_INVALIDAS");

            if (createDto.ValorCompra <= 0)
                throw new BusinesException("El valor de compra debe ser mayor a 0.", "VALOR_COMPRA_INVALIDO");

            if (createDto.ValorVentaPublico <= 0)
                throw new BusinesException("El valor de venta al público debe ser mayor a 0.", "VALOR_VENTA_INVALIDO");

            var ingreso = _mapper.Map<Ingreso>(createDto);

            // Generar lote automático
            ingreso.Lote = await _ingresoRepository.GenerateNextLoteAsync();
            ingreso.Fecha = DateTime.UtcNow;

            // 1. CREAR EL INGRESO
            var createdIngreso = await _ingresoRepository.AddAsync(ingreso);

            // 2. ✅ ACTUALIZAR STOCK DEL LIBRO (LÍNEA QUE FALTABA)
            libro.Stock += createDto.Unidades;
            await _libroRepository.UpdateAsync(libro);

            return _mapper.Map<IngresoDto>(createdIngreso);
        }

        public async Task<IngresoDto?> GetByIdAsync(int id)
        {
            var ingreso = await _ingresoRepository.GetByIdAsync(id);
            return _mapper.Map<IngresoDto?>(ingreso);
        }

        public async Task<IEnumerable<IngresoDto>> SearchAsync(DateTime? desde, DateTime? hasta, string? lote, int? libroId)
        {
            var ingresos = await _ingresoRepository.SearchAsync(desde, hasta, lote, libroId);
            return _mapper.Map<IEnumerable<IngresoDto>>(ingresos);
        }

        public async Task<IEnumerable<IngresoDto>> GetByFechaRangeAsync(DateTime desde, DateTime hasta)
        {
            var ingresos = await _ingresoRepository.GetByFechaRangeAsync(desde, hasta);
            return _mapper.Map<IEnumerable<IngresoDto>>(ingresos);
        }

        public async Task<IEnumerable<IngresoDto>> GetByLibroIdAsync(int libroId)
        {
            // Validar que el libro existe
            var libro = await _libroRepository.GetByIdAsync(libroId);
            if (libro == null)
                throw new BusinesException("Libro no encontrado.", "LIBRO_NO_ENCONTRADO");

            var ingresos = await _ingresoRepository.GetByLibroIdAsync(libroId);
            return _mapper.Map<IEnumerable<IngresoDto>>(ingresos);
        }
    }
}