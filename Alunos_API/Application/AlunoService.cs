// Application/AlunoService.cs
using Alunos_API.Domain;

namespace Alunos_API.Application
{
    public class AlunoService
    {
        private readonly IAlunoRepository _alunoRepository;

        public AlunoService(IAlunoRepository alunoRepository)
        {
            _alunoRepository = alunoRepository;
        }

        public async Task<string> MatricularAlunoAsync(Aluno aluno)
        {
            if (string.IsNullOrEmpty(aluno.FirstName) || aluno.FirstName.Length > 50)
            {
                return "Não pode ser nulo, Máximo 50 caracteres.";
            }

            if (!aluno.Email.EndsWith("@faculdade.edu"))
            {
                return "E-mail deve conter @faculdade.edu.";
            }

            var existingAluno = await _alunoRepository.GetAlunoByEmailAsync(aluno.Email);
            if (existingAluno != null)
            {
                return "E-mail já cadastrado.";
            }

            await _alunoRepository.AddAlunoAsync(aluno);
            return "Aluno matriculado.";
        }

        public async Task<Aluno> GetAlunoByEmailAsync(string email)
        {
            return await _alunoRepository.GetAlunoByEmailAsync(email);
        }
        public async Task<List<Aluno>> ListarTodosAsync()
        {
            return await _alunoRepository.ListarTodosAsync();
        }
    }
}