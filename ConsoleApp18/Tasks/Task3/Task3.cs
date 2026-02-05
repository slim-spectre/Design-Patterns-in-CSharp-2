namespace ConsoleApp18.Tasks.Task3;

public class Task3
{
    public static void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

       
        var root = new Directory("Root");
        var movie = new File("Inception.mkv", 2000);
        
        var docsFolder = new Directory("Documents");
        docsFolder.Add(new File("Resume.pdf", 10));
        docsFolder.Add(new File("Picture.png", 5));

        root.Add(movie);
        root.Add(docsFolder);

        Console.WriteLine($"Загальний розмір Root: {root.GetSize()} MB");
        // Очікується: 2015 MB
        
        root.Print("");
    }
}