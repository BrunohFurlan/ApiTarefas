using ApiTarefas.Models;

namespace ApiTarefas.Repositories
{
    /// <summary>
    /// Contrato de acesso aos alunos. 
    /// </summary>
    public interface IAlunoRepository
    {
        Task<List<Aluno>> ListarAsync();
        Task<Aluno?> ObterAsync(int id);

        // Lado "muitos" do relacionamento: todos os alunos de um plano
        Task<List<Aluno>> ListarPorPlanoAsync(int planoId);

        void Adicionar(Aluno aluno);
        void Remover(Aluno aluno);

        Task SalvarAsync();
    }
}