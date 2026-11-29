using ApiTarefas.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiTarefas.Data
{
    /// <summary>
    /// A "porta" da API para o banco de dados.
    /// </summary>
    public class AppDbContext : DbContext
    {
        // As opções (qual banco usar e onde ele está) vêm do Program.cs
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Cada DbSet vira uma tabela no banco
        public DbSet<Plano> Planos => Set<Plano>();
        public DbSet<Aluno> Alunos => Set<Aluno>();

        // Configurações extras do modelo
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Relacionamento 1 para Muitos: um Plano tem vários Alunos,
            // e cada Aluno pertence a um único Plano (chave estrangeira PlanoId).
            modelBuilder.Entity<Aluno>()
                .HasOne(a => a.Plano)
                .WithMany(p => p.Alunos)
                .HasForeignKey(a => a.PlanoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}