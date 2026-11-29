using ApiTarefas.Models;
using ApiTarefas.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiTarefas.Controllers
{
    /// <summary>
    /// Recebe a requisição, chama o serviço e escolhe a resposta HTTP.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AlunosController : ControllerBase
    {
        private readonly IAlunoService _servico;

        public AlunosController(IAlunoService servico)
        {
            _servico = servico;
        }

        // GET: api/Alunos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Aluno>>> GetAlunos()
        {
            return Ok(await _servico.ListarAsync());
        }

        // GET: api/Alunos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Aluno>> GetAluno(int id)
        {
            var aluno = await _servico.ObterAsync(id);

            if (aluno is null)
            {
                return NotFound();
            }

            return Ok(aluno);
        }

        // POST: api/Alunos (o corpo informa o PlanoId do aluno)
        [HttpPost]
        public async Task<ActionResult<Aluno>> PostAluno(Aluno aluno)
        {
            try
            {
                var criado = await _servico.CriarAsync(aluno);
                return CreatedAtAction(nameof(GetAluno), new { id = criado.Id }, criado);
            }
            catch (RegraDeNegocioException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Alunos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAluno(int id, Aluno alunoAtualizado)
        {
            try
            {
                var atualizado = await _servico.AtualizarAsync(id, alunoAtualizado);

                if (!atualizado)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (RegraDeNegocioException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/Alunos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAluno(int id)
        {
            var removido = await _servico.RemoverAsync(id);

            if (!removido)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}