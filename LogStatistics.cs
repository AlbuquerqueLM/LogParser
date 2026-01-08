namespace LogParserCLI;

/// <summary>
/// Calcula estatísticas sobre uma coleção de entradas de log.
/// </summary>
public class LogStatistics
{
    public int TotalEntries { get; set; }
    public Dictionary<string, int> EntriesByLevel { get; set; } = new();
    public DateTime? FirstEntry { get; set; }
    public DateTime? LastEntry { get; set; }
    public List<string> MostCommonMessages { get; set; } = new();

    public static LogStatistics Calculate(List<LogEntry> entries)
    {
        var stats = new LogStatistics
        {
            TotalEntries = entries.Count
        };

        if (entries.Count == 0)
            return stats;

        // Estatísticas por nível
        stats.EntriesByLevel = entries
            .GroupBy(e => e.Level)
            .ToDictionary(g => g.Key, g => g.Count());

        // Primeira e última entrada
        var timestamps = entries.Where(e => e.Timestamp != default).Select(e => e.Timestamp).ToList();
        if (timestamps.Any())
        {
            stats.FirstEntry = timestamps.Min();
            stats.LastEntry = timestamps.Max();
        }

        // Mensagens mais comuns (top 5)
        stats.MostCommonMessages = entries
            .GroupBy(e => e.Message)
            .OrderByDescending(g => g.Count())
            .Take(5)
            .Select(g => $"{g.Count()}x: {g.Key}")
            .ToList();

        return stats;
    }

    public void Print()
    {
        Console.WriteLine("\n=== Estatísticas do Log ===\n");
        Console.WriteLine($"Total de entradas: {TotalEntries}");

        if (EntriesByLevel.Any())
        {
            Console.WriteLine("\nEntradas por nível:");
            foreach (var kvp in EntriesByLevel.OrderByDescending(x => x.Value))
            {
                Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
            }
        }

        if (FirstEntry.HasValue && LastEntry.HasValue)
        {
            Console.WriteLine($"\nPrimeira entrada: {FirstEntry:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine($"Última entrada: {LastEntry:yyyy-MM-dd HH:mm:ss}");
            var duration = LastEntry.Value - FirstEntry.Value;
            Console.WriteLine($"Duração: {duration.TotalHours:F2} horas");
        }

        if (MostCommonMessages.Any())
        {
            Console.WriteLine("\nMensagens mais comuns:");
            foreach (var msg in MostCommonMessages)
            {
                Console.WriteLine($"  {msg}");
            }
        }
    }
}

