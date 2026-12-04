using AgriConnect.Web.Authorization;
using Microsoft.AspNetCore.Http;

namespace AgriConnect.Web.Http
{
    public sealed class AuthCookieForwardingHandler(IHttpContextAccessor httpContextAccessor) : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var authCookie = httpContextAccessor.HttpContext?.Request.Cookies[AuthCookieDefaults.Name];
            if (!string.IsNullOrEmpty(authCookie))
            {
                if (request.RequestUri?.Scheme != Uri.UriSchemeHttps)
                {
                    throw new InvalidOperationException("The authenticated API client requires an HTTPS base address.");
                }

                request.Headers.TryAddWithoutValidation("Cookie", $"{AuthCookieDefaults.Name}={authCookie}");
            }

            return base.SendAsync(request, cancellationToken);
        }
    }
}
