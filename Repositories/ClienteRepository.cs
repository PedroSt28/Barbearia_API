using Projeto_Barbearia.Interfaces;
using Projeto_Barbearia.Data;
using Microsoft.EntityFrameworkCore;
using Projeto_Barbearia.Models;

namespace Projeto_Barbearia.Repositories
{
    public class ClienteRepository : IClienteRepository
    {

        private readonly BarbeariaContext _context;

        public ClienteRepository(BarbeariaContext context)
        {
            _context = context;
        }
        public void Adicionar(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            _context.SaveChanges();
        }

        public void Atualizar(Cliente cliente)
        {
           _context.Clientes.Update(cliente);
            _context.SaveChanges();
        }

        public Cliente? BuscarPorId(int id) // "?" serve para darmos a pção do programa nao achar "podemos estar buscando um Id que nao existe!"
        {
            return _context.Clientes.Find(id); //ira buscar o id do cliente somente usando a função "Find() que ja existe no visual estudio"
        }

        public void Excluir(int Id)
        {
            var cliente = _context.Clientes.Find(Id); //primeiro devemos buscar o Id de quem queremos excluir 
            //se acharmos ai sim excluimos 
            //se nao nao acontece nada
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente); // remove metodo ja existente no visual para excluir 
                _context.SaveChanges();
            }
        }

        public List<Cliente> ListarTodos()
        {
            return _context.Clientes.ToList(); //quando chamar a função listar todos ela ira realirar o return
        }
    }
}
