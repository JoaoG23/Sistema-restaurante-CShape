using Sistema_Restaurante.Dtos;
using Sistema_Restaurante.Models;

namespace Sistema_Restaurante.Services.Interfaces
{
    public interface IAuthService
    {
        Task<object> AutenticarUsuarioAsync(LoginRequestDto loginRequest);
    }
}
