using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace SystemOneClient.Models.Requests
{
    internal class RequestHeader
    {


        internal void Add(HttpClient client, string headerKey, string headerValue)
        {
            client.DefaultRequestHeaders.Add(headerKey, headerValue);
        }
        
    }
}
