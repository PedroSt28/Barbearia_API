using Projeto_Barbearia.Models;

namespace Projeto_Barbearia.Interfaces
{
    public interface IBarbeiroRepository
    {
        List<Barbeiro> ListarTodos(); //buscar todos os barbeiros

        public Barbeiro? BuscarPorId(int Id); //buscar por ID

        void   Adicionar(Barbeiro barbeiro);

        void  Atualizar (Barbeiro barbeiro);

       void Deletar(int Id);
    }
}
