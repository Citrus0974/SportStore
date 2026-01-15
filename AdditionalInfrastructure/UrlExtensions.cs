using System.Runtime.CompilerServices;

namespace SportStore.AdditionalInfrastructure
{
    public static class UrlExtensions
    {
        public static string PathAndQuery(this HttpRequest request)
        {
            return request.QueryString.HasValue ? $"{request.Path}{request.QueryString.ToString}" : request.Path.ToString();
        }
    }
}
