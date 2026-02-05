namespace ConsoleApp18.Tasks.Task4;

public class FileWriter
{
    public void Write(string text)
    {
        Console.Write(text);
    }

    public void WriteLine(string text)
    {
        Console.WriteLine($"[FILE] >> {text}");
    }
}