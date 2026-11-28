using System;
using System.Text.RegularExpressions;

public static class LogAnalysis 
{
    public static string SubstringAfter(this string logLine, string separator)
        => logLine.Split(separator)[1];
    
    // public static string SubstringBetween(this string logLine, params string[] separator)
    //     => new Regex(@"\[([a-zA-z]+[^]:])").Match(logLine).Groups[1].Value;

    public static string SubstringBetween(this string logLine, params string[] separators)
    {
        if (logLine is null)
        {
            throw new Exception("Log file is empty");
        }
        
        int startIndex = logLine.IndexOf(separators[0], StringComparison.Ordinal) + separators[0].Length;
        int lastIndex = logLine.IndexOf(separators[1], StringComparison.Ordinal);
        string text = logLine.Substring(startIndex , lastIndex - startIndex);
        
        return text;
    }

    // TODO: define the 'Message()' extension method on the `string` type
    public static string Message(this string logLine)
        => logLine.SubstringAfter(": ");

    // TODO: define the 'LogLevel()' extension method on the `string` type
    public static string LogLevel(this string logLine)
        => logLine.SubstringBetween("[", "]");
}