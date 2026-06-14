using System;

public static class LogAnalysis 
{
    // TODO: define the 'SubstringAfter()' extension method on the `string` type
    public static string SubstringAfter(this string str, string delimiter)
    {
        int splitAfter = str.IndexOf(delimiter) + delimiter.Length;
        return str.Substring(splitAfter);
    }

    // TODO: define the 'SubstringBetween()' extension method on the `string` type
    public static string SubstringBetween(this string str, string startsWith, string 
                                          endsWith)
    {
        int splitAfter = str.IndexOf(startsWith) + startsWith.Length;
        int splitBefore = str.LastIndexOf(endsWith);
        return str.Substring(splitAfter, splitBefore - splitAfter);
    }
    
    // TODO: define the 'Message()' extension method on the `string` type
    public static string Message(this string str)
    {
        return str.SubstringAfter(": ");
    }

    // TODO: define the 'LogLevel()' extension method on the `string` type
    public static string LogLevel(this string str)
    {
        return str.SubstringBetween("[", "]");
    }
}