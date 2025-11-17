using System.ComponentModel.DataAnnotations;
namespace Sistema_Restaurante.Models

{
    public class TipoUsuario
    {
        public int Id { get; set; }
        [MaxLength(50)] 
        public string Descricao { get; set; }
    }
}