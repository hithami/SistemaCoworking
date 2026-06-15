using Npgsql;
namespace CoworkingTeste
{
    internal class Conexao
    {
        private string stringConexao =
            "Host=localhost;Port=5432;Username=postgres;Password=1234;Database=sistema_coworking";
        public NpgsqlConnection Conectar()
        {
            NpgsqlConnection conexao = new NpgsqlConnection(stringConexao);
            return conexao;
        }
    }
}