# API de Cadastro de Empresas e Funcionários

Esta é uma API REST desenvolvida em C# com .NET 8, seguindo o padrão MVC e utilizando Entity Framework Core, que permite o gerenciamento (CRUD completo) de cadastros de empresas e seus respectivos funcionários.

## Requisitos

Para executar este projeto, você precisa ter instalados:

*   [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
*   [Docker Desktop](https://www.docker.com/products/docker-desktop/) (para rodar o banco de dados MySQL em contêiner)

## Tecnologias Utilizadas

*   **Linguagem:** C# 12
*   **Framework:** .NET 8 (ASP.NET Core Web API)
*   **Banco de Dados:** MySQL (via Docker)
*   **ORM:** Entity Framework Core (Pomelo.EntityFrameworkCore.MySql v9.0.0)
*   **Documentação:** Swagger UI (Swashbuckle.AspNetCore)
*   **Padrão de Projeto:** MVC (Model, View, Controller), com DTOs para entrada/saída de dados
*   **IDE Recomendada:** Visual Studio Code

## Configuração e Execução

Siga estes passos para configurar e executar a API localmente:

1.  **Clonar ou Baixar o Projeto:**
    *   Baixe o código fonte do projeto e extraia em um diretório local.

2.  **Iniciar o Banco de Dados MySQL via Docker:**
    *   Abra um terminal ou prompt de comando.
    *   Primeiro, crie um volume Docker para persistência de dados (opcional, mas recomendado):
        ```bash
        docker volume create meubancodedados_vol
        ```
    *   Em seguida, execute o comando para iniciar um container MySQL em modo detached (background), mapeando a porta 3306 e usando o volume criado:
        ```bash
        docker run -d -p 3306:3306 --name mysql_api_empresas_func -e MYSQL_ROOT_PASSWORD=root -v meubancodedados_vol:/var/lib/mysql mysql:latest
        ```
        *   `--name mysql_api_empresas_func`: Nomeia o container.
        *   `-e MYSQL_ROOT_PASSWORD=root...`: Define a senha para o usuário root do MySQL. **Substitua `root` por uma senha segura.**
        *   `-v meubancodedados_vol:/var/lib/mysql`: Cria e usa um volume chamado `meubancodedados_vol` para persistência dos dados do MySQL.

3.  **Navegar até o Diretório do Projeto:**
    *   No terminal, navegue até a pasta raiz do projeto (onde está o arquivo `.csproj`).
        ```bash
        cd caminho/para/seu/projeto/ApiEmpresasFuncionarios
        ```

4.  **Restaurar Dependências:**
    *   Execute o comando para restaurar os pacotes NuGet necessários.
        ```bash
        dotnet restore
        ```

5.  **Atualizar o Banco de Dados com as Migrations:**
    *   Execute o comando para aplicar as migrations iniciais e criar as tabelas no MySQL.
        ```bash
        dotnet ef database update
        ```
        *   Certifique-se de que a string de conexão em `appsettings.Development.json` esteja correta e apontando para o container MySQL rodando (geralmente `Server=localhost;Database=ApiEmpresasDB;User=root;Password=root;`).

6.  **Executar a API:**
    *   Execute o comando para iniciar a aplicação.
        ```bash
        dotnet run
        ```
    *   A API normalmente iniciará em `http://localhost:5288`.

7.  **Acessar a Documentação (Swagger UI):**
    *   Após a execução, abra seu navegador e acesse `http://localhost:5288/swagger`.
    *   A interface do Swagger estará disponível para explorar e testar os endpoints da API.

## Estrutura do Projeto

*   **`Models/`**: Contém as classes de modelo de domínio (`Empresa.cs`, `Funcionario.cs`) com validações via Data Annotations e propriedades de navegação para representar os relacionamentos.
*   **`Controllers/`**: Contém os controladores (`EmpresasController.cs`, `FuncionariosController.cs`) responsáveis pelos endpoints REST. Utilizam DTOs para entrada de dados.
*   **`Data/`**: Contém o contexto do Entity Framework (`AppDbContext.cs`) que define as entidades e o acesso ao banco de dados.
*   **`DTOs/`**: Contém os objetos de transferência de dados (`EmpresaCreateDto.cs`, `EmpresaUpdateDto.cs`, `FuncionarioCreateDto.cs`, `FuncionarioUpdateDto.cs`) usados para entrada e saída de dados nos endpoints, isolando o modelo de domínio e evitando a exposição de propriedades de navegação complexas nos exemplos de entrada do Swagger.
*   **`Program.cs`**: Ponto de entrada da aplicação, onde os serviços são registrados e o pipeline de requisições é configurado.
*   **`appsettings.json` / `appsettings.Development.json`**: Arquivos de configuração, incluindo a string de conexão com o banco de dados.

## Endpoints Disponíveis

A API disponibiliza os seguintes endpoints RESTful:

### Empresas

*   `GET /Empresas` - Lista todas as empresas.
*   `GET /Empresas/{id}` - Obtém os detalhes de uma empresa específica pelo ID.
*   `POST /Empresas` - Cria uma nova empresa. Exemplo de JSON de entrada (usando `EmpresaCreateDto`):
    ```json
    {
      "nomeFantasia": "Minha Nova Empresa LTDA",
      "cnpj": "12345678901234",
      "razaoSocial": "Minha Nova Empresa Limitada"
    }
    ```
    *   *Observe que a propriedade `funcionarios` não está presente no modelo de entrada do Swagger UI.*
*   `PUT /Empresas/{id}` - Atualiza os dados de uma empresa existente. Exemplo de JSON de entrada (usando `EmpresaUpdateDto`):
    ```json
    {
      "nomeFantasia": "Nova Razão Social S/A",
      "cnpj": "12345678901234",
      "razaoSocial": "Nova Razão Social S/A"
    }
    ```
    *   *Observe que a propriedade `funcionarios` não está presente no modelo de entrada do Swagger UI.*
*   `DELETE /Empresas/{id}` - Exclui uma empresa pelo ID.

### Funcionários

*   `GET /Funcionarios` - Lista todos os funcionários e seus dados de empresa associada.
*   `GET /Funcionarios/{id}` - Obtém os detalhes de um funcionário específico pelo ID.
*   `POST /Funcionarios` - Cria um novo funcionário, associando-o a uma empresa existente. Exemplo de JSON de entrada (usando `FuncionarioCreateDto`):
    ```json
    {
      "nome": "Maria Oliveira",
      "cpf": "98765432109",
      "cargo": "Analista de Sistemas",
      "idEmpresa": 1 // Substitua '1' pelo ID real da empresa existente
    }
    ```
    *   *Observe que a propriedade `empresa` (objeto completo da empresa) não está presente no modelo de entrada do Swagger UI.*
*   `PUT /Funcionarios/{id}` - Atualiza os dados de um funcionário existente. Exemplo de JSON de entrada (usando `FuncionarioUpdateDto`):
    ```json
    {
      "nome": "Maria Oliveira Silva",
      "cpf": "98765432109",
      "cargo": "Analista Sênior de Sistemas",
      "idEmpresa": 1 // Substitua '1' pelo ID real da empresa existente
    }
    ```
    *   *Observe que a propriedade `empresa` (objeto completo da empresa) não está presente no modelo de entrada do Swagger UI.*
*   `DELETE /Funcionarios/{id}` - Exclui um funcionário pelo ID.

> **Observação:** Para operações de criação (POST) e atualização (PUT) de funcionários, é necessário informar um `IdEmpresa` válido existente no banco de dados.

## Observações

*   As validações dos dados de entrada são feitas usando `Data Annotations` nos modelos e DTOs.
*   O tratamento de erros está implementado para fornecer mensagens claras em caso de falhas (ex: registro não encontrado, violação de regra de negócio).
*   As relações entre as entidades (Empresa 1:N Funcionario) são gerenciadas pelo Entity Framework Core.
*   A utilização de **DTOs** para entrada de dados (`EmpresaCreateDto`, `FuncionarioCreateDto`, etc.) foi implementada para garantir que propriedades de navegação complexas (como `Funcionarios` em `Empresa` ou `Empresa` em `Funcionario`) **não apareçam** nos exemplos de JSON de entrada no Swagger UI, evitando confusão e erros de desserialização.
*   O projeto está configurado para compilar e executar corretamente com .NET 8 e as dependências especificadas.
*   É recomendável manter o volume do banco de dados vinculado a uma pasta local para persistência de dados entre reinicializações do container.