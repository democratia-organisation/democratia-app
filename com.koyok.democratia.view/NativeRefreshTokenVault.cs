using com.koyok.democratia.Lib;

namespace com.koyok.democratia;

public sealed class NativeRefreshTokenVault : IRefreshTokenVault
{
    private const string Key = "democratia_rt";
    public Task<string?> GetAsync() => SecureStorage.Default.GetAsync(Key);
    public Task SetAsync(string refreshToken) => SecureStorage.Default.SetAsync(Key, refreshToken);
    public void Clear() => SecureStorage.Default.Remove(Key);
}