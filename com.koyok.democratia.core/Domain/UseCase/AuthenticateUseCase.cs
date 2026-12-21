
using com.koyok.democratia.Data.DataSource.Remote;
using com.koyok.democratia.Data.Mapper.RemoteToDomain;
using com.koyok.democratia.Domain.Exception;
using com.koyok.democratia.Domain.Models;
using com.koyok.democratia.Lib;
using System.Net;
using System.Text.Json;

namespace com.koyok.democratia.Domain.UseCase
{
    public sealed class AuthenticateUseCase(IHttpClientFactory httpClientFactory, IRefreshTokenVault refreshTokenVault, IRemoteToDomain mapper)
    {
        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
        private readonly IRefreshTokenVault _refreshTokenVault = refreshTokenVault;
        private readonly SemaphoreSlim _refreshLock = new(1, 1);

        public string? AccessToken { get; private set; }
        public Internaute? CurrentInternaute { get; private set; }
        public bool Isuserenticated => !string.IsNullOrEmpty(AccessToken);

        public async Task<Internaute?> Authenticate(
            string adresseMail,
            string motDePasse,
            CancellationToken ct = default)
        {
            using var request = CreateRequest(HttpMethod.Post, "users/login");
            request.Content = JsonContent.Create(new LoginRequest(adresseMail, motDePasse), AuthJsonContext.Default.LoginRequest);

            var client = CreateBrutClient();
            using var response = await client.SendAsync(request, ct);
            //using var response = await client.PostAsJsonAsync("users/login", new LoginRequest(adresseMail, motDePasse), AuthJsonContext.Default.LoginRequest, ct);

            if (response.StatusCode == HttpStatusCode.TooManyRequests)
            {
                int retrySeconds = (int)(response.Headers.RetryAfter?.Delta?.TotalSeconds ?? 60);
                throw new TooManyRequestException(retrySeconds);
            }

            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.BadRequest)
                throw new CredentialException();

            if (!response.IsSuccessStatusCode)
                throw new ConnexionErrorException();

            var user = await response.Content.ReadFromJsonAsync<AuthResponse>(AuthJsonContext.Default.AuthResponse, ct)
                ?? throw new ConnexionErrorException();

            await ApplySessionAsync(user);
            return CurrentInternaute;
        }

        public async Task<bool> TryRestoreSessionAsync(CancellationToken ct = default)
        {
            await _refreshLock.WaitAsync(ct);
            try
            {
                using var request = CreateRequest(HttpMethod.Post, "users/refresh");
                string storedRefresh = "";

                if (!OperatingSystem.IsBrowser())
                {
                    storedRefresh = (await _refreshTokenVault.GetAsync())!;
                    if (string.IsNullOrEmpty(storedRefresh))
                    {
                        ClearLocalState();
                        return false;
                    }

                    request.Content = JsonContent.Create(new RefreshRequest(storedRefresh), AuthJsonContext.Default.RefreshRequest);
                }
                // Sur Web : aucun corps à envoyer, le navigateur joint automatiquement le cookie HttpOnly

                var client = CreateBrutClient();
                using var response = await client.SendAsync(request, ct);
                //using var response = await client.PostAsJsonAsync("users/login", new RefreshRequest(storedRefresh), AuthJsonContext.Default.RefreshRequest, ct);

                if (!response.IsSuccessStatusCode)
                {
                    ClearLocalState();
                    _refreshTokenVault.Clear();
                    return false;
                }

                var user = await response.Content.ReadFromJsonAsync<AuthResponse>(ct);
                if (user is null || string.IsNullOrEmpty(user.AccessToken))
                {
                    ClearLocalState();
                    return false;
                }

                await ApplySessionAsync(user);
                return true;
            }
            catch
            {
                ClearLocalState();
                return false;
            }
            finally
            {
                _refreshLock.Release();
            }
        }

        public async Task LogoutAsync(CancellationToken ct = default)
        {
            try
            {
                using var request = CreateRequest(HttpMethod.Post, "users/logout");

                if (!OperatingSystem.IsBrowser())
                {
                    string? storedRefresh = await _refreshTokenVault.GetAsync();
                    if (!string.IsNullOrEmpty(storedRefresh))
                        request.Content = JsonContent.Create(new RefreshRequest(storedRefresh), AuthJsonContext.Default.RefreshRequest);
                }

                var client = CreateBrutClient();
                using var _ = await client.SendAsync(request, ct);
            }
            catch
            {
                // On nettoie toujours l'état local même si le serveur est injoignable
            }
            finally
            {
                ClearLocalState();
                _refreshTokenVault.Clear();
            }
        }

        private async Task ApplySessionAsync(AuthResponse user)
        {
            AccessToken = user.AccessToken;
            CurrentInternaute = (Internaute)mapper.Mapping(JsonSerializer.Serialize(user.Internaute!, RemoteSourceJsonContext.Default.InternauteRemoteSource));

            // Sur natif uniquement : stocke le nouveau refresh token (rotation)
            if (!OperatingSystem.IsBrowser() && !string.IsNullOrEmpty(user.RefreshToken))
            {
                await _refreshTokenVault.SetAsync(user.RefreshToken);
            }
        }

        private void ClearLocalState()
        {
            AccessToken = null;
            CurrentInternaute = null;
        }

        private HttpClient CreateBrutClient()
        {
            var client = _httpClientFactory.CreateClient("ClientBrut");
#if DEBUG
            client.Timeout = TimeSpan.FromMinutes(5);
#else
            client.Timeout = TimeSpan.FromSeconds(10);
#endif
            return client;
        }

        private static HttpRequestMessage CreateRequest(HttpMethod method, string relativeUrl)
        {
            var request = new HttpRequestMessage(method, relativeUrl);

            if (OperatingSystem.IsBrowser())
            {
                request.Options.Set(
                    new HttpRequestOptionsKey<IDictionary<string, object>>("WebAssemblyFetchOptions"),
                    new Dictionary<string, object> { ["credentials"] = "include" });
            }
            else
            {
                request.Headers.Add("X-Client-Platform", "native");
            }

            return request;
        }

    }
}