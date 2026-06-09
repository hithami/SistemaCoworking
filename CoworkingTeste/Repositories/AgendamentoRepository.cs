using CoworkingTeste.Models;  
using Npgsql; 

namespace CoworkingTeste.Repositories
{
    public class AgendamentoRepository
    {
        //função listar  
        public List<Agendamento> ListarAgendamento()
        {
            List<Agendamento> agendamentos = new List<Agendamento>(); //criando uma lista vazia para armazenar os agendamentos lidos do banco de dados 
             
            using NpgsqlConnection conexao = new Conexao().Conectar(); 
            conexao.Open(); 

            string sql = "SELECT id_agendamento, sala.nome, data_hora_inicio, data_hora_fim FROM agendamento JOIN sala ON agendamento.id_sala = sala.id_sala"; //comando SQL para selecionar todos os agendamentos do banco de dados, juntando com a tabela de salas para obter o nome da sala

            using var comando = new NpgsqlCommand(sql, conexao); 
             
            using NpgsqlDataReader leitor = comando.ExecuteReader(); 
             
            while (leitor.Read())
            {
                Agendamento agendamento = new Agendamento(); //criando um objeto agendamento com os dados lidos do banco de dados 
                agendamento.IdAgendamento = leitor.GetInt32(0); 
                agendamento.NomeSala = leitor.GetString(1); 
                agendamento.DataHoraInicio = leitor.GetDateTime(2); 
                agendamento.DataHoraFim = leitor.GetDateTime(3); 
                agendamentos.Add(agendamento); 
            } 
             
            return agendamentos; 
        }

        //função inserir
        public void InserirAgendamento(int sala, DateTime data_hora_inicio, DateTime data_hora_fim)
        {
            using NpgsqlConnection conexao = new Conexao().Conectar();  
            conexao.Open();

            string sql = "INSERT INTO agendamento (id_sala, data_hora_inicio, data_hora_fim) VALUES (@id_sala, @data_hora_inicio, @data_hora_fim)"; //comando SQL para inserir um novo agendamento no banco de dados, utilizando parâmetros para evitar SQL injection

            using var comando = new NpgsqlCommand(sql, conexao); 
             
            comando.Parameters.AddWithValue("@id_sala", sala); 
            comando.Parameters.AddWithValue("@data_hora_inicio", data_hora_inicio);              
            comando.Parameters.AddWithValue("@data_hora_fim", data_hora_fim);  
             
            comando.ExecuteNonQuery(); 
        }

        //função excluir
        public void ExcluirAgendamento(int id)
        {
            using NpgsqlConnection conexao = new Conexao().Conectar(); 
            conexao.Open();
             
            string sql = "DELETE FROM agendamento WHERE id_agendamento = @id"; //comando SQL para excluir um agendamento do banco de dados com base no id do agendamento 
             
            using var comando = new NpgsqlCommand(sql, conexao); 
             
            comando.Parameters.AddWithValue("@id", id); 
             
            comando.ExecuteNonQuery(); 
        }
        
    }
}
