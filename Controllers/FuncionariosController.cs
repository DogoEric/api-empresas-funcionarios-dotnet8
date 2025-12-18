using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiEmpresasFuncionarios.Data;
using ApiEmpresasFuncionarios.Models;
using ApiEmpresasFuncionarios.DTOs; // Adicione esta diretiva using

namespace ApiEmpresasFuncionarios.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FuncionariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FuncionariosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Funcionarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Funcionario>>> GetFuncionarios()
        {
            try
            {
                // Carrega também os dados da Empresa associada (Include)
                var funcionarios = await _context.Funcionarios
                    .Include(f => f.Empresa) // Inclui os dados da empresa
                    .ToListAsync();
                return Ok(funcionarios);
            }
            catch (Exception ex)
            {
                 return StatusCode(500, new { message = "Erro interno ao buscar funcionários.", error = ex.Message });
            }
        }

        // GET: /Funcionarios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Funcionario>> GetFuncionario(int id)
        {
            try
            {
                // Carrega o funcionário e os dados da sua Empresa
                var funcionario = await _context.Funcionarios
                    .Include(f => f.Empresa) // Inclui os dados da empresa
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (funcionario == null)
                {
                    return NotFound(new { message = $"Funcionário com ID {id} não encontrado." });
                }

                return Ok(funcionario);
            }
            catch (Exception ex)
            {
                 return StatusCode(500, new { message = "Erro interno ao buscar funcionário.", error = ex.Message });
            }
        }

        // POST: /Funcionarios
        [HttpPost]
        public async Task<ActionResult<Funcionario>> PostFuncionario(FuncionarioCreateDto funcionarioCreateDto) // Usando o DTO
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validação extra: Verifica se a Empresa associada existe
                var empresa = await _context.Empresas.FindAsync(funcionarioCreateDto.IdEmpresa); // Usa o ID do DTO
                if (empresa == null)
                {
                    // Retorna erro se a empresa não existir
                    ModelState.AddModelError("IdEmpresa", "A empresa associada não foi encontrada.");
                    return BadRequest(ModelState);
                }

                // Mapeia o DTO para o modelo Funcionario
                var funcionario = new Funcionario
                {
                    Nome = funcionarioCreateDto.Nome,
                    CPF = funcionarioCreateDto.CPF,
                    Cargo = funcionarioCreateDto.Cargo,
                    IdEmpresa = funcionarioCreateDto.IdEmpresa // Usa o ID do DTO
                    // A propriedade 'Empresa' (objeto completo) não é mapeada aqui
                };

                _context.Funcionarios.Add(funcionario);
                await _context.SaveChangesAsync();

                // Carrega os dados da empresa para retornar junto com o funcionário criado
                await _context.Entry(funcionario)
                    .Reference(f => f.Empresa)
                    .LoadAsync(); // Carrega explicitamente a empresa

                return CreatedAtAction(nameof(GetFuncionario), new { id = funcionario.Id }, funcionario);
            }
            catch (Exception ex)
            {
                 return StatusCode(500, new { message = "Erro interno ao criar funcionário.", error = ex.Message });
            }
        }

        // PUT: /Funcionarios/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFuncionario(int id, FuncionarioUpdateDto funcionarioUpdateDto) // Usando o DTO
        {
            // if (id != funcionarioUpdateDto.Id) { ... } -> Não é necessário, o ID vem da rota

             try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Busca o funcionário existente no banco
                var funcionarioExistente = await _context.Funcionarios.FindAsync(id);
                if (funcionarioExistente == null)
                {
                    return NotFound(new { message = $"Funcionário com ID {id} não encontrado para atualização." });
                }

                // Validação extra: Verifica se a Nova Empresa associada existe
                var novaEmpresa = await _context.Empresas.FindAsync(funcionarioUpdateDto.IdEmpresa); // Usa o ID do DTO
                if (novaEmpresa == null)
                {
                    ModelState.AddModelError("IdEmpresa", "A empresa associada não foi encontrada.");
                    return BadRequest(ModelState);
                }

                // Atualiza os campos do funcionário existente com os valores do DTO
                funcionarioExistente.Nome = funcionarioUpdateDto.Nome;
                funcionarioExistente.CPF = funcionarioUpdateDto.CPF;
                funcionarioExistente.Cargo = funcionarioUpdateDto.Cargo;
                funcionarioExistente.IdEmpresa = funcionarioUpdateDto.IdEmpresa; // Atualiza o ID da empresa
                // A propriedade 'Empresa' (objeto completo) não é atualizada aqui

                // EF Core já rastreia a entidade

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FuncionarioExists(id))
                    {
                        return NotFound(new { message = $"Funcionário com ID {id} não encontrado para atualização." });
                    }
                    else
                    {
                         throw;
                    }
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                 return StatusCode(500, new { message = "Erro interno ao atualizar funcionário.", error = ex.Message });
            }
        }

        // DELETE: /Funcionarios/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFuncionario(int id)
        {
             try
            {
                var funcionario = await _context.Funcionarios.FindAsync(id);
                if (funcionario == null)
                {
                    return NotFound(new { message = $"Funcionário com ID {id} não encontrado para exclusão." });
                }

                _context.Funcionarios.Remove(funcionario);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                 return StatusCode(500, new { message = "Erro interno ao excluir funcionário.", error = ex.Message });
            }
        }

        private bool FuncionarioExists(int id)
        {
            return _context.Funcionarios.Any(e => e.Id == id);
        }
    }
}