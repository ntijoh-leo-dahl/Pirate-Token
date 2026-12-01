using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PirateToken.Models;

public class User
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    // Plaintext password, only ever sent by the client. Never stored, never returned.
    [NotMapped]
    public string Password { get; set; } = string.Empty;

    // What we actually keep: the output of PasswordHasher.HashPassword.
    [JsonIgnore]
    public string PasswordHash { get; set; } = string.Empty;
}
