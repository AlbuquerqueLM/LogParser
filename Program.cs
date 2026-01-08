using System.CommandLine;
using LogParserCLI;

var fileOption = new Option<FileInfo>(
    aliases: new[] { "--file", "-f" },
    description: "Caminho para o arquivo de log a ser analisado")
{
    IsRequired = true
};

var levelOption = new Option<string?>(
    aliases: new[] { "--level", "-l" },
    description: "Filtrar por nível de log (ERROR, WARNING, INFO, DEBUG, etc.)");

var containsOption = new Option<string?>(
    aliases: new[] { "--contains", "-c" },
    description: "Filtrar entradas que contêm a palavra-chave especificada");

var statsOption = new Option<bool>(
    aliases: new[] { "--stats", "-s" },
    description: "Exibir estatísticas do log");

var rootCommand = new RootCommand("Ferramenta CLI para análise de arquivos de log")
{
    fileOption,
    levelOption,
    containsOption,
    statsOption
};

rootCommand.SetHandler((file, level, contains, stats) =>
{
    try
    {
        var parser = new LogParser();
        var entries = parser.ParseFile(file.FullName);

        // Aplicar filtros
        var filteredEntries = entries.AsEnumerable();

        if (!string.IsNullOrEmpty(level))
        {
            filteredEntries = filteredEntries.Where(LogFilter.ByLevel(level));
        }

        if (!string.IsNullOrEmpty(contains))
        {
            filteredEntries = filteredEntries.Where(LogFilter.Contains(contains));
        }

        var finalEntries = filteredEntries.ToList();

        // Exibir resultados
        if (stats)
        {
            var statistics = LogStatistics.Calculate(finalEntries);
            statistics.Print();
        }
        else
        {
            Console.WriteLine($"\nEncontradas {finalEntries.Count} entradas:\n");
            foreach (var entry in finalEntries)
            {
                Console.WriteLine(entry.RawLine);
            }
        }

        Console.WriteLine($"\nTotal: {finalEntries.Count} de {entries.Count} entradas");
    }
    catch (FileNotFoundException ex)
    {
        Console.WriteLine($"Erro: {ex.Message}");
        Environment.Exit(1);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro ao processar arquivo: {ex.Message}");
        Environment.Exit(1);
    }
}, fileOption, levelOption, containsOption, statsOption);

await rootCommand.InvokeAsync(args);

