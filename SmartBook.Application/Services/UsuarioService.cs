using AutoMapper;
using SmartBook.Application.DTOs;
using SmartBook.Application.Interfaces;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Exceptions;
using SmartBook.Domain.Interfaces;

namespace SmartBook.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;
        private readonly IPasswordHasher _passwordHasher;

        public UsuarioService(IUsuarioRepository usuarioRepository, IMapper mapper,
                            IEmailService emailService, IPasswordHasher passwordHasher)
        {
            _usuarioRepository = usuarioRepository;
            _mapper = mapper;
            _emailService = emailService;
            _passwordHasher = passwordHasher;
        }

        public async Task<UsuarioDto> CreateAsync(CreateUsuarioDto createDto)
        {
            if (await _usuarioRepository.ExistsByIdentificacionAsync(createDto.Identificacion))
                throw new BusinesException("Ya existe un usuario con esta identificación.", "USUARIO_ID_DUPLICADO");

            if (await _usuarioRepository.ExistsByEmailAsync(createDto.Email))
                throw new BusinesException("Ya existe un usuario con este email.", "USUARIO_EMAIL_DUPLICADO");

            if (!IsValidInstitutionalEmail(createDto.Email))
                throw new BusinesException("Solo se aceptan correos institucionales.", "USUARIO_EMAIL_INSTITUCIONAL");

            if (createDto.Password.Length < 8)
                throw new BusinesException("La contraseña debe tener al menos 8 caracteres.", "USUARIO_PASSWORD_CORTA");

            var usuario = _mapper.Map<Usuario>(createDto);
            usuario.Nombres = RemoveAccents(createDto.Nombres);
            usuario.Apellidos = RemoveAccents(createDto.Apellidos);
            usuario.PasswordHash = _passwordHasher.HashPassword(createDto.Password);
            usuario.TokenVerificacion = GenerateToken();
            usuario.TokenExpiracion = DateTime.UtcNow.AddHours(1);

            var createdUsuario = await _usuarioRepository.AddAsync(usuario);
            await _emailService.SendVerificationEmailAsync(createdUsuario.Email, createdUsuario.TokenVerificacion);

            return _mapper.Map<UsuarioDto>(createdUsuario);
        }

        public async Task<UsuarioDto> RegisterAsync(RegisterDto registerDto)
        {
            var createDto = new CreateUsuarioDto
            {
                Identificacion = registerDto.Identificacion,
                Nombres = registerDto.Nombres,
                Apellidos = registerDto.Apellidos,
                Email = registerDto.Email,
                Password = registerDto.Password,
                Rol = registerDto.Rol
            };

            return await CreateAsync(createDto);
        }

        public async Task<bool> ConfirmEmailAsync(string token)
        {
            var usuario = await _usuarioRepository.GetByTokenVerificacionAsync(token);
            if (usuario == null || usuario.TokenExpiracion < DateTime.UtcNow)
                return false;

            usuario.EmailConfirmado = true;
            usuario.TokenVerificacion = null;
            usuario.TokenExpiracion = null;

            await _usuarioRepository.UpdateAsync(usuario);
            await _emailService.SendWelcomeEmailAsync(usuario.Email, usuario.Nombres);

            return true;
        }

        public async Task<bool> ForgotPasswordAsync(string email)
        {
            var usuario = await _usuarioRepository.GetByEmailAsync(email);
            if (usuario == null) return true;

            usuario.TokenResetPassword = GenerateToken();
            usuario.TokenResetExpiracion = DateTime.UtcNow.AddHours(1);

            await _usuarioRepository.UpdateAsync(usuario);
            await _emailService.SendPasswordResetEmailAsync(usuario.Email, usuario.TokenResetPassword);

            return true;
        }

        public async Task<bool> ResetPasswordAsync(string token, string newPassword)
        {
            var usuario = await _usuarioRepository.GetByTokenResetAsync(token);
            if (usuario == null || usuario.TokenResetExpiracion < DateTime.UtcNow)
                return false;

            if (newPassword.Length < 8)
                throw new BusinesException("La contraseña debe tener al menos 8 caracteres.", "USUARIO_PASSWORD_CORTA");

            usuario.PasswordHash = _passwordHasher.HashPassword(newPassword);
            usuario.TokenResetPassword = null;
            usuario.TokenResetExpiracion = null;

            await _usuarioRepository.UpdateAsync(usuario);
            await _emailService.SendPasswordChangedNotificationAsync(usuario.Email);

            return true;
        }

        public async Task<IEnumerable<UsuarioDto>> SearchAsync(string? nombres = null, string? rol = null)
        {
            var usuarios = await _usuarioRepository.SearchAsync(nombres, rol);
            return _mapper.Map<IEnumerable<UsuarioDto>>(usuarios);
        }

        public async Task<UsuarioDto> UpdateAsync(int id, UpdateUsuarioDto updateDto, int currentUserId)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(id);
            if (usuario == null)
                throw new BusinesException("Usuario no encontrado.", "USUARIO_NO_ENCONTRADO");

            var currentUser = await _usuarioRepository.GetByIdAsync(currentUserId);
            if (currentUser?.Rol != "Admin" && updateDto.Rol == "Admin")
                throw new BusinesException("No tiene permisos para asignar rol de administrador.", "USUARIO_SIN_PERMISOS");

            _mapper.Map(updateDto, usuario);

            if (!string.IsNullOrEmpty(updateDto.Nombres))
                usuario.Nombres = RemoveAccents(updateDto.Nombres);
            if (!string.IsNullOrEmpty(updateDto.Apellidos))
                usuario.Apellidos = RemoveAccents(updateDto.Apellidos);

            var updatedUsuario = await _usuarioRepository.UpdateAsync(usuario);
            return _mapper.Map<UsuarioDto>(updatedUsuario);
        }

        private static bool IsValidInstitutionalEmail(string email)
        {
            return email.EndsWith("@cecar.edu.co", StringComparison.OrdinalIgnoreCase) ||
                   email.EndsWith("@unicecar.edu.co", StringComparison.OrdinalIgnoreCase);
        }

        private static string GenerateToken()
        {
            return Convert.ToBase64String(Guid.NewGuid().ToByteArray())
                .Replace("=", "")
                .Replace("+", "")
                .Replace("/", "");
        }

        private static string RemoveAccents(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;

            var normalizedString = text.Normalize(System.Text.NormalizationForm.FormD);
            var stringBuilder = new System.Text.StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(System.Text.NormalizationForm.FormC);
        }
    }
}