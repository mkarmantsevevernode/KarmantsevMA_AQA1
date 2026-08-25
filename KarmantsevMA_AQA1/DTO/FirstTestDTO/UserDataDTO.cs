using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace KarmantsevMA_AQA1.DTO.FirstTestDTO
{
    public class UserDataDTO
    {
        [JsonPropertyName("id")]
        public int ID { get; set; }

        [JsonPropertyName("email")]

        public string Email { get; set; }
        [JsonPropertyName("first_name")]

        public string FirstName { get; set; }
        [JsonPropertyName("last_name")]

        public string LastName { get; set; }
    }
}
