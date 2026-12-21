namespace com.koyok.democratia.Lib;

// Coffre minimal uniquement pour le Refresh Token (no-op sur Web)
public interface IRefreshTokenVault
{
    Task<string?> GetAsync();
    Task SetAsync(string refreshToken);
    void Clear();
}
