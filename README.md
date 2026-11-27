# Sistema de Agência de Turismo

Aplicação web para gerenciar uma agência de turismo: cadastro de **pacotes turísticos** com vários destinos, **clientes**, **reservas** com controle de vagas, anotações internas e registro de operações. Construída com **ASP.NET Core 8 (Razor Pages)**, **C#** e **Entity Framework Core** sobre **SQLite**.

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Razor_Pages-512BD4)
![EF Core](https://img.shields.io/badge/EF_Core-8-68217A)
![SQLite](https://img.shields.io/badge/SQLite-003B57)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3)

---

## Funcionalidades

- **Pacotes turísticos**: CRUD completo com destinos (cidade e país), data de início, duração, preço da diária e capacidade. A lista mostra os valores em R$, as datas em dd/MM/aaaa e a situação de cada pacote (vagas disponíveis, esgotado ou encerrado).
- **Reservas**: um cliente reserva um pacote para uma data, seguindo as regras de negócio descritas abaixo.
- **Clientes**: cadastro com validação de nome, e-mail e telefone.
- **Exclusão lógica**: um pacote excluído sai das listagens, mas continua no banco (`IsDeleted` e `DeletedAt`).
- **Login**: autenticação por cookie. As páginas de cadastro, edição, exclusão e logs exigem login.
- **Notas**: anotações salvas como arquivos `.txt`, que podem ser listadas e lidas pela própria aplicação.
- **Calculadoras**: desconto de 10% na diária e valor total da reserva (dias × diária).
- **Registro de operações**: cada operação é gravada ao mesmo tempo no console, em arquivo e em memória.

## Regras de negócio

| Regra | Onde é garantida |
|---|---|
| Um pacote pode incluir vários destinos | Relacionamento N:N `PacoteTuristico` ↔ `CidadeDestino` |
| Só podem ser reservados pacotes com data futura | `ReservaService.ValidarAsync` |
| Ao atingir a capacidade máxima, novas reservas são bloqueadas | `ReservaService.ValidarAsync` + evento `CapacityReached` |
| Um cliente não pode reservar o mesmo pacote duas vezes para a mesma data | Validação no serviço + índice único no banco |

## Conceitos de C# aplicados

| Conceito | Uso no projeto |
|---|---|
| Delegate personalizado | `CalculateDelegate` aplica o desconto de 10% na diária (`Services/Calculos.cs`) |
| Delegate multicast | `Action<string>` encadeia `LogToConsole`, `LogToFile` e `LogToMemory` (`Services/LogService.cs`) |
| `Func` com lambda | `Func<int, int, decimal>` calcula o valor total da reserva |
| Evento | `Reserva.CapacityReached` dispara quando o pacote lota; o alerta é escrito no console (`Program.cs`) |
| Validação | Data Annotations + `ModelState.IsValid` nos formulários |
| Rota com parâmetro | `/PacoteTuristicoDetails/{id}` |
| Arquivos | `System.IO` para ler e gravar as notas em `wwwroot/files` |

## Modelo de dados

```mermaid
erDiagram
    PAIS_DESTINO ||--o{ CIDADE_DESTINO : possui
    PACOTE_TURISTICO }o--o{ CIDADE_DESTINO : inclui
    CLIENTE ||--o{ RESERVA : faz
    PACOTE_TURISTICO ||--o{ RESERVA : recebe

    PAIS_DESTINO {
        int Id
        string Nome
    }
    CIDADE_DESTINO {
        int Id
        string Nome
        int PaisDestinoId
    }
    PACOTE_TURISTICO {
        int Id
        string Titulo
        date DataInicio
        int QuantidadeDias
        int CapacidadeMaxima
        decimal Preco
        bool IsDeleted
        date DeletedAt
    }
    CLIENTE {
        int Id
        string Nome
        string Email
        string Telefone
    }
    RESERVA {
        int Id
        string NomeTitular
        int ClienteId
        int PacoteTuristicoId
        date DataReserva
    }
```

Os relacionamentos são configurados com **Fluent API** em `AgenciaTurismoContext`, e as validações de cada campo ficam em **Data Annotations** nas classes. A migration inicial já cria dados de exemplo: 4 países, 6 cidades, 4 pacotes e 3 clientes.

## Como executar

**Pré-requisito:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

```bash
git clone https://github.com/CodeByGiovanna/sistema-agencia-turismo-razor-pages.git
cd sistema-agencia-turismo-razor-pages/AgenciaTurismo
dotnet run --urls http://localhost:5080
```

Depois acesse **http://localhost:5080**. O banco `agenciaturismo.db` é criado automaticamente na primeira execução.

**Login de demonstração:** usuário `admin` · senha `turismo123`

> As credenciais ficam fixas no código (`Services/UsuarioFixo.cs`), apenas para fins de demonstração.

## Páginas

| Rota | Descrição | Login |
|---|---|:---:|
| `/PacotesTuristicos` | Lista de pacotes (Index, Details, Create, Edit, Delete) | Create, Edit e Delete |
| `/PacoteTuristicoDetails/{id}` | Detalhes do pacote com destinos e reservas | |
| `/CreatePacoteTuristico` | Cadastro de pacote com seleção de destinos | ✔ |
| `/CreateReserva` | Nova reserva com validação das regras de negócio | |
| `/CreateCliente` | Cadastro de clientes | |
| `/Descontos` | Calcula o desconto de 10% na diária | |
| `/CalcularReserva` | Calcula o valor total da reserva | |
| `/ViewNotes` | Cria, lista e lê anotações em `.txt` | |
| `/Logs` | Operações registradas em memória e em arquivo | ✔ |
| `/Login` | Entrada no sistema | |

## Estrutura do projeto

```
AgenciaTurismo/
├── Data/            # AgenciaTurismoContext (DbSets, Fluent API e dados iniciais)
├── Migrations/      # Migrations do EF Core
├── Models/          # Cliente, PaisDestino, CidadeDestino, PacoteTuristico, Reserva
├── Services/        # Regras de reserva, logs, delegates, formatação e usuário fixo
├── Pages/
│   ├── PacotesTuristicos/   # CRUD gerado por scaffolding e personalizado
│   └── ...                  # Reservas, clientes, notas, logs, login e calculadoras
├── wwwroot/         # CSS, JS, Bootstrap e pasta files/ das notas
└── Program.cs       # Serviços, EF Core, autenticação e inscrição no evento
```

## Tecnologias

- **ASP.NET Core 8**: Razor Pages
- **Entity Framework Core 8**: SQLite, migrations, Fluent API e split queries
- **Autenticação por cookie**: `[Authorize]`
- **Bootstrap 5** e **jQuery Validation**
- **dotnet-aspnet-codegenerator**: scaffolding do CRUD de pacotes

## Documentação

O arquivo [`neuza_oliveira_DR4_AT.pdf`](neuza_oliveira_DR4_AT.pdf) explica cada funcionalidade com trechos de código e capturas de tela da aplicação em execução.

---

Projeto desenvolvido por **Neuza Giovanna de Oliveira** na disciplina *Desenvolvimento Web com .NET e Bases de Dados* do **Instituto Infnet**.
