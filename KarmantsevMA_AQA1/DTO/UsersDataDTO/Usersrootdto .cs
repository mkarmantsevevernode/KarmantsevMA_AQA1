using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace KarmantsevMA_AQA1.DTO.UsersDataDTO
{
    public record UsersRootDTO
    (
        [property: JsonPropertyName("data")]
        List<UserRecordDTO> Data
    );
}