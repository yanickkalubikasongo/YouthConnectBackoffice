namespace EquityYouthApp.Services
{
    public interface IClientInfoService
    {
        string GetClientIp();
        string GetUserAgent();
    }
}