using ApiTarefas.Models;
using ApiTarefas.Repositories;

namespace ApiTarefas.Services
{
    /// <summary>
    /// Conhece as regras de negócio do plano.
    /// </summary>
    public class PlanoService : IPlanoService
    {
        private readonly IPlanoRepository _repositorio;

        public PlanoService(IPlanoRepository repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<List<Plano>> ListarAsync()
        {
            return await _repositorio.ListarAsync();
        }

        // Devolve null quando o plano não existe
        public async Task<Plano?> ObterAsync(int id)
        {
            return await _repositorio.ObterAsync(id);
        }

        public async Task<Plano> CriarAsync(Plano plano)
        {
            await ValidarRegrasAsync(plano, idIgnorado: null);

            plano.Id = 0;                       // quem gera o Id é o banco
            plano.Alunos = new List<Aluno>();   // alunos são criados pelo endpoint de alunos
            _repositorio.Adicionar(plano);
            await _repositorio.SalvarAsync();

            return plano;
        }

        // Devolve false quando o plano não existe
        public async Task<bool> AtualizarAsync(int id, Plano planoAtualizado)
        {
            var plano = await _repositorio.ObterAsync(id);

            if (plano is null)
            {
                return false;
            }

            await ValidarRegrasAsync(planoAtualizado, idIgnorado: id);

            plano.Nome = planoAtualizado.Nome;
            plano.Descricao = planoAtualizado.Descricao;
            plano.PrecoMensal = planoAtualizado.PrecoMensal;
            plano.DuracaoEmMeses = planoAtualizado.DuracaoEmMeses;
            plano.Ativo = planoAtualizado.Ativo;

            await _repositorio.SalvarAsync();

            return true;
        }

        // Devolve false quando o plano não existe.
        // Não deixa remover plano com alunos (Restrict configurado no AppDbContext).
        public async Task<bool> RemoverAsync(int id)
        {
            var plano = await _repositorio.ObterAsync(id);

            if (plano is null)
            {
                return false;
            }

            if (plano.Alunos.Any())
            {
                throw new RegraDeNegocioException(
                    "Não é possível remover um plano que possui alunos matriculados.");
            }

            _repositorio.Remover(plano);
            await _repositorio.SalvarAsync();

            return true;
        }

        private async Task ValidarRegrasAsync(Plano plano, int? idIgnorado)
        {
            if (string.IsNullOrWhiteSpace(plano.Nome))
            {
                throw new RegraDeNegocioException("O nome do plano é obrigatório.");
            }

            if (await _repositorio.ExisteAsync(plano.Nome, idIgnorado))
            {
                throw new RegraDeNegocioException("Já existe um plano com esse nome.");
            }

            if (plano.PrecoMensal < 0)
            {
                throw new RegraDeNegocioException("O preço mensal não pode ser negativo.");
            }

            if (plano.DuracaoEmMeses <= 0)
            {
                throw new RegraDeNegocioException("A duração deve ser de pelo menos 1 mês.");
            }
        }
    }
}