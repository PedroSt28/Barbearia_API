namespace Projeto_Barbearia.Models
{
    public class Reserva
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int BarbeiroId { get; set; }
        public int ServicoId { get; set; }
        public DateTime DataHora { get; set; }
        public Cliente Cliente { get; set; } = null!;
        public Barbeiro Barbeiro { get; set; } = null!;
        public Servico Servico { get; set; } = null!;


    }
}



// Id : procurar a reserva pelo ID
// ClienteId : busca o cliente que fez a reserva
// BarbeiroId : busca o Barrbeiro que atendeu o Cliente
// ServicoId : busca qual atividade sera feita na barbearia
// DataHora : fala o horario da reserva
