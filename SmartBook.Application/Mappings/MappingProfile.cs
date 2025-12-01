using AutoMapper;
using SmartBook.Application.DTOs;
using SmartBook.Domain.Entities;

namespace SmartBook.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ========== CLIENTE MAPPINGS ==========
            CreateMap<CreateClienteDto, Cliente>();
            CreateMap<UpdateClienteDto, Cliente>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<Cliente, ClienteDto>()
                .ForMember(dest => dest.Edad, opt => opt.MapFrom(src => src.Edad));

            // ========== USUARIO MAPPINGS ==========
            CreateMap<CreateUsuarioDto, Usuario>();
            CreateMap<UpdateUsuarioDto, Usuario>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<Usuario, UsuarioDto>(); // CORREGIDO: UsuarioDto en lugar de UsuariosDto

            // ========== LIBRO MAPPINGS ==========
            CreateMap<CreateLibroDto, Libro>();
            CreateMap<UpdateLibroDto, Libro>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<Libro, LibroDto>()
                .ForMember(dest => dest.StockDisponible, opt => opt.MapFrom(src => src.StockDisponible))
                .ForMember(dest => dest.Stock, opt => opt.MapFrom(src => src.Stock)); // Agregado Stock

            // ========== INGRESO MAPPINGS ==========
            CreateMap<CreateIngresoDto, Ingreso>();
            CreateMap<UpdateIngresoDto, Ingreso>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<Ingreso, IngresoDto>()
                .ForMember(dest => dest.LibroNombre, opt => opt.MapFrom(src => src.Libro.Nombre));

            // ========== VENTA MAPPINGS ==========
            CreateMap<CreateVentaDto, Venta>();
            CreateMap<Venta, VentaDto>()
                .ForMember(dest => dest.ClienteNombre, opt => opt.MapFrom(src => $"{src.Cliente.Nombres} {src.Cliente.Apellidos}"))
                .ForMember(dest => dest.ClienteIdentificacion, opt => opt.MapFrom(src => src.Cliente.Identificacion))
                .ForMember(dest => dest.UsuarioNombre, opt => opt.MapFrom(src => $"{src.Usuario.Nombres} {src.Usuario.Apellidos}"))
                .ForMember(dest => dest.Total, opt => opt.MapFrom(src => src.Total));

            CreateMap<CreateVentaDetalleDto, VentaDetalle>();
            CreateMap<VentaDetalle, VentaDetalleDto>()
                .ForMember(dest => dest.LibroNombre, opt => opt.MapFrom(src => src.Libro.Nombre))
                .ForMember(dest => dest.LibroNivel, opt => opt.MapFrom(src => src.Libro.Nivel))
                .ForMember(dest => dest.LibroTipo, opt => opt.MapFrom(src => src.Libro.Tipo))
                .ForMember(dest => dest.Subtotal, opt => opt.MapFrom(src => src.Subtotal));

            // ========== AUTH MAPPINGS ==========
            CreateMap<RegisterDto, CreateUsuarioDto>(); // Para convertir RegisterDto a CreateUsuarioDto
        }
    }
}