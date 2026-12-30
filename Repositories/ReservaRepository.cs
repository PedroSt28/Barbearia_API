using Projeto_Barbearia.Interfaces;
using Projeto_Barbearia.Data;
using Microsoft.EntityFrameworkCore;
using Projeto_Barbearia.Models;
using Microsoft.AspNetCore.Http.HttpResults;
namespace Projeto_Barbearia.Repositories
{
    public class ReservaRepository : IReservaRepository
    {

        private   readonly BarbeariaContext _context;

        public ReservaRepository(BarbeariaContext context)
        {
            _context = context;
        }

        public void Adicionar(Reserva reserva)
        {
            throw new NotImplementedException();
        }

        public void Atualizar(Reserva reserva)
        {
            throw new NotImplementedException();
        }

        public void Deletar(int id)
        {
            var reservaExistente = _context.Reservas.Find(id);
            if(reservaExistente != null)
            {
                _context.Remove(reservaExistente);
                _context.SaveChanges();
            }

            
        }

        public Reserva? ListarPorId(int id)
        {
           return _context.Reservas.Find(id);
        }

        public List<Reserva> ListarTodos()
        {
            return _context.Reservas.ToList();
        }
    }
}
