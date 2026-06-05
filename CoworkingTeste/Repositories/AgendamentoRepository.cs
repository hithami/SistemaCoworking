using CoworkingTeste.Models;  //quero usar as classes que estão dentro da pasta models
using Npgsql; //importando a biblioteca do postgresql para fazer a conexão com o banco de dados

namespace CoworkingTeste.Repositories
{
    public class AgendamentoRepository
    {
        //função listar  
        public List<Agendamento> Listar()
        {
            List<Agendamento> agendamentos = new List<Agendamento>(); //criando uma lista vazia para armazenar os agendamentos lidos do banco de dados 
             
            using NpgsqlConnection conexao = new Conexao().Conectar(); //estabelecendo a conexão com o banco de dados 
            conexao.Open(); 

            string sql = "SELECT id_agendamento, sala.nome, data_hora_inicio, data_hora_fim FROM agendamento JOIN sala ON agendamento.id_sala = sala.id_sala"; //comando SQL para selecionar todos os agendamentos do banco de dados, juntando com a tabela de salas para obter o nome da sala

            using var comando = new NpgsqlCommand(sql, conexao); //criando um comando SQL com a string acima e a conexão estabelecida 
             
            using NpgsqlDataReader leitor = comando.ExecuteReader(); //executando o comando SQL e obtendo um leitor de dados para ler os resultados 
             
            while (leitor.Read())
            {
                Agendamento agendamento = new Agendamento(); //criando um objeto agendamento com os dados lidos do banco de dados 
                agendamento.Id = leitor.GetInt32(0); //lendo o valor do id do agendamento (primeira coluna) e atribuindo ao objeto agendamento 
                agendamento.NomeSala = leitor.GetString(1); //lendo o valor do nome da sala (segunda coluna) e atribuindo ao objeto agendamento 
                agendamento.DataHoraInicio = leitor.GetDateTime(2); //lendo o valor da data e hora de início do agendamento (terceira coluna) e atribuindo ao objeto agendamento 
                agendamento.DataHoraFim = leitor.GetDateTime(3); //lendo o valor da data e hora de fim do agendamento (quarta coluna) e atribuindo ao objeto agendamento 
                agendamentos.Add(agendamento); //adicionando o objeto agendamento à lista de agendamentos
            } 
             
            return agendamentos; //devolvendo a lista de agendamentos lida do banco de dados
        }

        //função inserir
        public void Inserir(int sala, DateTime data_hora_inicio, DateTime data_hora_fim)
        {
            using NpgsqlConnection conexao = new Conexao().Conectar(); //estabelecendo a conexão com o banco de dados 
            conexao.Open();

            string sql = "INSERT INTO agendamento (id_sala, data_hora_inicio, data_hora_fim) VALUES (@id_sala, @data_hora_inicio, @data_hora_fim)"; 
             
            using var comando = new NpgsqlCommand(sql, conexao); //criando um comando SQL com a string acima e a conexão estabelecida 
             
            comando.Parameters.AddWithValue("@id_sala", sala); //adicionando o valor do id da sala como parâmetro do comando SQL
            comando.Parameters.AddWithValue("@data_hora_inicio", data_hora_inicio); //adicionando o valor da data e hora do início do agendamento como parâmetro do comando SQL             
            comando.Parameters.AddWithValue("@data_hora_fim", data_hora_fim); //adicionando o valor da data e hora do fim do agendamento como parâmetro do comando SQL 
             
            comando.ExecuteNonQuery(); //executando o comando SQL para inserir o novo agendamento no banco de dados
        }

        //função excluir
        public void Excluir(int id)
        {
            using NpgsqlConnection conexao = new Conexao().Conectar(); //estabelecendo a conexão com o banco de dados 
            conexao.Open();
             
            string sql = "DELETE FROM agendamento WHERE id_agendamento = @id"; //comando SQL para excluir um agendamento do banco de dados com base no id do agendamento 
             
            using var comando = new NpgsqlCommand(sql, conexao); //criando um comando SQL com a string acima e a conexão estabelecida 
             
            comando.Parameters.AddWithValue("@id", id); //adicionando o valor do id do agendamento como parâmetro do comando SQL 
             
            comando.ExecuteNonQuery(); //executando o comando SQL para excluir o agendamento do banco de dados
        }
        
    }
}
