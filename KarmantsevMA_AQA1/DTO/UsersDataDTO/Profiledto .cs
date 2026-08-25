using System.Collections.Generic;
using System.Text.Json.Serialization;
using KarmantsevMA_AQA1.OrderDataDTO;

namespace KarmantsevMA_AQA1.DTO.UsersDataDTO
{
    public record ProfileDTO
    (
        [property: JsonPropertyName("fullName")]
        string FullName,

        [property: JsonPropertyName("age")]
        int Age,

        [property: JsonPropertyName("address")]
        AddressDTO Address,

        [property: JsonPropertyName("tags")]
        List<string> Tags
    );
}