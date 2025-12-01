using AutoMapper;
using SmartBook.Application.DTOs;
using SmartBook.Application.Interfaces;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Exceptions;
using SmartBook.Domain.Interfaces;
using System.Globalization;
using System.Text;

namespace SmartBook.Application.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _clienteRepository;
        private readonly IMapper _mapper;

        public ClienteService(IClienteRepository clienteRepository, IMapper mapper)
        {
            _clienteRepository = clienteRepository;
            _mapper = mapper;
        }

        public async Task<ClienteDto> CreateAsync(CreateClienteDto createDto)
        {
            var edad = DateTime.Now.Year - createDto.FechaNacimiento.Year;
            if (edad < 14)
                throw new BusinesException("El cliente debe tener al menos 14 años.", "CLIENTE_EDAD_INVALIDA");

            if (await _clienteRepository.ExistsByIdentificacionAsync(createDto.Identificacion))
                throw new BusinesException("Ya existe un cliente con esta identificación.", "CLIENTE_ID_DUPLICADO");

            if (await _clienteRepository.ExistsByEmailAsync(createDto.Email))
                throw new BusinesException("Ya existe un cliente con este email.", "CLIENTE_EMAIL_DUPLICADO");

            if (await _clienteRepository.ExistsByCelularAsync(createDto.Celular))
                throw new BusinesException("Ya existe un cliente con este celular.", "CLIENTE_CELULAR_DUPLICADO");

            if (createDto.Celular.Length != 10 || !createDto.Celular.All(char.IsDigit))
                throw new BusinesException("El celular debe tener 10 dígitos.", "CLIENTE_CELULAR_INVALIDO");

            if (!IsValidEmail(createDto.Email))
                throw new BusinesException("El formato del email es inválido.", "CLIENTE_EMAIL_INVALIDO");

            var cliente = _mapper.Map<Cliente>(createDto);
            cliente.Nombres = RemoveAccents(createDto.Nombres);
            cliente.Apellidos = RemoveAccents(createDto.Apellidos);

            var createdCliente = await _clienteRepository.AddAsync(cliente);
            return _mapper.Map<ClienteDto>(createdCliente);
        }

        public async Task<ClienteDto?> GetByIdentificacionAsync(string identificacion)
        {
            var cliente = await _clienteRepository.GetByIdentificacionAsync(identificacion);
            return _mapper.Map<ClienteDto?>(cliente);
        }

        public async Task<IEnumerable<ClienteDto>> SearchAsync(string? nombres = null, string? email = null)
        {
            var clientes = await _clienteRepository.SearchAsync(nombres, email);
            return _mapper.Map<IEnumerable<ClienteDto>>(clientes);
        }

        public async Task<ClienteDto> UpdateAsync(string identificacion, UpdateClienteDto updateDto)
        {
            var cliente = await _clienteRepository.GetByIdentificacionAsync(identificacion);
            if (cliente == null)
                throw new BusinesException("Cliente no encontrado.", "CLIENTE_NO_ENCONTRADO");

            if (updateDto.FechaNacimiento.HasValue)
            {
                var edad = DateTime.Now.Year - updateDto.FechaNacimiento.Value.Year;
                if (edad < 14)
                    throw new BusinesException("El cliente debe tener al menos 14 años.", "CLIENTE_EDAD_INVALIDA");
            }

            _mapper.Map(updateDto, cliente);

            if (!string.IsNullOrEmpty(updateDto.Nombres))
                cliente.Nombres = RemoveAccents(updateDto.Nombres);
            if (!string.IsNullOrEmpty(updateDto.Apellidos))
                cliente.Apellidos = RemoveAccents(updateDto.Apellidos);

            var updatedCliente = await _clienteRepository.UpdateAsync(cliente);
            return _mapper.Map<ClienteDto>(updatedCliente);
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private static string RemoveAccents(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;

            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}