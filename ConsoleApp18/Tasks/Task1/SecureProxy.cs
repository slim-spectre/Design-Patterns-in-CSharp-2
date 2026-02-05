namespace ConsoleApp18.Tasks.Task1;

public class SecureProxy : IVideoService
{
    private RealVideoService _realService;
    private const string password = "veryEasyToHack";
    private readonly string _userPassword;

    public SecureProxy(RealVideoService realVideoService,string  userPassword)
    {
        _realService = realVideoService;
        _userPassword = userPassword;
    }

    public string GetVideo(int videoId)
    {
        if(_userPassword ==  password) _realService.GetVideo(videoId);
        return "Access Denied";
    }
    
}