namespace ConsoleApp18.Tasks.Task3;

public class Directory : FileSystemComponent
{
    private List<FileSystemComponent> _components = new();

    public Directory(string name) : base(name) { }

    public void Add(FileSystemComponent component)
    {
        _components.Add(component);
    }
    public override int GetSize() => _components.Sum(c => c.GetSize());

    public override void Print(string indent)
    {
        Console.WriteLine($"{indent}{Name}");

        foreach (var component in _components)
        {
            component.Print(indent + "  ");
        }
    }

}