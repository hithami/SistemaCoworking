
namespace CoworkingTeste.Models
{
    public class Agendamento
    { 
        public int Id { get; set; } // Identificador único do agendamento 
        public int IdSala { get; set; } // Identificador da sala agendada  
        public string NomeSala { get; set; } // Nome da sala agendada (opcional, pode ser preenchido ao listar os agendamentos para facilitar a visualização)
        public DateTime DataHoraInicio { get; set; } // Data e hora de início do agendamento 
        public DateTime DataHoraFim { get; set; } // Data e hora de término do agendamento 

    }
}
