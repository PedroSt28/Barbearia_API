using Microsoft.AspNetCore.Mvc;
using Projeto_Barbearia.Interfaces;
using Projeto_Barbearia.Models;

namespace Projeto_Barbearia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BarbeiroController : ControllerBase
    {

        private readonly IBarbeiroRepository _context;
        public BarbeiroController(IBarbeiroRepository context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult GetBarbeiros()
        {
            var barbeiros = _context.ListarTodos();
            return Ok(barbeiros);
        }

        [HttpGet("{Id}")]
        public IActionResult BuscarIdBarbeiro(int Id)
        {
            var barbeiroEncontrado = _context.BuscarPorId(Id);

            if (barbeiroEncontrado == null)
            {
                return NotFound("Barbeiro não encontrado");
            }

            return Ok(barbeiroEncontrado);
        }

        [HttpPost]
        public IActionResult AdicionarBarbeiro(Barbeiro barbeiro)
        {

            _context.Adicionar(barbeiro);
            return StatusCode(201, barbeiro);  //ou poderia retornar ok com uma mensagem como barbeiro adicionado com sucesso?

        }

        [HttpPut("{Id}")]  //esse aqui eu dei uma colinha tinha esquecido como fazer
        public IActionResult AtualizarBarbeiro(int Id, Barbeiro barbeiro)
        {
            var barbeiroExistente = _context.BuscarPorId(Id);

            if (barbeiroExistente == null)
            {
                return NotFound("Barbeiro nao encontrado!");
            }

            barbeiroExistente.Nome = barbeiro.Nome;
            barbeiroExistente.Especialidade = barbeiro.Especialidade;

            _context.Atualizar(barbeiroExistente);
            return Ok(barbeiroExistente);

        }


        [HttpDelete("{Id}")]
        public IActionResult DeletarBarbeiro(int Id)
        {
            var barbeiroExistente = _context.BuscarPorId(Id);

            if(barbeiroExistente != null)
            {
                _context.Deletar(Id);
                return NoContent();
            }
            return NotFound("Barbeiro nao encontrado");

        }

      
    }
}
