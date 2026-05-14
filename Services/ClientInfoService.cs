namespace EquityYouthApp.Services
{
    public class ClientInfoService : IClientInfoService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ClientInfoService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetClientIp()
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null) return "Unknown";

            return context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }

        public string GetUserAgent()
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null) return "Unknown";

            return context.Request.Headers["User-Agent"].FirstOrDefault() ?? "Unknown";
        }
    }
}