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
