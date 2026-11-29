using ApiTarefas.Data;
using ApiTarefas.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiTarefas.Repositories
{
    /// <summary>
    /// Implementação do contrato usando Entity Framework Core.
    /// </summary>
    public class AlunoRepositoryEf : IAlunoRepository
    {
        private readonly AppDbContext _context;

        public AlunoRepositoryEf(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Aluno>> ListarAsync()
        {
            return await _context.Alunos.ToListAsync();
        }

        public async Task<Aluno?> ObterAsync(int id)
        {
            return await _context.Alunos.FindAsync(id);
        }

        public async Task<List<Aluno>> ListarPorPlanoAsync(int planoId)
        {
            return await _context.Alunos
                .Where(a => a.PlanoId == planoId)
                .ToListAsync();
        }

        public void Adicionar(Aluno aluno)
        {
            _context.Alunos.Add(aluno);
        }

        public void Remover(Aluno aluno)
        {
            _context.Alunos.Remove(aluno);
        }

        public async Task SalvarAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}