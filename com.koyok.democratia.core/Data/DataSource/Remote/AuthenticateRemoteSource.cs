using System.Text.Json.Serialization;

namespace com.koyok.democratia.Data.DataSource.Remote;

public sealed record RefreshRequest(
    [property: JsonPropertyName("refreshToken")] string RefreshToken);

public sealed record AuthResponse(
    [property: JsonPropertyName("accessToken")] string AccessToken,
    [property: JsonPropertyName("refreshToken")] string? RefreshToken,
    [property: JsonPropertyName("internaute")] InternauteRemoteSource? Internaute);
public sealed record LoginRequest(
            [property: JsonPropertyName("email")] string Email,
            [property: JsonPropertyName("password")] string Password);

[JsonSerializable(typeof(LoginRequest))]
[JsonSerializable(typeof(RefreshRequest))]
[JsonSerializable(typeof(AuthResponse))]
public partial class AuthJsonContext : JsonSerializerContext;