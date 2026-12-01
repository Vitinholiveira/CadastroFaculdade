# CadastroFaculdade

## Acesso de funcionários

O cadastro de produtos exige login. Na primeira execução, configure as credenciais do funcionário inicial com User Secrets (não coloque a senha no código nem no `appsettings.json`):

```powershell
dotnet user-secrets set "BootstrapEmployee:Username" "funcionario" --project CadastroFaculdade.csproj
dotnet user-secrets set "BootstrapEmployee:Password" "substitua-por-uma-senha-forte" --project CadastroFaculdade.csproj
```

A senha inicial precisa ter pelo menos 10 caracteres. Depois, execute a aplicação e entre em `/Account/Login`. Em produção, configure `BootstrapEmployee__Username` e `BootstrapEmployee__Password` como variáveis de ambiente protegidas.

Ao iniciar a aplicação, as credenciais configuradas são sincronizadas com a conta de funcionário correspondente no SQLite. Para trocar usuário ou senha, atualize os User Secrets (localmente) ou as variáveis de ambiente protegidas (produção) e reinicie a aplicação. A senha original nunca é armazenada, apenas seu hash.

## Banco de dados

O arquivo `faculdade.db`, definido em `ConnectionStrings:DefaultConnection` no `appsettings.json`, contém os produtos e o hash da senha do funcionário. A senha original não é armazenada.
