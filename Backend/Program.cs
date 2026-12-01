using PirateToken.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Authentication
// Fail loudly at startup instead of with a mysterious 500 on [Authorize]
// endpoints (a 500 also throws away the CORS headers, so the browser
// blames CORS when the real problem is the missing key).
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "Missing configuration key 'Jwt:Key'. Set it with:\n" +
        "  dotnet user-secrets set \"Jwt:Key\" \"a-long-random-secret-of-at-least-32-chars\"");

if (Encoding.UTF8.GetBytes(jwtKey).Length < 16)
    throw new InvalidOperationException(
        "'Jwt:Key' is too short: HS256 needs at least 16 bytes, use 32 or more.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = "PirateToken",
            ValidAudience = "PirateToken",

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)
            )
        };
    });

builder.Services.AddAuthorization();

// CORS: which browser origins may call this API.
// The list lives in appsettings.Development.json under "Cors:Origins",
// so adding your Vite port does not need a code change.
var allowedOrigins = builder.Configuration
    .GetSection("Cors:Origins")
    .Get<string[]>() ?? ["http://localhost:5173", "https://header-harmonics-headwear.ngrok-free.dev"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()   // e.g. Authorization and Content-Type
            .AllowAnyMethod()   // GET POST PUT DELETE + the OPTIONS preflight
            // Required when the frontend sends the request with credentials
            // (axios: withCredentials, fetch: credentials: 'include').
            .AllowCredentials()
            // Response headers the frontend is allowed to read.
            .WithExposedHeaders("Location", "Authorization");
    });
});

var app = builder.Build();

// Middleware — the order matters!

// 1. CORS first: the preflight OPTIONS request is answered right here and
//    is never redirected or pushed into authentication.
app.UseCors("AllowFrontend");

// 2. Then the middleware that can answer a request on its own.
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.Run();