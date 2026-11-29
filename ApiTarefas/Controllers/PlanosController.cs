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
    public class PlanosController : ControllerBase
    {
        private readonly IPlanoService _servico;
        private readonly IAlunoService _alunoServico;

        public PlanosController(IPlanoService servico, IAlunoService alunoServico)
        {
            _servico = servico;
            _alunoServico = alunoServico;
        }

        // GET: api/Planos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Plano>>> GetPlanos()
        {
            return Ok(await _servico.ListarAsync());
        }

        // GET: api/Planos/5 (já traz os alunos do plano)
        [HttpGet("{id}")]
        public async Task<ActionResult<Plano>> GetPlano(int id)
        {
            var plano = await _servico.ObterAsync(id);

            if (plano is null)
            {
                return NotFound();
            }

            return Ok(plano);
        }

        // GET: api/Planos/5/alunos
        [HttpGet("{id}/alunos")]
        public async Task<ActionResult<IEnumerable<Aluno>>> GetAlunosDoPlano(int id)
        {
            var alunos = await _alunoServico.ListarPorPlanoAsync(id);

            if (alunos is null)
            {
                return NotFound();
            }

            return Ok(alunos);
        }

        // POST: api/Planos
        [HttpPost]
        public async Task<ActionResult<Plano>> PostPlano(Plano plano)
        {
            try
            {
                var criado = await _servico.CriarAsync(plano);
                return CreatedAtAction(nameof(GetPlano), new { id = criado.Id }, criado);
            }
            catch (RegraDeNegocioException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Planos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPlano(int id, Plano planoAtualizado)
        {
            try
            {
                var atualizado = await _servico.AtualizarAsync(id, planoAtualizado);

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

        // DELETE: api/Planos/5
        // Diferente do modelo: tem try/catch porque plano com alunos não pode ser removido
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlano(int id)
        {
            try
            {
                var removido = await _servico.RemoverAsync(id);

                if (!removido)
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
    }
}