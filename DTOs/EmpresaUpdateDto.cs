using System.ComponentModel.DataAnnotations;

namespace ApiEmpresasFuncionarios.DTOs
{    
    /// DTO para receber os dados necessários para atualizar uma Empresa existente via API.    
    public class EmpresaUpdateDto
    {   
        /// Id da empresa. Campo obrigatório.        
        [Required(ErrorMessage = "O campo Id é obrigatório.")]       
        public int Id { get; set; }

        /// Nome fantasia da empresa. Campo obrigatório.        
        [Required(ErrorMessage = "O campo Nome Fantasia é obrigatório.")]
        [StringLength(100, ErrorMessage = "O campo Nome Fantasia não pode exceder 100 caracteres.")]
        public string? NomeFantasia { get; set; }
        
        /// CNPJ da empresa. Campo obrigatório e único.        
        [Required(ErrorMessage = "O campo CNPJ é obrigatório.")]
        [StringLength(14, MinimumLength = 14, ErrorMessage = "O CNPJ deve ter 14 dígitos.")]
        public string? CNPJ { get; set; }
        
        /// Razão Social da empresa. Campo obrigatório.        
        [Required(ErrorMessage = "O campo Razão Social é obrigatório.")]
        [StringLength(200, ErrorMessage = "O campo Razão Social não pode exceder 200 caracteres.")]
        public string? RazaoSocial { get; set; }

        // Nenhuma propriedade 'Funcionarios' aqui.
        // O Id da empresa será passado na rota (PUT /Empresas/{id}).
    }
}