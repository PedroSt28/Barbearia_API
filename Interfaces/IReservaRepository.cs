using Projeto_Barbearia.Models;

namespace Projeto_Barbearia.Interfaces
{
    public interface IReservaRepository
    {
        List<Reserva> ListarTodos();

        Reserva? ListarPorId(int id);

        void Adicionar(Reserva reserva);

        void Atualizar(Reserva reserva);

        void Deletar(int id);

    }
}
