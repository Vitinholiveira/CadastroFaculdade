
# Sistema de Cadastro de Produtos

Aplicação web desenvolvida com C# e ASP.NET Core MVC para gerenciamento e cadastro de produtos.

## Sobre o projeto

O sistema foi desenvolvido com o objetivo de praticar desenvolvimento web utilizando ASP.NET Core MVC, organização de aplicações em camadas, integração com banco de dados e autenticação de usuários.

## Funcionalidades

- Login de funcionários.
- Controle de acesso ao cadastro de produtos.
- Cadastro e gerenciamento de produtos.
- Integração com banco de dados SQLite.
- Organização utilizando o padrão MVC.

## Tecnologias utilizadas

- C#
- ASP.NET Core MVC
- .NET 8
- SQLite
- HTML
- CSS
- JavaScript

## Estrutura do projeto

- Controllers: gerenciamento das requisições e regras de aplicação.
- Models: representação dos dados.
- Views: interfaces da aplicação.
- Data: acesso e configuração do banco de dados.
- wwwroot: arquivos estáticos da aplicação.

## Como executar

1. Clone o repositório:

```bash
git clone https://github.com/Vitinholiveira/CadastroFaculdade.git
```

2. Entre na pasta:

```bash
cd CadastroFaculdade
```

3. Configure as credenciais iniciais do funcionário:

```bash
dotnet user-secrets set "BootstrapEmployee:Username" "funcionario" --project CadastroFaculdade.csproj
```

```bash
dotnet user-secrets set "BootstrapEmployee:Password" "SuaSenhaForte123" --project CadastroFaculdade.csproj
```

4. Restaure as dependências:

```bash
dotnet restore
```

5. Execute a aplicação:

```bash
dotnet run
```

6. Acesse o endereço local informado pelo terminal e entre na tela de login.

## Banco de dados

O projeto utiliza SQLite para armazenar os dados dos produtos e informações relacionadas à conta do funcionário.

As credenciais iniciais devem ser configuradas utilizando User Secrets, evitando armazenar senhas diretamente no código.

## Aprendizados

- Desenvolvimento web com ASP.NET Core MVC.
- Programação utilizando C#.
- Organização de projetos com Controllers, Models e Views.
- Integração com banco de dados SQLite.
- Implementação de autenticação.
- Gerenciamento de configurações sensíveis com User Secrets.

## Autor

Victor Oliveira

GitHub: https://github.com/Vitinholiveira
