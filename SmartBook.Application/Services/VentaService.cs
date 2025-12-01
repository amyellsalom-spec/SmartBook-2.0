using AutoMapper;
using SmartBook.Application.DTOs;
using SmartBook.Application.Interfaces;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Exceptions;
using SmartBook.Domain.Interfaces;

namespace SmartBook.Application.Services
{
    public class VentaService : IVentaService
    {
        private readonly IVentaRepository _ventaRepository;
        private readonly IClienteRepository _clienteRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly ILibroRepository _libroRepository;
        private readonly IIngresoRepository _ingresoRepository; // ← NUEVA DEPENDENCIA
        private readonly IEmailService _emailService;
        private readonly IMapper _mapper;

        public VentaService(
            IVentaRepository ventaRepository,
            IClienteRepository clienteRepository,
            IUsuarioRepository usuarioRepository,
            ILibroRepository libroRepository,
            IIngresoRepository ingresoRepository, // ← NUEVO PARÁMETRO
            IEmailService emailService,
            IMapper mapper)
        {
            _ventaRepository = ventaRepository;
            _clienteRepository = clienteRepository;
            _usuarioRepository = usuarioRepository;
            _libroRepository = libroRepository;
            _ingresoRepository = ingresoRepository; // ← NUEVA ASIGNACIÓN
            _emailService = emailService;
            _mapper = mapper;
        }

        public async Task<VentaDto> CreateAsync(CreateVentaDto createDto, int usuarioId)
        {
            // Validar número de recibo único
            if (await _ventaRepository.ExistsByNumeroReciboAsync(createDto.NumeroReciboPago))
                throw new BusinesException("Ya existe una venta con este número de recibo.", "VENTA_RECIBO_DUPLICADO");

            // Validar que el cliente existe
            var cliente = await _clienteRepository.GetByIdAsync(createDto.ClienteId);
            if (cliente == null)
                throw new BusinesException("Cliente no encontrado.", "CLIENTE_NO_ENCONTRADO");

            // Validar que el usuario existe
            var usuario = await _usuarioRepository.GetByIdAsync(usuarioId);
            if (usuario == null)
                throw new BusinesException("Usuario no encontrado.", "USUARIO_NO_ENCONTRADO");

            var venta = new Venta
            {
                NumeroReciboPago = createDto.NumeroReciboPago,
                ClienteId = createDto.ClienteId,
                UsuarioId = usuarioId,
                Observaciones = createDto.Observaciones,
                Fecha = DateTime.UtcNow
            };

            // Validar y agregar detalles
            foreach (var detalleDto in createDto.Detalles)
            {
                await AddDetalleToVentaAsync(venta, detalleDto);
            }

            // Validar que hay detalles
            if (!venta.VentasDetalles.Any())
                throw new BusinesException("La venta debe tener al menos un libro.", "VENTA_SIN_DETALLES");

            var createdVenta = await _ventaRepository.AddAsync(venta);

            // Enviar email de confirmación al cliente
            await _emailService.SendSaleConfirmationEmailAsync(cliente.Email, cliente.Nombres, createdVenta);

            return _mapper.Map<VentaDto>(createdVenta);
        }

        private async Task AddDetalleToVentaAsync(Venta venta, CreateVentaDetalleDto detalleDto)
        {
            // Validar libro
            var libro = await _libroRepository.GetByIdAsync(detalleDto.LibroId);
            if (libro == null)
                throw new BusinesException($"Libro con ID {detalleDto.LibroId} no encontrado.", "LIBRO_NO_ENCONTRADO");

            // Validar stock disponible
            var stockDisponible = libro.Stock;
            if (detalleDto.Unidades <= 0)
                throw new BusinesException($"Las unidades para {libro.Nombre} deben ser mayores a 0.", "UNIDADES_INVALIDAS");

            if (detalleDto.Unidades > stockDisponible)
                throw new BusinesException($"Stock insuficiente para {libro.Nombre}. Disponible: {stockDisponible}, Solicitado: {detalleDto.Unidades}", "STOCK_INSUFICIENTE");

            // ✅ SOLUCIÓN CORREGIDA: BUSCAR PRECIO EN INGRESOS CON REPOSITORIO
            var ingresosDelLibro = await _ingresoRepository.GetByLibroIdAsync(detalleDto.LibroId);
            var ultimoIngreso = ingresosDelLibro
                .Where(i => i.Activo)
                .OrderByDescending(i => i.Fecha)
                .FirstOrDefault();

            decimal precioUnitario;

            if (ultimoIngreso != null)
            {
                // Usar precio del último ingreso
                precioUnitario = ultimoIngreso.ValorVentaPublico;
            }
            else if (libro.Precio > 0)
            {
                // Usar precio del libro como fallback
                precioUnitario = libro.Precio;
            }
            else
            {
                // Precio por defecto
                precioUnitario = 45000;
            }

            var detalle = new VentaDetalle
            {
                LibroId = detalleDto.LibroId,
                Unidades = detalleDto.Unidades,
                PrecioUnitario = precioUnitario
            };

            venta.VentasDetalles.Add(detalle);

            // Actualizar stock del libro
            libro.Stock -= detalleDto.Unidades;
            await _libroRepository.UpdateAsync(libro);
        }

        public async Task<VentaDto?> GetByIdAsync(int id)
        {
            var venta = await _ventaRepository.GetByIdAsync(id);
            return _mapper.Map<VentaDto?>(venta);
        }

        public async Task<VentaDto?> GetByNumeroReciboAsync(string numeroRecibo)
        {
            var venta = await _ventaRepository.GetByNumeroReciboAsync(numeroRecibo);
            return _mapper.Map<VentaDto?>(venta);
        }

        public async Task<IEnumerable<VentaDto>> SearchAsync(DateTime? desde, DateTime? hasta, string? clienteIdentificacion, int? libroId)
        {
            var ventas = await _ventaRepository.SearchAsync(desde, hasta, clienteIdentificacion, libroId);
            return _mapper.Map<IEnumerable<VentaDto>>(ventas);
        }
    }
}