using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace KarmantsevMA_AQA1.DTO
{
    public  class UserResponseDTO
    {
        [JsonPropertyName("data")]
        public UserDataDTO Data { get; set; }
    }
}
