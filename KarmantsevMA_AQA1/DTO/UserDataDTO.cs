using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace KarmantsevMA_AQA1.DTO
{
    public class UserDataDTO
    {
        [JsonPropertyName("id")]
        public int ID { get; set; }
        [JsonPropertyName("email")]
        public int Email { get; set; }
        [JsonPropertyName("first_name")]
        public int FirstName { get; set; }
        [JsonPropertyName("last_name")]
        public int lastName { get; set; }

    }
}
