using System.Text.Json.Serialization;

namespace com.koyok.democratia.Data.DataSource.Remote
{
    public interface IRemoteSource
    {

    }
    public sealed record Response(
            [property: JsonPropertyName("sucess")] bool Sucess,
            [property: JsonPropertyName("message")] string Message,
            [property: JsonPropertyName("data")] List<IRemoteSource> Data,
            [property: JsonPropertyName("code")] int Code);



    [JsonSerializable(typeof(InternauteRemoteSource))]
    [JsonSerializable(typeof(CommentaireRemoteSource))]
    [JsonSerializable(typeof(PropositionRemoteSource))]
    [JsonSerializable(typeof(GroupeRemoteSource))]
    [JsonSerializable(typeof(ThematiqueRemoteSource))]
    [JsonSerializable(typeof(DeviceInstallationRemoteSource))]
    [JsonSerializable(typeof(Response))]
    public partial class RemoteSourceJsonContext : JsonSerializerContext;


}
