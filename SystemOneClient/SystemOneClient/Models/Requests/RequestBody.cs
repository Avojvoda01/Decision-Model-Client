using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SystemOneClient.Models.Requests
{
    internal class RequestBody
    {
        [JsonPropertyName("model")]
        string? Model { get; set; }
        
        [JsonPropertyName("state")]
        string State { get; set; }





    }
}
