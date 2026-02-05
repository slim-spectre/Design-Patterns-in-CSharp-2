namespace ConsoleApp18.Tasks.Task3;

public abstract class FileSystemComponent
{
    public string Name { get; protected set; }
    public FileSystemComponent(string name) => Name = name;

    public abstract int GetSize(); 
    public abstract void Print(string indent);

}