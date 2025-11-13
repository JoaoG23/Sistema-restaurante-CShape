using Microsoft.AspNetCore.Mvc;
using  Sistema_Restaurante.Data;


namespace Sistema_Restaurante.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosApiController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public UsuariosApiController (AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
    }
}