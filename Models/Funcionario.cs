using System.ComponentModel.DataAnnotations;

namespace ApiEmpresasFuncionarios.Models
{   
    /// Representa um Funcionário no sistema.    
    public class Funcionario
    {        
        /// Identificador único do funcionário (Chave Primária).        
        [Key]
        public int Id { get; set; }
      
        /// Nome completo do funcionário. Campo obrigatório.        
        [Required(ErrorMessage = "O campo Nome é obrigatório.")]
        [StringLength(150, ErrorMessage = "O campo Nome não pode exceder 150 caracteres.")]
        public string? Nome { get; set; }
        
        /// CPF do funcionário. Campo obrigatório e único.        
        [Required(ErrorMessage = "O campo CPF é obrigatório.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "O CPF deve ter 11 dígitos.")]
        public string? CPF { get; set; } // Em produção, talvez validar formato com regex
        
        /// Cargo do funcionário. Campo obrigatório.       
        [Required(ErrorMessage = "O campo Cargo é obrigatório.")]
        [StringLength(100, ErrorMessage = "O campo Cargo não pode exceder 100 caracteres.")]
        public string? Cargo { get; set; }
       
        /// Chave Estrangeira referenciando a Empresa associada a este funcionário.        
        [Required(ErrorMessage = "O campo IdEmpresa é obrigatório.")]
        public int IdEmpresa { get; set; }

        // Propriedade de navegação para Empresa
        // Representa a relação N:1 entre Funcionário e Empresa
        public virtual Empresa? Empresa { get; set; }
    }
}