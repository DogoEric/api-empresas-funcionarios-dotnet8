using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiEmpresasFuncionarios.Data;
using ApiEmpresasFuncionarios.Models;
using ApiEmpresasFuncionarios.DTOs; // Adicione esta diretiva using

namespace ApiEmpresasFuncionarios.Controllers
{
    [ApiController]
    [Route("[controller]")] // Define o caminho base para os endpoints deste controller: /Empresas
    public class EmpresasController : ControllerBase
    {
        private readonly AppDbContext _context; // Declaração do contexto injetado
       
        /// Construtor do controller.
        /// Recebe o contexto do banco de dados via injeção de dependência.       
        /// <param name="context">Instância do AppDbContext.</param>
        public EmpresasController(AppDbContext context)
        {
            _context = context; // Atribui o contexto recebido ao campo privado
        }

        // GET: /Empresas        
        /// Obtém todas as empresas cadastradas.        
        /// <returns>Uma lista de empresas.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Empresa>>> GetEmpresas()
        {
            try
            {
                // Busca todas as empresas no banco de forma assíncrona
                var empresas = await _context.Empresas.ToListAsync();
                return Ok(empresas); // Retorna status 200 OK com a lista
            }
            catch (Exception ex)
            {
                // Trata erros genéricos na consulta
                return StatusCode(500, new { message = "Erro interno ao buscar empresas.", error = ex.Message });
            }
        }

        // GET: /Empresas/5        
        /// Obtém uma empresa específica pelo ID.        
        /// <param name="id">ID da empresa.</param>
        /// <returns>A empresa encontrada ou NotFound.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Empresa>> GetEmpresa(int id)
        {
            try
            {
                // Busca a empresa pelo ID de forma assíncrona
                var empresa = await _context.Empresas.FindAsync(id);

                // Se a empresa não for encontrada, retorna 404 Not Found
                if (empresa == null)
                {
                    return NotFound(new { message = $"Empresa com ID {id} não encontrada." });
                }

                return Ok(empresa); // Retorna status 200 OK com a empresa
            }
            catch (Exception ex)
            {
                 return StatusCode(500, new { message = "Erro interno ao buscar empresa.", error = ex.Message });
            }
        }

        // POST: /Empresas        
        /// Cria uma nova empresa.        
        /// <param name="empresaCreateDto">Dados da empresa a ser criada (via DTO).</param>
        /// <returns>A empresa criada com status 201 Created.</returns>
        [HttpPost]
        public async Task<ActionResult<Empresa>> PostEmpresa(EmpresaCreateDto empresaCreateDto) // Usando o DTO como parâmetro
        {
            try
            {
                // Validação manual dos dados recebidos (Data Annotations já faz parte, mas é bom verificar ModelState)
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState); // Retorna 400 Bad Request com os erros de validação
                }

                // Mapeia o DTO para o modelo Empresa
                var empresa = new Empresa
                {
                    NomeFantasia = empresaCreateDto.NomeFantasia,
                    CNPJ = empresaCreateDto.CNPJ,
                    RazaoSocial = empresaCreateDto.RazaoSocial
                    // A propriedade 'Funcionarios' não é mapeada, pois não vem no DTO
                };

                // Adiciona a nova empresa ao contexto
                _context.Empresas.Add(empresa);
                // Salva as mudanças no banco de forma assíncrona
                await _context.SaveChangesAsync();

                // Retorna status 201 Created com a URL e os dados da empresa recém-criada
                // O objeto retornado é o modelo Empresa, que inclui 'Funcionarios' (se carregado)
                return CreatedAtAction(nameof(GetEmpresa), new { id = empresa.Id }, empresa);
            }
            catch (Exception ex)
            {
                 return StatusCode(500, new { message = "Erro interno ao criar empresa.", error = ex.Message });
            }
        }

        // PUT: /Empresas/5        
        /// Atualiza os dados de uma empresa existente.        
        /// <param name="id">ID da empresa a ser atualizada.</param>
        /// <param name="empresaUpdateDto">Novos dados da empresa (via DTO).</param>
        /// <returns>Status 204 No Content se bem sucedido.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmpresa(int id, EmpresaUpdateDto empresaUpdateDto) // Usando o DTO como parâmetro
        {
            // Verifica se o ID no caminho corresponde ao ID do objeto enviado
            // (Agora o ID vem na rota, não no corpo DTO)
            // if (id != empresaUpdateDto.Id) { ... } -> Não é mais necessário, pois o ID está na rota.

             try
            {
                // Validação dos dados recebidos
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Busca a empresa existente no banco
                var empresaExistente = await _context.Empresas.FindAsync(id);
                if (empresaExistente == null)
                {
                    return NotFound(new { message = $"Empresa com ID {id} não encontrada para atualização." });
                }

                // Atualiza os campos da empresa existente com os valores do DTO
                empresaExistente.NomeFantasia = empresaUpdateDto.NomeFantasia;
                empresaExistente.CNPJ = empresaUpdateDto.CNPJ;
                empresaExistente.RazaoSocial = empresaUpdateDto.RazaoSocial;
                // A propriedade 'Funcionarios' não é atualizada aqui, pois não vem no DTO

                // O EF Core já rastreia a entidade 'empresaExistente'
                // Não é necessário chamar _context.Entry(empresaExistente).State = EntityState.Modified;

                try
                {
                     // Salva as mudanças no banco de forma assíncrona
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    // Verifica se a empresa com o ID ainda existe no banco                   
                    if (!EmpresaExists(id))
                    {
                        // Se não existir, retorna 404 Not Found
                        return NotFound(new { message = $"Empresa com ID {id} não encontrada para atualização." });
                    }
                    else
                    {
                         // Se existir, outro erro ocorreu
                         throw; // Re-lança a exceção original
                    }
                }

                // Retorna 204 No Content indicando sucesso sem conteúdo retornado
                return NoContent();
            }
            catch (Exception ex)
            {
                 return StatusCode(500, new { message = "Erro interno ao atualizar empresa.", error = ex.Message });
            }
        }

        // DELETE: /Empresas/5        
        /// Exclui uma empresa existente.        
        /// <param name="id">ID da empresa a ser excluída.</param>
        /// <returns>Status 204 No Content se bem sucedido.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmpresa(int id)
        {
             try
            {
                // Busca a empresa pelo ID
                var empresa = await _context.Empresas.FindAsync(id);
                if (empresa == null)
                {
                    // Se não encontrar, retorna 404 Not Found
                    return NotFound(new { message = $"Empresa com ID {id} não encontrada para exclusão." });
                }

                // Remove a empresa do contexto
                _context.Empresas.Remove(empresa);
                // Salva as mudanças no banco de forma assíncrona
                await _context.SaveChangesAsync();

                // Retorna 204 No Content indicando sucesso
                return NoContent();
            }
            catch (Exception ex)
            {
                 return StatusCode(500, new { message = "Erro interno ao excluir empresa.", error = ex.Message });
            }
        }
        
        /// Verifica se uma empresa existe no banco de dados.       
        /// <param name="id">ID da empresa.</param>
        /// <returns>True se existir, False caso contrário.</returns>
        private bool EmpresaExists(int id)
        {
            return _context.Empresas.Any(e => e.Id == id);
        }
    }
}