namespace ConsoleApp18.Tasks.Task3;

public class File : FileSystemComponent
{
    private int _size;

    public File(string name, int size) : base(name)
    {
        _size = size;
    }

    public override int GetSize()
    {
        return _size;
    }
    
    public override void Print(string indent)
    {
        Console.WriteLine($"{indent}{Name} ({_size} MB)");
    }

}