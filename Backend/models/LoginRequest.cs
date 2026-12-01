namespace PirateToken.Models;

public record LoginRequest(
    string Username,
    string Password
);