using SmartBook.Application.DTOs;

namespace SmartBook.Application.Interfaces
{
    public interface IUsuarioService
    {
        Task<UsuarioDto> CreateAsync(CreateUsuarioDto createDto);
        Task<UsuarioDto> RegisterAsync(RegisterDto registerDto);
        Task<bool> ConfirmEmailAsync(string token);
        Task<bool> ForgotPasswordAsync(string email);
        Task<bool> ResetPasswordAsync(string token, string newPassword);
        Task<IEnumerable<UsuarioDto>> SearchAsync(string? nombres = null, string? rol = null);
        Task<UsuarioDto> UpdateAsync(int id, UpdateUsuarioDto updateDto, int currentUserId);
    }
}