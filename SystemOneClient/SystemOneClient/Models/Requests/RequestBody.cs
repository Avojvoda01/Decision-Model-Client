using System.Text.Json.Serialization;
using SystemOneClient.Models.DTOs;

namespace SystemOneClient.Models.Requests
{
    public class RequestBody
    {
        [JsonPropertyName("model")]
        string? Model { get; set; }
        
        [JsonPropertyName("state")]
        string State { get; set; }

        [JsonPropertyName("questions")]
        Question Questions { get; set; }





    }
}
