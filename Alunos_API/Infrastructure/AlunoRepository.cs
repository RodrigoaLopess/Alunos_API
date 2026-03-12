using Alunos_API.Domain;

namespace Alunos_API.Infrastructure
{
    public class AlunoRepository : IAlunoRepository
    {
        private readonly List<Aluno> _alunos;

        public AlunoRepository()
        {
            _alunos = new List<Aluno>();
        }

        public async Task<Aluno> GetAlunoByEmailAsync(string email)
        {
            return _alunos.FirstOrDefault(a => a.Email == email);
        }

        public async Task AddAlunoAsync(Aluno aluno)
        {
            _alunos.Add(aluno);
        }

        public async Task<List<Aluno>> ListarTodosAsync() 
        {
            return _alunos;
        }
    }
}
