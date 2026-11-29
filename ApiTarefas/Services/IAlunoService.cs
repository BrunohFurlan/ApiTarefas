using ApiTarefas.Models;

namespace ApiTarefas.Services
{
    public interface IAlunoService
    {
        Task<List<Aluno>> ListarAsync();
        Task<Aluno?> ObterAsync(int id);
        Task<Aluno> CriarAsync(Aluno aluno);
        Task<bool> AtualizarAsync(int id, Aluno alunoAtualizado);
        Task<bool> RemoverAsync(int id);

        // Devolve null quando o plano não existe
        Task<List<Aluno>?> ListarPorPlanoAsync(int planoId);
    }
}