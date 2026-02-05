namespace ConsoleApp18.Tasks.Task1;

public class Task1
{
    public static void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        IVideoService manager = new CachedVideoService(new RealVideoService());

        Console.WriteLine("Запит відео #10:");
        Console.WriteLine(manager.GetVideo(10));

        Console.WriteLine("\nЗапит відео #10 (повторно):");
        Console.WriteLine(manager.GetVideo(10)); 
        
        IVideoService secureService = new SecureProxy(new RealVideoService(), "wrongPassword");
        Console.WriteLine(secureService.GetVideo(1)); 

    }
}