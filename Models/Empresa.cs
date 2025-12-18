using System.ComponentModel.DataAnnotations; // Importa para usar Data Annotations

namespace ApiEmpresasFuncionarios.Models // Use o namespace do seu projeto
{    
    /// Representa uma Empresa no sistema.   
    public class Empresa
    {       
        /// Identificador único da empresa (Chave Primária).        
        [Key] // Indica que Id é a chave primária
        public int Id { get; set; }
        
        /// Nome fantasia da empresa. Campo obrigatório.        
        [Required(ErrorMessage = "O campo Nome Fantasia é obrigatório.")] // Validação: campo obrigatório
        [StringLength(100, ErrorMessage = "O campo Nome Fantasia não pode exceder 100 caracteres.")] // Validação: tamanho máximo
        public string? NomeFantasia { get; set; }
        
        /// CNPJ da empresa. Campo obrigatório e único.        
        [Required(ErrorMessage = "O campo CNPJ é obrigatório.")]
        [StringLength(14, MinimumLength = 14, ErrorMessage = "O CNPJ deve ter 14 dígitos.")] // Validação: tamanho fixo
        public string? CNPJ { get; set; } // Em produção, talvez validar formato com regex
   
        /// Razão Social da empresa. Campo obrigatório.
        [Required(ErrorMessage = "O campo Razão Social é obrigatório.")]
        [StringLength(200, ErrorMessage = "O campo Razão Social não pode exceder 200 caracteres.")]
        public string? RazaoSocial { get; set; }

        // Propriedade de navegação para Funcionários (Relação 1:N) 
        // Certifique-se que o nome está exatamente como abaixo, incluindo o namespace do Funcionario
        public virtual ICollection<Funcionario>? Funcionarios { get; set; }
    }
}