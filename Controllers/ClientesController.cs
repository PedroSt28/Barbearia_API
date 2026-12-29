using Microsoft.AspNetCore.Mvc;
using Projeto_Barbearia.Interfaces;
using Projeto_Barbearia.Models;

namespace Projeto_Barbearia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteRepository _context;

        public ClientesController(IClienteRepository context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetClientes()
        {
            var clientes = _context.ListarTodos();
            return Ok(clientes);
        }

        [HttpPost]
        public IActionResult AdicionarCLiente(Cliente cliente)
        {
            _context.Adicionar(cliente);
            return StatusCode(201, cliente);
        }

        [HttpPut("{id}")]
        public IActionResult AtualizarCliente(Cliente cliente , int id)
        {
            var clienteExistente = _context.BuscarPorId(id);
            
            if (clienteExistente == null)
            {
                return NotFound("Cliente nao encontrado!");                
            }

            clienteExistente.Nome = cliente.Nome;
            clienteExistente.Email = cliente.Email;
            clienteExistente.Telefone = cliente.Telefone;

            _context.Atualizar(clienteExistente);
            return Ok(clienteExistente);

        }

        [HttpDelete("{id}")]
        public IActionResult DeletarCLiente(int id  )
        {
            var cliente = _context.BuscarPorId(id);

            if(cliente != null)
            {
                _context.Excluir(id);
                return Ok("Cliente Excluido Com Sucesso");
            }

            return NotFound("Cliente nao encontrado!");
        }

        [HttpGet("{id}")]
        public IActionResult GetCLienteId(int id)
        {
            var cliente = _context.BuscarPorId(id);

            if( cliente == null)
            {
                return NotFound("Cliente não encontrado!");

            }

            return Ok(cliente);
        }

    }
}