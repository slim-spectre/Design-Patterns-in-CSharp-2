namespace ConsoleApp18.Tasks.Task4;

public class FileLoggerInheritedAdapter: FileWriter, ILogger
{
    public void Log(string message)
    {
        WriteLine(message);
    }

    public void Error(string message)
    {
       WriteLine(message + "[ERROR]");
    }
}