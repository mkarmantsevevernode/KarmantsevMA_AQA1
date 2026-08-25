using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;


namespace KarmantsevMA_AQA1.DTO.FirstTestDTO
{
     public class UserResponseDTO
    {
        [JsonPropertyName("data")]
        public UserDataDTO Data { get; set; }
    }
}
