namespace ConsoleApp18.Tasks.Task1;

public class RealVideoService : IVideoService
{
    public string GetVideo(int videoId)
    {
        Console.WriteLine($"[RealService] Завантаження відео {videoId} з сервера...");
        Thread.Sleep(2000); 
        return $"Video Content #{videoId}";
    }
}