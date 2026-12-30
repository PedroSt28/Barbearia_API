using Projeto_Barbearia.Interfaces;
using Projeto_Barbearia.Models;
using Projeto_Barbearia.Data;
using Microsoft.EntityFrameworkCore;


namespace Projeto_Barbearia.Repositories
{
    public class BarbeiroRepository : IBarbeiroRepository
    {
        private readonly BarbeariaContext _context;
         
        public BarbeiroRepository(BarbeariaContext context)
        {
            _context = context;
        }

        public void Adicionar(Barbeiro barbeiro)
        {
             _context.Barbeiros.Add(barbeiro);
            _context.SaveChanges();
        }

        public void Atualizar(Barbeiro barbeiro)
        {
            _context.Barbeiros.Update(barbeiro);
            _context.SaveChanges();
        }

        public Barbeiro? BuscarPorId(int Id)
        {
           return _context.Barbeiros.Find(Id);
        }

        public void Deletar(int Id)
        {
      

            var barbeiroEncontrado = _context.Barbeiros.Find(Id);

            if (barbeiroEncontrado !=  null)
            {
                _context.Remove(barbeiroEncontrado);
                _context.SaveChanges();
            }
        }

        public List<Barbeiro> ListarTodos()
        {
           return _context.Barbeiros.ToList();
        }
    }
}
