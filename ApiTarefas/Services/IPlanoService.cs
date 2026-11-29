using ApiTarefas.Models;

namespace ApiTarefas.Services
{
    public interface IPlanoService
    {
        Task<List<Plano>> ListarAsync();
        Task<Plano?> ObterAsync(int id);
        Task<Plano> CriarAsync(Plano plano);
        Task<bool> AtualizarAsync(int id, Plano planoAtualizado);
        Task<bool> RemoverAsync(int id);
    }
}