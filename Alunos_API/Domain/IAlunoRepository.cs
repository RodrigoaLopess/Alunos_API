namespace Alunos_API.Domain
{
    public interface IAlunoRepository
    {
        Task<Aluno> GetAlunoByEmailAsync(string email);
        Task AddAlunoAsync(Aluno aluno);

        Task<List<Aluno>> ListarTodosAsync();
    }
}
