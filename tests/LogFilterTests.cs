using LogParserCLI;
using Xunit;

namespace LogParserCLI.Tests;

public class LogFilterTests
{
    [Fact]
    public void ByLevel_ShouldFilterCorrectly()
    {
        // Arrange
        var entries = new List<LogEntry>
        {
            new() { Level = "ERROR", Message = "Error message" },
            new() { Level = "INFO", Message = "Info message" },
            new() { Level = "ERROR", Message = "Another error" }
        };

        // Act
        var filtered = entries.Where(LogFilter.ByLevel("ERROR")).ToList();

        // Assert
        Assert.Equal(2, filtered.Count);
        Assert.All(filtered, e => Assert.Equal("ERROR", e.Level));
    }

    [Fact]
    public void Contains_ShouldFilterCorrectly()
    {
        // Arrange
        var entries = new List<LogEntry>
        {
            new() { Message = "Database connection failed" },
            new() { Message = "User logged in" },
            new() { Message = "Database query executed" }
        };

        // Act
        var filtered = entries.Where(LogFilter.Contains("Database")).ToList();

        // Assert
        Assert.Equal(2, filtered.Count);
        Assert.All(filtered, e => Assert.Contains("Database", e.Message));
    }

    [Fact]
    public void And_ShouldCombineFilters()
    {
        // Arrange
        var entries = new List<LogEntry>
        {
            new() { Level = "ERROR", Message = "Database error" },
            new() { Level = "ERROR", Message = "Network error" },
            new() { Level = "INFO", Message = "Database query" }
        };

        // Act
        var filter = LogFilter.And(
            LogFilter.ByLevel("ERROR"),
            LogFilter.Contains("Database")
        );
        var filtered = entries.Where(filter).ToList();

        // Assert
        Assert.Single(filtered);
        Assert.Equal("ERROR", filtered[0].Level);
        Assert.Contains("Database", filtered[0].Message);
    }
}

