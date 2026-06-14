using System;

static class LogLine
{
    public static string Message(string logLine)
    {
        //throw new NotImplementedException("Please implement the (static) LogLine.Message() method");
        int startsWith = logLine.IndexOf(":");
        string result = logLine.Substring(startsWith + 1);
        return result.Trim();
    }

    public static string LogLevel(string logLine)
    {
        //throw new NotImplementedException("Please implement the (static) LogLine.LogLevel() method");
        int startsWith = logLine.IndexOf("[");
        int endsWith = logLine.IndexOf("]");
        string result = logLine.Substring(startsWith + 1, endsWith - 1);
        return result.ToLower();
    }

    public static string Reformat(string logLine)
    {
        //throw new NotImplementedException("Please implement the (static) LogLine.Reformat() method");
        string resultOne = LogLine.Message(logLine);
        string resultTwo = LogLine.LogLevel(logLine);
        string result = $"{resultOne} ({resultTwo})";
        return result;
    }
}
