# DR4 AT - Sistema de Agência de Turismo

Aplicação ASP.NET Core 8 com Razor Pages, C# e Entity Framework Core (SQLite),
desenvolvida no VS Code.

- `AgenciaTurismo/` - código da aplicação
- `neuza_oliveira_DR4_AT.pdf` - documento da entrega

## Como executar

```bash
cd AgenciaTurismo
dotnet run --urls http://localhost:5080
```

Acesse http://localhost:5080. O banco `agenciaturismo.db` é criado pela migration
na primeira execução. Login das páginas protegidas: `admin` / `turismo123`.
