// API/AlunoController.cs
using Alunos_API.Application;
using Alunos_API.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Alunos_API.API
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlunoController : ControllerBase
    {
        private readonly AlunoService _alunoService;

        public AlunoController(AlunoService alunoService)
        {
            _alunoService = alunoService;
        }

        [HttpPost("matricular")]
        public async Task<IActionResult> MatricularAluno([FromBody] Aluno aluno)
        {
            var resultado = await _alunoService.MatricularAlunoAsync(aluno);
            if (resultado == "Aluno matriculado.")
            {
                return Ok(resultado);
            }
            return BadRequest(resultado);
        }

        [HttpGet("{email}")]
        public async Task<IActionResult> GetAlunoByEmail(string email)
        {
            var aluno = await _alunoService.GetAlunoByEmailAsync(email);
            if (aluno == null)
            {
                return NotFound("Aluno não encontrado.");
            }
            return Ok(aluno);
        }

        // Novo endpoint para listar todos os alunos
        [HttpGet("todos")]
        public async Task<IActionResult> ListarTodos()
        {
            var alunos = await _alunoService.ListarTodosAsync();
            return Ok(alunos);
        }
    }
}