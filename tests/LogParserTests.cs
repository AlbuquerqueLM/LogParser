using LogParserCLI;
using Xunit;

namespace LogParserCLI.Tests;

public class LogParserTests
{
    [Fact]
    public void ParseLine_WithBracketFormat_ShouldParseCorrectly()
    {
        // Arrange
        var parser = new LogParser();
        var line = "[2024-01-15 10:30:45] INFO Application started";

        // Act
        var entries = parser.ParseFile(CreateTempLogFile(line));

        // Assert
        Assert.Single(entries);
        Assert.Equal("INFO", entries[0].Level);
        Assert.Contains("Application started", entries[0].Message);
    }

    [Fact]
    public void ParseLine_WithTimestampFirstFormat_ShouldParseCorrectly()
    {
        // Arrange
        var parser = new LogParser();
        var line = "2024-01-15 10:30:45 [ERROR] Database connection failed";

        // Act
        var entries = parser.ParseFile(CreateTempLogFile(line));

        // Assert
        Assert.Single(entries);
        Assert.Equal("ERROR", entries[0].Level);
        Assert.Contains("Database connection failed", entries[0].Message);
    }

    [Fact]
    public void ParseLine_WithLevelFirstFormat_ShouldParseCorrectly()
    {
        // Arrange
        var parser = new LogParser();
        var line = "WARNING: Low memory detected";

        // Act
        var entries = parser.ParseFile(CreateTempLogFile(line));

        // Assert
        Assert.Single(entries);
        Assert.Equal("WARNING", entries[0].Level);
        Assert.Contains("Low memory detected", entries[0].Message);
    }

    [Fact]
    public void ParseFile_WithMultipleLines_ShouldParseAll()
    {
        // Arrange
        var parser = new LogParser();
        var content = @"[2024-01-15 10:30:45] INFO First message
[2024-01-15 10:31:00] ERROR Second message
[2024-01-15 10:32:00] WARNING Third message";

        // Act
        var entries = parser.ParseFile(CreateTempLogFile(content));

        // Assert
        Assert.Equal(3, entries.Count);
    }

    [Fact]
    public void ParseFile_WithEmptyFile_ShouldReturnEmptyList()
    {
        // Arrange
        var parser = new LogParser();

        // Act
        var entries = parser.ParseFile(CreateTempLogFile(""));

        // Assert
        Assert.Empty(entries);
    }

    private string CreateTempLogFile(string content)
    {
        var tempFile = Path.GetTempFileName();
        File.WriteAllText(tempFile, content);
        return tempFile;
    }
}

