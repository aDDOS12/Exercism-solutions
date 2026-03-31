public static class LogAnalysis 
{
    // TODO: define the 'SubstringAfter()' extension method on the `string` type

    public static string SubstringAfter(this string logLine, string split)
    {
        return logLine.Split(split)[1];
    }

    // TODO: define the 'SubstringBetween()' extension method on the `string` type

    public static string SubstringBetween(this string logLine, string split1, string split2)
    {
        return logLine.Split(split1)[1].Split(split2)[0];
    }
    
    // TODO: define the 'Message()' extension method on the `string` type

    public static string Message(this string logLine)
    {
        return logLine.SubstringAfter(": ");
    }

    // TODO: define the 'LogLevel()' extension method on the `string` type

    public static string LogLevel(this string logLine)
    {
        return logLine.SubstringBetween("[", "]");
    }
}