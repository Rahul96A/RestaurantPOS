using RestaurantPOS.Domain.Common.Enums;

namespace RestaurantPOS.Application.DTOs.Auth;

public record LoginRequest(string Username, string Password, string TerminalId);

public record LoginResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt, UserDto User);

public record RefreshTokenRequest(string RefreshToken);

public record UserDto(Guid Id, string Username, string FullName, string Email, UserRole Role);
