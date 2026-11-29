using ApiTarefas.Models;

namespace ApiTarefas.Repositories
{
    /// <summary>
    /// Contrato de acesso aos planos
    /// </summary>
    public interface IPlanoRepository
    {
        Task<List<Plano>> ListarAsync();
        Task<Plano?> ObterAsync(int id);

        // "Existe um plano com este nome?" (idIgnorado serve para a atualização)
        Task<bool> ExisteAsync(string nome, int? idIgnorado);

        void Adicionar(Plano plano);
        void Remover(Plano plano);

        // Grava de uma vez tudo o que foi adicionado, alterado ou removido
        Task SalvarAsync();
    }
}