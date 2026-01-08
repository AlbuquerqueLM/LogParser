namespace LogParserCLI;

/// <summary>
/// Sistema de filtros para aplicar em entradas de log.
/// </summary>
public static class LogFilter
{
    /// <summary>
    /// Filtra por nível de log específico.
    /// </summary>
    public static Func<LogEntry, bool> ByLevel(string level)
    {
        return entry => entry.Level.Equals(level, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Filtra entradas que contêm uma palavra-chave na mensagem.
    /// </summary>
    public static Func<LogEntry, bool> Contains(string keyword)
    {
        return entry => entry.Message.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                       entry.RawLine.Contains(keyword, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Filtra entradas dentro de um intervalo de tempo.
    /// </summary>
    public static Func<LogEntry, bool> ByDateRange(DateTime start, DateTime end)
    {
        return entry => entry.Timestamp >= start && entry.Timestamp <= end;
    }

    /// <summary>
    /// Combina múltiplos filtros com operador AND.
    /// </summary>
    public static Func<LogEntry, bool> And(params Func<LogEntry, bool>[] filters)
    {
        return entry => filters.All(filter => filter(entry));
    }

    /// <summary>
    /// Combina múltiplos filtros com operador OR.
    /// </summary>
    public static Func<LogEntry, bool> Or(params Func<LogEntry, bool>[] filters)
    {
        return entry => filters.Any(filter => filter(entry));
    }
}

