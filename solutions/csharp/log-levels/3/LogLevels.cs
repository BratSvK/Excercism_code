using System;
using static System.String;

static class LogLine
{
    private const char LogSeparator = ':';
    private const int LogLevelIndex = 0;
    private const int LogInfoIndex = 1;
    public static string Message(string logLine) => SeparateLogLine(logLine).Item2;

    public static string LogLevel(string logLine) => SeparateLogLine(logLine).Item1;

    public static string Reformat(string logLine)
    {
        var (error, message) = SeparateLogLine(logLine);
        
        return $"{message} ({error})";
    }

    private static (string, string) SeparateLogLine(string log)
    {
        string logLevel = log.Split(LogSeparator)[LogLevelIndex].TrimStart('[').TrimEnd(']').ToLowerInvariant();

        return (logLevel, log.Split(LogSeparator)[LogInfoIndex].Trim());
    }
}
