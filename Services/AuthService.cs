using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;
using TaskManagementAPI.Repositories;
using TaskManagementAPI.Middleware;

namespace TaskManagementAPI.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepo;
    private readonly ITokenService _tokenService;

    public AuthService(IUserRepository userRepo, ITokenService tokenService)
    {
        _userRepo = userRepo;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var existingEmail = await _userRepo.GetByEmailAsync(dto.Email);
        if (existingEmail != null) throw new BadRequestException("Email already exists");

        var existingUser = await _userRepo.GetByUsernameAsync(dto.Username);
        if (existingUser != null) throw new BadRequestException("Username already exists");

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "User" // Default role
        };

        await _userRepo.AddAsync(user);
        await _userRepo.SaveChangesAsync();

        var token = _tokenService.GenerateToken(user);
        return new AuthResponseDto { Token = token, Username = user.Username, Role = user.Role };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _userRepo.GetByUsernameAsync(dto.Username);
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new BadRequestException("Invalid username or password");

        var token = _tokenService.GenerateToken(user);
        return new AuthResponseDto { Token = token, Username = user.Username, Role = user.Role };
    }
}
