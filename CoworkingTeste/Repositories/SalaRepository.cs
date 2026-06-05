using CoworkingTeste.Models;  //quero usar as classes que estão dentro da pasta models 
using Npgsql; //importando a biblioteca do postgresql para fazer a conexão com o banco de dados

namespace CoworkingTeste.Repositories
{
    public class SalaRepository
    {
        //função listar 
        public List<Sala> Listar()
        {
            //criando lista vazia 
            List<Sala> salas = new List<Sala>();

            using NpgsqlConnection conexao = new Conexao().Conectar(); //estabelecendo a conexão com o banco de dados  
            conexao.Open(); 

            string sql = "SELECT id_sala, nome FROM sala"; //comando SQL para selecionar todas as salas do banco de dados  

            using var comando = new NpgsqlCommand(sql, conexao); //criando um comando SQL com a string acima e a conexão estabelecida 

            using NpgsqlDataReader leitor = comando.ExecuteReader(); //executando o comando SQL e obtendo um leitor de dados para ler os resultados 

            while (leitor.Read()) //enquanto houver resultado para ler 
            {
                Sala sala = new Sala();//criando um objeto sala com os dados lidos do banco de dados 
                sala.Id = leitor.GetInt32(0); //lendo o valor do id da sala (primeira coluna) e atribuindo ao objeto sala 
                sala.Nome = leitor.GetString(1); //lendo o valor do nome da sala (segunda coluna) e atribuindo ao objeto sala  
                salas.Add(sala); //adicionando o objeto sala à lista de salas

            }

            return salas; //devolvendo a lista de salas lida do banco de dados  
        }
             
        //função inserir 
        public void Inserir(string nome)
        {
            using NpgsqlConnection conexao = new Conexao().Conectar(); //estabelecendo a conexão com o banco de dados 
            conexao.Open();
             
            string sql = "INSERT INTO sala (nome) VALUES (@nome)"; //comando SQL para inserir uma nova sala no banco de dados 
             
            using var comando = new NpgsqlCommand(sql, conexao); //criando um comando SQL com a string acima e a conexão estabelecida 
             
            comando.Parameters.AddWithValue("@nome", nome); //adicionando o valor do nome da sala como parâmetro do comando SQLc
             
            comando.ExecuteNonQuery(); //executando o comando SQL para inserir a nova sala no banco de dados
        } 
         
        //função excluir 
        public void Excluir (int id)
        {
            using NpgsqlConnection conexao = new Conexao().Conectar();
            conexao.Open(); 
             
            string sql = "DELETE FROM sala WHERE id_sala = @id"; //comando SQL para excluir uma sala do banco de dados com base no id da sala 
             
            using var comando = new NpgsqlCommand(sql, conexao); //criando um comando SQL com a string acima e a conexão estabelecida 
             
            comando.Parameters.AddWithValue("@id", id); // adicionando o id da sala como parâmetro do comando SQL


            comando.ExecuteNonQuery(); //executando o comando SQL para excluir a sala do banco de dados
        } 
         
        //função atualizar 
        public void Atualizar(int id, string nome)
        {
            using NpgsqlConnection conexao = new Conexao().Conectar(); //estabelecendo a conexão com o banco de dados 
            conexao.Open();
             
            string sql = "UPDATE sala SET nome = @nome WHERE id_sala = @id"; //comando SQL para atualizar o nome de uma sala no banco de dados com base no id da sala 
             
            using var comando = new NpgsqlCommand(sql, conexao); //criando um comando SQL com a string acima e a conexão estabelecida 

            comando.Parameters.AddWithValue("@id", id); //adicionando o id da sala como parâmetro do comando SQL
            comando.Parameters.AddWithValue("@nome", nome); //adicionando o valor do nome da sala como parâmetro do comando SQL  
            

            comando.ExecuteNonQuery(); //executando o comando SQL para atualizar o nome da sala no banco de dados

        }
        
    }
}
