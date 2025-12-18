using Microsoft.EntityFrameworkCore; // Importa o Entity Framework Core
using ApiEmpresasFuncionarios.Models; // Importa os modelos criados

namespace ApiEmpresasFuncionarios.Data
{    
    /// Contexto do banco de dados para a API.
    /// Gerencia as entidades Empresa e Funcionario.   
    public class AppDbContext : DbContext
    {
        /// Construtor do contexto.
        /// Recebe as opções de configuração do Entity Framework.       
        /// <param name="options">Opções de configuração do DbContext.</param>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            // Chama o construtor da classe base (DbContext) passando as opções
        }

        // Conjuntos de dados (DbSets) para as entidades        
        /// DbSet para entidades do tipo Empresa.        
        public DbSet<Empresa> Empresas { get; set; }
        
        /// DbSet para entidades do tipo Funcionario.        
        public DbSet<Funcionario> Funcionarios { get; set; }
        
        /// Método chamado quando o modelo é sendo criado.
        /// Permite configurar mapeamentos e relacionamentos.        
        /// <param name="modelBuilder">Construtor do modelo.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração do relacionamento 1:N entre Empresa e Funcionario
            modelBuilder.Entity<Funcionario>()
                .HasOne(f => f.Empresa) // Funcionario tem um (HasOne) Empresa
                .WithMany(e => e.Funcionarios) // Empresa tem muitos (WithMany) Funcionarios
                .HasForeignKey(f => f.IdEmpresa) // A FK na tabela Funcionario é IdEmpresa
                .OnDelete(DeleteBehavior.Cascade); // Se Empresa for deletada, seus Funcionarios também serão (Cascade)

            // Exemplo de configuração de índice único (opcional, mas útil para CNPJ e CPF)
            modelBuilder.Entity<Empresa>()
                .HasIndex(e => e.CNPJ)
                .IsUnique(); // Garante unicidade do CNPJ

            modelBuilder.Entity<Funcionario>()
                .HasIndex(f => f.CPF)
                .IsUnique(); // Garante unicidade do CPF
        }
    }
}