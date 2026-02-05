namespace ConsoleApp18.Tasks.Task4;

public class FileLoggerAdapter : ILogger
{
    private readonly FileWriter _fileWriter;

    public FileLoggerAdapter(FileWriter fileWriter)
    {
        _fileWriter = fileWriter;
    }

    public void Log(string message)
    {
        _fileWriter.WriteLine(message);
    }

    public void Error(string message)
    {
        _fileWriter.WriteLine(message + "[ERROR]");
    }
}