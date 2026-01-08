using LogParserCLI;
using Xunit;

namespace LogParserCLI.Tests;

public class LogStatisticsTests
{
    [Fact]
    public void Calculate_ShouldCountEntriesByLevel()
    {
        // Arrange
        var entries = new List<LogEntry>
        {
            new() { Level = "ERROR" },
            new() { Level = "ERROR" },
            new() { Level = "INFO" },
            new() { Level = "WARNING" }
        };

        // Act
        var stats = LogStatistics.Calculate(entries);

        // Assert
        Assert.Equal(4, stats.TotalEntries);
        Assert.Equal(2, stats.EntriesByLevel["ERROR"]);
        Assert.Equal(1, stats.EntriesByLevel["INFO"]);
        Assert.Equal(1, stats.EntriesByLevel["WARNING"]);
    }

    [Fact]
    public void Calculate_WithEmptyList_ShouldReturnEmptyStats()
    {
        // Arrange
        var entries = new List<LogEntry>();

        // Act
        var stats = LogStatistics.Calculate(entries);

        // Assert
        Assert.Equal(0, stats.TotalEntries);
        Assert.Empty(stats.EntriesByLevel);
    }

    [Fact]
    public void Calculate_ShouldIdentifyMostCommonMessages()
    {
        // Arrange
        var entries = new List<LogEntry>
        {
            new() { Message = "Message A" },
            new() { Message = "Message A" },
            new() { Message = "Message A" },
            new() { Message = "Message B" },
            new() { Message = "Message B" },
            new() { Message = "Message C" }
        };

        // Act
        var stats = LogStatistics.Calculate(entries);

        // Assert
        Assert.NotEmpty(stats.MostCommonMessages);
        Assert.Contains("3x: Message A", stats.MostCommonMessages);
    }
}

