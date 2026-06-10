using CoworkingTeste.Models;  
using Npgsql; 

namespace CoworkingTeste.Repositories
{
    public class SalaRepository
    {
        //função listar 
        public List<Sala> ListarSala()
        {
            List<Sala> salas = new List<Sala>();

            using NpgsqlConnection conexao = new Conexao().Conectar();   
            conexao.Open(); 

            string sql = "SELECT id_sala, nome FROM sala"; //comando SQL para selecionar todas as salas do banco de dados  

            using var comando = new NpgsqlCommand(sql, conexao);  

            using NpgsqlDataReader leitor = comando.ExecuteReader();  

            while (leitor.Read()) //enquanto houver resultado para ler 
            {
                Sala sala = new Sala();//criando um objeto sala com os dados lidos do banco de dados 
                sala.IdSala = leitor.GetInt32(0);  
                sala.NomeSala = leitor.GetString(1); 
                salas.Add(sala);

            }

            return salas; 
        }
             
        //função inserir 
        public void InserirSala(string nome)
        {
            using NpgsqlConnection conexao = new Conexao().Conectar(); 
            conexao.Open();
             
            string sql = "INSERT INTO sala (nome) VALUES (@nome)"; //comando SQL para inserir uma nova sala no banco de dados 
             
            using var comando = new NpgsqlCommand(sql, conexao); 
             
            comando.Parameters.AddWithValue("@nome", nome); 
             
            comando.ExecuteNonQuery(); 
        } 
         
        //função excluir 
        public void ExcluirSala(int id)
        {
            using NpgsqlConnection conexao = new Conexao().Conectar();
            conexao.Open(); 
             
            string sql = "DELETE FROM sala WHERE id_sala = @id"; //comando SQL para excluir uma sala do banco de dados com base no id da sala 
             
            using var comando = new NpgsqlCommand(sql, conexao); 
             
            comando.Parameters.AddWithValue("@id", id); 


            comando.ExecuteNonQuery(); 
        } 
         
        //função atualizar 
        public void AtualizarSala(int id, string nome)
        {
            using NpgsqlConnection conexao = new Conexao().Conectar(); 
            conexao.Open();
             
            string sql = "UPDATE sala SET nome = @nome WHERE id_sala = @id"; //comando SQL para atualizar o nome de uma sala no banco de dados com base no id da sala 
             
            using var comando = new NpgsqlCommand(sql, conexao); 

            comando.Parameters.AddWithValue("@id", id); 
            comando.Parameters.AddWithValue("@nome", nome); 
            

            comando.ExecuteNonQuery(); 

        }
        
    }
}
