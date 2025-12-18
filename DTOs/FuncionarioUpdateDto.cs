using System.ComponentModel.DataAnnotations;

namespace ApiEmpresasFuncionarios.DTOs
{    
    /// DTO para receber os dados necessários para atualizar um Funcionario existente via API.    
    public class FuncionarioUpdateDto
    {        
        ///ID do funcionário. Campo gerado automaticamente.        
        public int Id { get; set; }
        
        /// Nome completo do funcionário. Campo obrigatório.        
        [Required(ErrorMessage = "O campo Nome é obrigatório.")]
        [StringLength(150, ErrorMessage = "O campo Nome não pode exceder 150 caracteres.")]
        public string? Nome { get; set; }
        
        /// CPF do funcionário. Campo obrigatório e único.       
        [Required(ErrorMessage = "O campo CPF é obrigatório.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "O CPF deve ter 11 dígitos.")]
        public string? CPF { get; set; }
        
        /// Cargo do funcionário. Campo obrigatório.        
        [Required(ErrorMessage = "O campo Cargo é obrigatório.")]
        [StringLength(100, ErrorMessage = "O campo Cargo não pode exceder 100 caracteres.")]
        public string? Cargo { get; set; }
        
        /// ID da empresa associada a este funcionário. Campo obrigatório.      
        [Required(ErrorMessage = "O campo IdEmpresa é obrigatório.")]
        public int IdEmpresa { get; set; }

        // Nenhuma propriedade 'Empresa' (objeto completo) aqui.
        // O Id do funcionário será passado na rota (PUT /Funcionarios/{id}).
    }
}