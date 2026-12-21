using com.koyok.democratia.Domain.Exception;
using com.koyok.democratia.Domain.UseCase;
using com.koyok.democratia.Extension;
using System.Net;
using System.Net.Http.Headers;

namespace com.koyok.democratia.Lib
{
    public class AuthentificationHandler(AuthenticateUseCase authSession) : DelegatingHandler
    {
        private readonly AuthenticateUseCase _authSession = authSession;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            HttpResponseMessage response = await base.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
                return response;

            if (response.StatusCode == HttpStatusCode.TooManyRequests)
            {
                int retrySeconds = (int)(response.Headers.RetryAfter?.Delta?.TotalSeconds ?? 60);
                response.Dispose();
                throw new TooManyRequestException(retrySeconds);
            }

            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.PreconditionFailed)
            {
                // Tente un rafraîchissement (protégé par SemaphoreSlim dans IAuthSessionService)
                bool refreshed = await _authSession.TryRestoreSessionAsync(cancellationToken);
                if (!refreshed || string.IsNullOrEmpty(_authSession.AccessToken))
                {
                    response.Dispose();
                    throw new ConnexionErrorException();
                }

                // Clone la requête initiale et met à jour le Bearer avec le nouvel Access Token
                HttpRequestMessage clone = await request.CloneRequest();
                clone.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _authSession.AccessToken);

                if (OperatingSystem.IsBrowser())
                {
                    clone.Options.Set(
                        new HttpRequestOptionsKey<IDictionary<string, object>>("WebAssemblyFetchOptions"),
                        new Dictionary<string, object> { ["credentials"] = "include" });
                }

                response.Dispose();
                HttpResponseMessage retryResponse = await base.SendAsync(clone, cancellationToken);

                if (!retryResponse.IsSuccessStatusCode)
                {
                    retryResponse.Dispose();
                    throw new ConnexionErrorException();
                }

                return retryResponse;
            }

            response.Dispose();
            throw new ConnexionErrorException();
        }
    }

    public class DebutRequete(AuthenticateUseCase authSession) : DelegatingHandler
    {
        private readonly AuthenticateUseCase _authSession = authSession;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            request.Headers.Accept.Clear();
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Indispensable sur WebAssembly pour les cookies HttpOnly (CORS + credentials)
            if (OperatingSystem.IsBrowser())
            {
                request.Options.Set(
                    new HttpRequestOptionsKey<IDictionary<string, object>>("WebAssemblyFetchOptions"),
                    new Dictionary<string, object> { ["credentials"] = "include" });
                request.Headers.Add("X-Client-Platform", "web");
            }
            else
            {
                request.Headers.Remove("X-Client-Platform");
                request.Headers.Add("X-Client-Platform", "native");
            }

            if (!string.IsNullOrEmpty(_authSession.AccessToken))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _authSession.AccessToken);
            }

            return base.SendAsync(request, cancellationToken);
        }
    }

    public class FinRequete : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            HttpResponseMessage response = await base.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
                return response;

#if DEBUG
            string content = await response.Content.ReadAsStringAsync(cancellationToken);
            System.Diagnostics.Debug.WriteLine($"[HTTP {(int)response.StatusCode}] {content}");
#endif

            // Laisse remonter 401, 412 et 429 pour qu'AuthentificationHandler les traite
            if (response.StatusCode is HttpStatusCode.Unauthorized
                or HttpStatusCode.TooManyRequests
                or HttpStatusCode.PreconditionFailed)
            {
                return response;
            }

            response.Dispose();
            throw new ConnexionErrorException();
        }
    }
}