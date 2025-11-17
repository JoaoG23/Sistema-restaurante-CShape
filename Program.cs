
using Sistema_Restaurante.Data;
using Microsoft.EntityFrameworkCore;
using Sistema_Restaurante.Utils;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

// ADICIONE ESTES USING
using Sistema_Restaurante.Services.Interfaces;
using Sistema_Restaurante.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddCors();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("AppDbConectionString");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString)
);

// Registrar Criptografador para injeção de dependência
builder.Services.AddScoped<Criptografador>();

// Registrar TokenService para injeção de dependência via interface
builder.Services.AddScoped<ITokenService, TokenService>();

// Registrar serviços de autenticação
builder.Services.AddScoped<IAuthService, AuthService>();

// Registrar serviços de pedidos
builder.Services.AddScoped<IPedidoService, PedidoService>();

// Registrar serviços de usuários
builder.Services.AddScoped<IUsuarioService, UsuarioService>();


// Token JWT
var key = Encoding.ASCII.GetBytes("MinhaChaveSecretaSuperSegura123!@#");

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();
// Token JWT

var app = builder.Build();
app.UseCors(builder => builder
    .AllowAnyOrigin()    // Qualquer origem
    .AllowAnyMethod()    // Qualquer método (GET, POST, etc)
    .AllowAnyHeader()    // Qualquer header
);


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
