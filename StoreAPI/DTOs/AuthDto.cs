namespace StoreAPI.DTOs;

public record RegisterDto(string Username, string Password, string Role = "staff");
public record LoginDto(string Username, string Password);
public record AuthResponseDto(string Token, string Username, string Role);
