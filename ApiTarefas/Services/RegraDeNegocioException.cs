namespace ApiTarefas.Services
{
    /// <summary>
    /// Lançada quando uma regra de negócio é quebrada
    /// Amensagem é escrita pra qm usa a api.
    /// </summary>
    public class RegraDeNegocioException : Exception
    {
        public RegraDeNegocioException(string mensagem) : base(mensagem)
        {
        }
    }
}
