namespace ConsoleApp18.Tasks.Task1;

public class CachedVideoService : IVideoService
{
    private RealVideoService _realService;
    private Dictionary<int, string> _cache = new();

    public CachedVideoService(RealVideoService realService)
    {
        _realService = realService;
    }

    public string GetVideo(int videoId)
    {
        if(_cache.ContainsKey(videoId)) return _cache[videoId];
        _cache[videoId] = _realService.GetVideo(videoId);
        return _cache[videoId];
    }
}