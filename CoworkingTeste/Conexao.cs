using Npgsql; // biblioteca que fala com o PostgreSQL
namespace CoworkingTeste
{
    // classe que representa a conexão com o banco de dados PostgreSQL
    internal class Conexao
    {
        // atributo que guarda os dados para a conexão com o banco de dados
        private string stringConexao =
            "Host=localhost;Port=5432;Username=postgres;Password=SUA_SENHA;Database=sistema_coworking";
        // metodo que devolve uma conexão já pronta (ainda fechada)
        public NpgsqlConnection Conectar()
        {
            // Cria o objeto de conexão com os dados da string acima
            NpgsqlConnection conexao = new NpgsqlConnection(stringConexao);
            return conexao;
        }
    }
}