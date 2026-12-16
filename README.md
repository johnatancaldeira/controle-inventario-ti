# Controle de Inventário de TI

[![.NET](https://github.com/johnatancaldeira/controle-inventario-ti/actions/workflows/dotnet.yml/badge.svg)](https://github.com/johnatancaldeira/controle-inventario-ti/actions/workflows/dotnet.yml)

Aplicação web em **ASP.NET Core MVC (.NET 8)** para controlar o inventário de
equipamentos de TI de uma instituição: computadores, notebooks, impressoras,
monitores e periféricos, com setores, responsáveis e histórico de manutenções.

Projeto pessoal de portfólio de **Johnatan Souza**, estudante de Análise e
Desenvolvimento de Sistemas na Estácio e estagiário de TI na Prefeitura de
Nova Iguaçu, com atuação na Secretaria Municipal de Educação (SEMED).
O projeto é inspirado na rotina de suporte de TI e **não é um sistema oficial
da Prefeitura nem da SEMED**.

## Demonstração rápida

![Cadastro de um notebook fictício e registro de manutenção preventiva no histórico do equipamento](docs/demo-inventario.gif)

> ⚠️ **Dados de exemplo:** ao rodar pela primeira vez, o banco é populado com
> dados **fictícios** (setores, usuários e patrimônios de exemplo, marcados
> como “(exemplo)” no código em `src/ControleInventarioTi/Data/DbInitializer.cs`).
> Eles servem apenas para demonstrar o sistema. Apague-os ou troque pelos
> dados reais antes de usar em produção.

## Prints do sistema

![Dashboard do inventário](docs/dashboard.png)

![Lista de equipamentos](docs/equipamentos.png)

## O que o projeto faz

- **Dashboard** (`/`) com contagens: total, em uso, em manutenção,
  disponíveis e baixados, além dos últimos equipamentos e manutenções.
- **Equipamentos** (`/Equipamentos`)
  - Cadastro com patrimônio (único), tipo, marca, modelo, número de série,
    status, setor, responsável e data de aquisição.
  - Busca por patrimônio, marca, modelo ou número de série.
  - Filtros por status, tipo e setor.
  - Exportação da lista para CSV (`/Equipamentos/ExportarCsv`), respeitando os filtros aplicados — pronto para abrir no Excel.
  - Edição, exclusão e página de detalhes com o histórico de manutenções.
- **Manutenções** (`/Manutencoes`)
  - Registro de manutenção preventiva ou corretiva por equipamento, com
    data, descrição, responsável e custo.
- **Usuários / responsáveis** (`/Usuarios`) — cadastro com nome, e-mail,
  cargo, setor e status ativo.
- **Setores** (`/Setores`) — cadastro de setores e localizações.

### Status de um equipamento

| Status | Significado |
| --- | --- |
| Em uso | Em uso por um responsável/setor |
| Em manutenção | Em conserto ou manutenção |
| Disponível | Livre para ser alocado |
| Baixado | Descartado / fora de uso |

## Tecnologias

- ASP.NET Core MVC — .NET 8
- C# 12, Razor, Bootstrap 5
- Entity Framework Core 8 + **SQLite** (banco local, sem servidor)
- xUnit (testes unitários)

## Como rodar

Pré-requisitos: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
# 1. Clone o repositório
git clone https://github.com/johnatancaldeira/controle-inventario-ti.git
cd controle-inventario-ti

# 2. Rode a aplicação (o banco inventario.db é criado automaticamente)
dotnet run --project src/ControleInventarioTi

# 3. Abra no navegador
# http://localhost:5000  (a porta exata aparece no terminal)
```

### Rodar os testes

```bash
dotnet test
```

## Estrutura de pastas

```
controle-inventario-ti/
├── ControleInventarioTi.sln
├── README.md
├── src/
│   └── ControleInventarioTi/
│       ├── Program.cs                 # Configuração, SQLite e seed inicial
│       ├── appsettings.json           # Connection string (Data Source=inventario.db)
│       ├── Controllers/
│       │   ├── HomeController.cs      # Dashboard
│       │   ├── EquipamentosController.cs
│       │   ├── ManutencoesController.cs
│       │   ├── UsuariosController.cs
│       │   └── SetoresController.cs
│       ├── Models/
│       │   ├── Equipamento.cs         # + TipoEquipamento e StatusEquipamento
│       │   ├── Manutencao.cs
│       │   ├── Usuario.cs
│       │   ├── Setor.cs
│       │   └── DashboardViewModel.cs
│       ├── Data/
│       │   ├── AppDbContext.cs        # EF Core: DbSets e relacionamentos
│       │   └── DbInitializer.cs       # Dados de exemplo (fictícios)
│       ├── Services/
│       │   └── DashboardService.cs    # Cálculo das contagens do dashboard
│       └── Views/                     # Razor: Home, Equipamentos, Manutencoes, Usuarios, Setores
└── tests/
    └── ControleInventarioTi.Tests/
        └── DashboardServiceTests.cs   # Testes das contagens do dashboard
```

## Como o banco funciona

- O arquivo `inventario.db` (SQLite) é criado na pasta
  `src/ControleInventarioTi/` na primeira execução (`EnsureCreated`).
- Para começar do zero, apague o arquivo `inventario.db` e rode novamente:
  o banco é recriado com os dados de exemplo.
- O arquivo do banco **não** vai para o Git (está no `.gitignore`).

## Próximos passos

- [ ] Autenticação de usuários (login) para restringir o acesso
- [ ] Relatório de equipamentos por setor e de manutenções por período
- [ ] Upload de foto/nota fiscal por equipamento
- [ ] Paginação na lista de equipamentos
- [ ] Migrar o seed para EF Core Migrations (`dotnet ef migrations add ...`)
