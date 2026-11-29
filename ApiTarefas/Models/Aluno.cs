using System.Text.Json.Serialization;
namespace ApiTarefas.Models
{
    public class Aluno
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email {  get; set; } = string.Empty;
        public int Idade { get; set;  }
        public DateTime DataMatricula { get; set; }

        // Chave estrangeira: qual plano o aluno pertence
        public int PlanoId { get; set; }

        // Navegação para o lado "1". Fica fora do JSON
        [JsonIgnore]
        public Plano? Plano { get; set; }
    }
}
