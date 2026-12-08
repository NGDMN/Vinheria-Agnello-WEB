# Vinheria Agnello — Estoque (C#)

Módulo de persistência em **C# / ASP.NET Core MVC (.NET 10)** para o estoque de vinhos da Vinheria Agnello (PBL FIAP, Sprint 4). Faz o CRUD da tabela `TB_Vinho` do mesmo **Azure SQL** usado pelo site em Java.

> **Ferramenta interna, sem login, para uso apenas local.** Não publique este módulo sem antes acrescentar autenticação e um perfil de administrador (a `TB_Usuario` só tem clientes).

## Como funciona

| Camada | Arquivo | Papel |
|---|---|---|
| Model | `Models/Vinho.cs`, `Models/TipoVinho.cs` | Entidades, com validações que repetem os `CHECK` da `TB_Vinho` |
| Data | `Data/EstoqueContext.cs` | Mapeia as tabelas **que já existem** (sem migrations) |
| Repository | `Repositories/IVinhoRepository.cs`, `VinhoRepository.cs` | Listar, buscar, cadastrar, editar e excluir |
| Controller | `Controllers/VinhosController.cs` | Ações Index, Details, Create, Edit e Delete |
| View | `Views/Vinhos/*.cshtml` | Telas Razor |

- **Exclusão lógica (soft delete):** excluir marca `ativo = 0`. O vinho some do estoque e do site, mas o registro continua na tabela. O usuário do banco nem tem permissão de `DELETE`.
- **Acesso a dados:** EF Core (`Microsoft.EntityFrameworkCore.SqlServer`). O schema continua sendo o de `database/ddl_agnello.sql`.
- **Segurança:** token antiforgery em todos os POST, lista de campos aceitos (`[Bind]`) nos formulários, página de erro detalhada só em Development, connection string fora do código.
- **Caminho da imagem:** o campo só aceita `img/vinhos/<arquivo>.(jpg|jpeg|png|webp)`. O valor vai para o atributo `src` do site em Java, que também o escapa com `<c:out>` (defesa em duas camadas contra XSS).

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Acesso ao Azure SQL da Vinheria (passos 1 e 2)

## Configuração

### 1. Criar o usuário do módulo no banco

Conectado ao banco da Vinheria como administrador, execute `../database/dcl_estoque.sql` (troque `<SENHA_FORTE>`).

### 2. Liberar o seu IP no firewall do Azure SQL

Cada integrante libera **somente o próprio IP**. Nunca crie uma regra que abra o intervalo inteiro (0.0.0.0 a 255.255.255.255).

```bash
az sql server firewall-rule create \
  --resource-group rg-vinheria \
  --server <nome-do-servidor> \
  --name estoque-<seu-nome> \
  --start-ip-address <SEU_IP> \
  --end-ip-address <SEU_IP>
```

Ou pelo portal: servidor SQL → **Networking** → **Add your client IPv4 address**.

### 3. Guardar a connection string em user-secrets

Dentro de `estoque-csharp/`:

```bash
dotnet user-secrets set "ConnectionStrings:Vinheria" "Server=tcp:<servidor>.database.windows.net,1433;Initial Catalog=<banco>;User ID=vinheria_estoque;Password=<senha>;Encrypt=True;TrustServerCertificate=False;Connection Timeout=60;"
```

Os segredos ficam no perfil do seu usuário do sistema operacional, fora do repositório.

### 4. Executar

```bash
dotnet run
```

Abra http://localhost:5080. O banco serverless entra em repouso quando ocioso: se a primeira tela demorar 30 a 60 segundos, é ele acordando.

## Teste de integração com o site

1. No módulo, edite um vinho e zere o **Estoque**.
2. Abra o site publicado (Vinheria-Agnello-WEB) e faça login: o vinho aparece com o selo **Esgotado**.
