namespace ApiTarefas.Models
{
    public class Plano
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao {  get; set; } = string.Empty;
        public decimal PrecoMensal {  get; set; }
        public int DuracaoEmMeses { get; set; }
        public bool Ativo {  get; set; }

        // Lado "muitos": os alunos desse plano

        public ICollection<Aluno> Alunos { get; set; } = new List<Aluno>();

    }
}
