# LogParser 


Criei uma ferramenta de linha de comando simples que lê arquivos de log, aplica filtros e gera estatísticas automaticamente. É algo que uso no dia a dia para entender o que está acontecendo nos meus sistemas sem precisar de ferramentas complexas.
A ideia de buscar praticidade em relação a isso surgiu quando me vi trabalhando com sistemas que geram muitos logs, sempre precisei de uma forma rápida de filtrar e analisar informações específicas. Abrir arquivos gigantes no editor e fazer buscas manuais é trabalhoso e demorado. Além disso, extrair estatísticas desses logs sempre foi um processo manual e propenso a erros.




## Então, apresentando suas funções, o LogParser lida com

- **Parsing de arquivos**: Leitura eficiente de arquivos grandes linha por linha
- **Filtros funcionais**: Sistema de filtros composáveis usando delegates e LINQ
- **Agregação de dados**: Cálculo de estatísticas usando operações de agregação
- **CLI moderna**: Interface de linha de comando usando System.CommandLine

## Metodologia
A forma com que o logparser pode ser usado pode ser baseado em:

```bash
# Analisar um arquivo de log
dotnet run -- --file app.log

# Filtrar por nível de log
dotnet run -- --file app.log --level ERROR

# Filtrar por palavra-chave
dotnet run -- --file app.log --contains "database"

# Gerar estatísticas
dotnet run -- --file app.log --stats

# Combinar filtros
dotnet run -- --file app.log --level WARNING --contains "timeout" --stats
```

## Estrutura do projeto - 

- `LogEntry`: Representa uma linha de log parseada
- `LogParser`: Responsável por ler e parsear o arquivo
- `LogFilter`: Sistema de filtros aplicáveis aos logs
- `LogStatistics`: Calcula estatísticas dos logs filtrados
- `Program`: Interface CLI principal


