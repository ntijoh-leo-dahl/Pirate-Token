using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using PirateToken.Models;

using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.IdentityModel.Tokens;



namespace PirateToken.Controllers;

[ApiController]
[Route("[controller]")] // class UsersController -> /Users
public class UsersController(IConfiguration _configuration) : ControllerBase
{
    private readonly PasswordHasher<User> _hasher = new();
    private static readonly List<User> Users = SeedUsers();


    private string GenerateToken(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(
               _configuration["Jwt:Key"]!
            )
        );

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer: "PirateToken",
            audience: "PirateToken",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    private static List<User> SeedUsers()
    {
        var hasher = new PasswordHasher<User>();

        return
        [
            new User { Id = 1, Username = "redbeard", PasswordHash = hasher.HashPassword(null!, "rumsippin") },
            new User { Id = 2, Username = "blackspot", PasswordHash = hasher.HashPassword(null!, "davyjones") },
        ];
    }

    private static int _nextId = 3;

    // GET /Users
    [HttpGet(Name = "GetUsers")]
    [Authorize]
    public ActionResult<IEnumerable<User>> GetAll()
    {
        return Ok(Users);
    }

    // GET /Users/1
    [HttpGet("{id:int}", Name = "GetUser")]
    public ActionResult<User> GetById(int id)
    {
        var user = Users.Find(u => u.Id == id);

        if (user is null)
        {
            return NotFound();
        }

        return user;
    }

    // POST /Users
    [HttpPost(Name = "CreateUser")]
    [AllowAnonymous]
    public ActionResult<User> Create(User user)
    {
        if (string.IsNullOrWhiteSpace(user.Username))
        {
            return BadRequest("Username is required.");
        }

        if (Users.Exists(u => u.Username == user.Username))
        {
            return Conflict($"Username '{user.Username}' is already taken.");
        }

        user.Id = _nextId++;
        user.PasswordHash = _hasher.HashPassword(user, user.Password);
        Users.Add(user);

        // 201 + Location: /Users/{id}
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    // PUT /Users/1
    [HttpPut("{id:int}", Name = "UpdateUser")]
    public ActionResult Update(int id, User user)
    {
        var existing = Users.Find(u => u.Id == id);

        if (existing is null)
        {
            return NotFound();
        }

        if (Users.Exists(u => u.Username == user.Username && u.Id != id))
        {
            return Conflict($"Username '{user.Username}' is already taken.");
        }

        existing.Username = user.Username;
        existing.PasswordHash = _hasher.HashPassword(existing, user.Password);

        return NoContent();
    }

    [HttpGet("ValidateToken")]
    [Authorize]
    public ActionResult Validate()
    {        return Ok(new
        {
            valid = true,
        });

    }

    // DELETE /Users/1
    [HttpDelete("{id:int}", Name = "DeleteUser")]
    public ActionResult Delete(int id)
    {
        var user = Users.Find(u => u.Id == id);

        if (user is null)
        {
            return NotFound();
        }

        Users.Remove(user);

        return NoContent();
    }
    [HttpPost("login")]
    [AllowAnonymous]
    public ActionResult Login(LoginRequest request)
    {
        var user = Users.Find(u => u.Username == request.Username);

        if (user is null)
            return Unauthorized();

        var result = _hasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password
        );

        if (result == PasswordVerificationResult.Failed)
            return Unauthorized();

        var token = GenerateToken(user);

        return Ok(new
        {
            token = token
        });
    }
}
