using AutoMapper;
using SmartBook.Application.DTOs;
using SmartBook.Application.Interfaces;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Exceptions;
using SmartBook.Domain.Interfaces;

namespace SmartBook.Application.Services
{
    public class LibroService : ILibroService
    {
        private readonly ILibroRepository _libroRepository;
        private readonly IMapper _mapper;

        public LibroService(ILibroRepository libroRepository, IMapper mapper)
        {
            _libroRepository = libroRepository;
            _mapper = mapper;
        }

        public async Task<LibroDto> CreateAsync(CreateLibroDto createDto)
        {
            var exists = await _libroRepository.ExistsByUniqueKeyAsync(
                createDto.Nombre, createDto.Nivel, createDto.Tipo, createDto.Edicion);

            if (exists)
                throw new BusinesException("Ya existe un libro con estos datos.", "LIBRO_DUPLICADO");

            var libro = _mapper.Map<Libro>(createDto);
            var createdLibro = await _libroRepository.AddAsync(libro);
            return _mapper.Map<LibroDto>(createdLibro);
        }

        public async Task<LibroDto?> GetByIdAsync(int id)
        {
            var libro = await _libroRepository.GetByIdAsync(id);
            return _mapper.Map<LibroDto?>(libro);
        }

        public async Task<IEnumerable<LibroDto>> GetAllAsync()
        {
            var libros = await _libroRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<LibroDto>>(libros);
        }

        public async Task<IEnumerable<LibroDto>> SearchAsync(string? nombre, string? nivel, string? tipo, string? editorial, string? edicion)
        {
            var libros = await _libroRepository.SearchAsync(nombre, nivel, tipo, editorial, edicion);
            return _mapper.Map<IEnumerable<LibroDto>>(libros);
        }

        public async Task<LibroDto> UpdateAsync(int id, UpdateLibroDto updateDto)
        {
            var libro = await _libroRepository.GetByIdAsync(id);
            if (libro == null)
                throw new BusinesException("Libro no encontrado.", "LIBRO_NO_ENCONTRADO");

            if (!string.IsNullOrEmpty(updateDto.Nombre) || !string.IsNullOrEmpty(updateDto.Nivel) ||
                !string.IsNullOrEmpty(updateDto.Tipo) || !string.IsNullOrEmpty(updateDto.Edicion))
            {
                var nombre = updateDto.Nombre ?? libro.Nombre;
                var nivel = updateDto.Nivel ?? libro.Nivel;
                var tipo = updateDto.Tipo ?? libro.Tipo;
                var edicion = updateDto.Edicion ?? libro.Edicion;

                var exists = await _libroRepository.ExistsByUniqueKeyAsync(nombre, nivel, tipo, edicion);
                if (exists)
                    throw new BusinesException("Ya existe un libro con estos datos.", "LIBRO_DUPLICADO");
            }

            _mapper.Map(updateDto, libro);
            var updatedLibro = await _libroRepository.UpdateAsync(libro);
            return _mapper.Map<LibroDto>(updatedLibro);
        }
    }
}