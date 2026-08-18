using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace KarmantsevMA_AQA1.DTO
{
    internal class CreateUserRequestDTO
    {
        public string Name { get; set; }
        public string Job { get; set; }
    }
}
