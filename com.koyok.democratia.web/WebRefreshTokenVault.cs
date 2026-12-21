using com.koyok.democratia.Lib;

namespace com.koyok.democratia.web
{
    // Le navigateur gère le cookie HttpOnly tout seul : rien à stocker en C#
    public sealed class WebRefreshTokenVault : IRefreshTokenVault
    {
        public Task<string?> GetAsync() => Task.FromResult<string?>(null);
        public Task SetAsync(string refreshToken) => Task.CompletedTask;
        public void Clear() { }
    }
}
