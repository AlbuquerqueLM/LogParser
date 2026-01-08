namespace LogParserCLI;

/// <summary>
/// Responsável por parsear arquivos de log em entradas estruturadas.
/// </summary>
public class LogParser
{
    /// <summary>
    /// Parseia um arquivo de log e retorna uma lista de entradas.
    /// Suporta formatos comuns: [timestamp] LEVEL message
    /// </summary>
    public List<LogEntry> ParseFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Arquivo não encontrado: {filePath}");
        }

        var entries = new List<LogEntry>();
        var lines = File.ReadAllLines(filePath);

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var entry = ParseLine(line, i + 1);
            if (entry != null)
            {
                entries.Add(entry);
            }
        }

        return entries;
    }

    /// <summary>
    /// Parseia uma linha de log individual.
    /// </summary>
    private LogEntry? ParseLine(string line, int lineNumber)
    {
        try
        {
            // Formato esperado: [2024-01-15 10:30:45] INFO Mensagem do log
            // Ou: 2024-01-15 10:30:45 [INFO] Mensagem do log
            // Ou: INFO: Mensagem do log (sem timestamp)

            var entry = new LogEntry
            {
                RawLine = line,
                LineNumber = lineNumber,
                Timestamp = DateTime.Now, // Default caso não encontre
                Level = "UNKNOWN",
                Message = line
            };

            // Tenta parsear formato [timestamp] LEVEL message
            if (TryParseBracketFormat(line, entry))
                return entry;

            // Tenta parsear formato timestamp [LEVEL] message
            if (TryParseTimestampFirstFormat(line, entry))
                return entry;

            // Tenta parsear formato LEVEL: message
            if (TryParseLevelFirstFormat(line, entry))
                return entry;

            // Se não conseguir parsear, retorna a linha completa como mensagem
            return entry;
        }
        catch
        {
            return null;
        }
    }

    private bool TryParseBracketFormat(string line, LogEntry entry)
    {
        // Formato: [2024-01-15 10:30:45] INFO Mensagem
        var match = System.Text.RegularExpressions.Regex.Match(
            line,
            @"\[(\d{4}-\d{2}-\d{2}\s+\d{2}:\d{2}:\d{2})\]\s+(\w+)\s+(.*)"
        );

        if (match.Success)
        {
            if (DateTime.TryParse(match.Groups[1].Value, out var timestamp))
            {
                entry.Timestamp = timestamp;
                entry.Level = match.Groups[2].Value;
                entry.Message = match.Groups[3].Value;
                return true;
            }
        }

        return false;
    }

    private bool TryParseTimestampFirstFormat(string line, LogEntry entry)
    {
        // Formato: 2024-01-15 10:30:45 [INFO] Mensagem
        var match = System.Text.RegularExpressions.Regex.Match(
            line,
            @"(\d{4}-\d{2}-\d{2}\s+\d{2}:\d{2}:\d{2})\s+\[(\w+)\]\s+(.*)"
        );

        if (match.Success)
        {
            if (DateTime.TryParse(match.Groups[1].Value, out var timestamp))
            {
                entry.Timestamp = timestamp;
                entry.Level = match.Groups[2].Value;
                entry.Message = match.Groups[3].Value;
                return true;
            }
        }

        return false;
    }

    private bool TryParseLevelFirstFormat(string line, LogEntry entry)
    {
        // Formato: INFO: Mensagem ou ERROR Mensagem
        var match = System.Text.RegularExpressions.Regex.Match(
            line,
            @"^(ERROR|WARNING|WARN|INFO|DEBUG|TRACE)[:\s]+(.*)$",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase
        );

        if (match.Success)
        {
            entry.Level = match.Groups[1].Value.ToUpper();
            entry.Message = match.Groups[2].Value;
            return true;
        }

        return false;
    }
}

