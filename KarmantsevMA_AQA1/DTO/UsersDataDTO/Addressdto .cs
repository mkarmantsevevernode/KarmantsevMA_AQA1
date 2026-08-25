using System.Text.Json.Serialization;

namespace KarmantsevMA_AQA1.DTO.UsersDataDTO
{
    public record AddressDTO
    (
        [property: JsonPropertyName("street")]
        string Street,

        [property: JsonPropertyName("city")]
        string City,

        [property: JsonPropertyName("geo")]
        GeoDTO Geo
    );
}