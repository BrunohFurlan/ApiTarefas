using ApiTarefas.Data;
using ApiTarefas.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiTarefas.Repositories
{
    /// <summary>
    /// Implementação do contrato usando Entity Framework Core.
    /// </summary>
    public class PlanoRepositoryEf : IPlanoRepository
    {
        private readonly AppDbContext _context;

        public PlanoRepositoryEf(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Plano>> ListarAsync()
        {
            return await _context.Planos.ToListAsync();
        }

        public async Task<Plano?> ObterAsync(int id)
        {
            // Include carrega os alunos do plano (lado "muitos") junto com ele
            return await _context.Planos
                .Include(p => p.Alunos)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> ExisteAsync(string nome, int? idIgnorado)
        {
            return await _context.Planos.AnyAsync(p =>
                p.Nome == nome &&
                (idIgnorado == null || p.Id != idIgnorado));
        }

        public void Adicionar(Plano plano)
        {
            _context.Planos.Add(plano);
        }

        public void Remover(Plano plano)
        {
            _context.Planos.Remove(plano);
        }

        public async Task SalvarAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}