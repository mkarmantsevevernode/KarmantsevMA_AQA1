using System.Text.Json.Serialization;

namespace KarmantsevMA_AQA1.DTO.UsersDataDTO
{
    public record GeoDTO
    (
        [property: JsonPropertyName("lat")]
        double Lat,

        [property: JsonPropertyName("lng")]
        double Lng
    );
}