namespace LogParserCLI;

/// <summary>
/// Representa uma entrada de log parseada.
/// </summary>
public class LogEntry
{
    public DateTime Timestamp { get; set; }
    public string Level { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string RawLine { get; set; } = string.Empty;
    public int LineNumber { get; set; }

    public override string ToString()
    {
        return RawLine;
    }
}

