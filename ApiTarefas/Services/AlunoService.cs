using ApiTarefas.Models;
using ApiTarefas.Repositories;

namespace ApiTarefas.Services
{
    /// <summary>
    /// Conhece as regras de negócio do aluno. Não sabe nada de HTTP nem de Entity Framework.
    /// </summary>
    public class AlunoService : IAlunoService
    {
        private readonly IAlunoRepository _repositorio;
        private readonly IPlanoRepository _planoRepositorio;

        public AlunoService(IAlunoRepository repositorio, IPlanoRepository planoRepositorio)
        {
            _repositorio = repositorio;
            _planoRepositorio = planoRepositorio;
        }

        public async Task<List<Aluno>> ListarAsync()
        {
            return await _repositorio.ListarAsync();
        }

        // Devolve null quando o aluno não existe
        public async Task<Aluno?> ObterAsync(int id)
        {
            return await _repositorio.ObterAsync(id);
        }

        // Devolve null quando o plano não existe
        public async Task<List<Aluno>?> ListarPorPlanoAsync(int planoId)
        {
            if (await _planoRepositorio.ObterAsync(planoId) is null)
            {
                return null;
            }

            return await _repositorio.ListarPorPlanoAsync(planoId);
        }

        public async Task<Aluno> CriarAsync(Aluno aluno)
        {
            await ValidarRegrasAsync(aluno);

            aluno.Id = 0;                         // quem gera o Id é o banco
            aluno.DataMatricula = DateTime.Now;   // a matrícula é o momento do cadastro
            _repositorio.Adicionar(aluno);
            await _repositorio.SalvarAsync();

            return aluno;
        }

        // Devolve false quando o aluno não existe
        public async Task<bool> AtualizarAsync(int id, Aluno alunoAtualizado)
        {
            var aluno = await _repositorio.ObterAsync(id);

            if (aluno is null)
            {
                return false;
            }

            await ValidarRegrasAsync(alunoAtualizado);

            aluno.Nome = alunoAtualizado.Nome;
            aluno.Email = alunoAtualizado.Email;
            aluno.Idade = alunoAtualizado.Idade;
            aluno.PlanoId = alunoAtualizado.PlanoId;
            // DataMatricula não muda: continua a data do cadastro

            await _repositorio.SalvarAsync();

            return true;
        }

        // Devolve false quando o aluno não existe
        public async Task<bool> RemoverAsync(int id)
        {
            var aluno = await _repositorio.ObterAsync(id);

            if (aluno is null)
            {
                return false;
            }

            _repositorio.Remover(aluno);
            await _repositorio.SalvarAsync();

            return true;
        }

        private async Task ValidarRegrasAsync(Aluno aluno)
        {
            if (string.IsNullOrWhiteSpace(aluno.Nome))
            {
                throw new RegraDeNegocioException("O nome do aluno é obrigatório.");
            }

            if (string.IsNullOrWhiteSpace(aluno.Email))
            {
                throw new RegraDeNegocioException("O e-mail do aluno é obrigatório.");
            }

            if (aluno.Idade < 14)
            {
                throw new RegraDeNegocioException("O aluno deve ter pelo menos 14 anos.");
            }

            // Regra do relacionamento 1:N: todo aluno precisa pertencer a um plano existente
            var plano = await _planoRepositorio.ObterAsync(aluno.PlanoId);

            if (plano is null)
            {
                throw new RegraDeNegocioException("O plano informado não existe.");
            }

            if (!plano.Ativo)
            {
                throw new RegraDeNegocioException("Não é possível matricular em um plano inativo.");
            }
        }
    }
}