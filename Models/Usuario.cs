
namespace Sistema_Restaurante.Models
{
    using System;
    using System.Collections.Generic;

    public class Usuario
    {
        public int Id { get; set; }
        public string NomeCompleto { get; set; }
        public string UsuarioLogin { get; set; }
        public string Senha { get; set; }

        // Navegação: um usuário pode ter vários perfis (até 3)
        public ICollection<TipoUsuario> TiposUsuario { get; set; } = new List<TipoUsuario>();

        // Helper para controlar a quantidade de perfis em memória
        public void AddPerfil(TipoUsuario perfil)
        {
            if (perfil == null) throw new ArgumentNullException(nameof(perfil));
            TiposUsuario.Add(perfil);
        }
    }
}