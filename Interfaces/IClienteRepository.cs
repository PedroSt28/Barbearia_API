using Projeto_Barbearia.Migrations;
using Projeto_Barbearia.Models;

namespace Projeto_Barbearia.Interfaces
{
    public interface IClienteRepository
    {

        List<Cliente> ListarTodos(); //List : um metodo ja existente no visual estudio que serva para listar
        // dentro das <"aqui"> indica oque voce deseja listar
        //ListarTodos() --> metodo que vamos chamar para usar com GET depois

        Cliente? BuscarPorId(int id); //filtra a busca pelo id

        void Adicionar(Cliente cliente); // adiciona todos os dados que estao na classe Cliente

        void Atualizar(Cliente cliente);

        void Excluir(int Id); // apagando somente o ID o usuario ja sumiria por completo por isso nao esta cliente cliente

    }
}
