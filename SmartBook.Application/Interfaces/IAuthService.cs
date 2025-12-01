using SmartBook.Application.DTOs;

namespace SmartBook.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
        Task<bool> ValidateTokenAsync(string token);
    }
}