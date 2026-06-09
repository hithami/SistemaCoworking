
namespace CoworkingTeste.Models
{
    public class Agendamento
    { 
        public int IdAgendamento { get; set; }
        public int IdSala { get; set; }  
        public string NomeSala { get; set; }
        public DateTime DataHoraInicio { get; set; }  
        public DateTime DataHoraFim { get; set; } 

    }
}
