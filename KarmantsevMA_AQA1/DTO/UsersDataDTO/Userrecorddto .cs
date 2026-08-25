using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace KarmantsevMA_AQA1.DTO.UsersDataDTO
{
    public record UserRecordDTO
    (
        [property: JsonPropertyName("id")]
        int Id,

        [property: JsonPropertyName("username")]
        string Username,

        [property: JsonPropertyName("profile")]
        ProfileDTO Profile,

        [property: JsonPropertyName("roles")]
        List<string> Roles
    );
}