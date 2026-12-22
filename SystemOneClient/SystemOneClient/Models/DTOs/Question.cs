using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using SystemOneClient.Enums;

namespace SystemOneClient.Models.DTOs
{
    public class Question
    {
        [JsonPropertyName("type")]
        string Type { get; set; }


        [JsonPropertyName("instructions")]
        string Instructions { get; set; }


        [JsonPropertyName("criteria")]
        public Dictionary<string, string> Criteria; 

    }
}
