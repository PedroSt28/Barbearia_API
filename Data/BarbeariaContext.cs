using Microsoft.EntityFrameworkCore;
using Projeto_Barbearia.Models;

namespace Projeto_Barbearia.Data
{
    public class BarbeariaContext : DbContext
    {
        public BarbeariaContext(DbContextOptions<BarbeariaContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Barbeiro> Barbeiros { get; set; }
        public DbSet<Servico> Servicos { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
    }
}