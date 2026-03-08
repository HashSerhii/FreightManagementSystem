using FreightManagement.Application.DTOs.Auth;
using Microsoft.AspNetCore.Identity;

namespace FreightManagement.Application.Interfaces;

public interface IUserService
{
    Task<IdentityResult> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
}