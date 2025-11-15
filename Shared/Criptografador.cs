
namespace Sistema_Restaurante.Utils
{
    public class Criptografador
    {
        /// <summary>
        /// Verifica se a senha fornecida corresponde ao hash armazenado.
        /// </summary>
        public bool VerificarSenha(string senhaFornecida, string senhaArmazenada)
        {
            return BCrypt.Net.BCrypt.Verify(senhaFornecida, senhaArmazenada);
        }

        /// <summary>
        /// Gera um hash para a senha fornecida, utilizando o algoritmo BCrypt.
        /// </summary>
        /// <param name="senha">Senha a ser gerada o hash.</param>
        /// <returns>Hash da senha gerado.</returns>
        public string GerarHashSenha(string senha)
        {
            return BCrypt.Net.BCrypt.HashPassword(senha);
        }
    }
}