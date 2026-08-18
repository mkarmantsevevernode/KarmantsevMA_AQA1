using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace KarmantsevMA_AQA1.DTO
{
    internal class CreateUserResponseTest3DTO
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("job")]
        public string Job { get; set; }
        [JsonPropertyName("id")]
        public string Id { get; set; }
        [JsonPropertyName("createdAt")]
        public string CreatedAt { get; set; }
    }
}
