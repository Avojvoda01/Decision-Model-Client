using SystemOneClient.Exceptions;

namespace SystemOneClient.Models.Requests
{
    public class RequestHeader
    {

        public Dictionary<string, string> Headers = new Dictionary<string, string>();

        public void Add(string headerKey, string headerValue)
        {
            if(headerKey == null)
            {
                throw new HeaderKeyNotNullException("Header Key cannot be null"); 
            }

            if(headerValue == null)
            {
                throw new HeaderValueNotNullException("Header Value cannot be null");
            }

            Headers.Add(headerKey, headerValue);
        }

        public void Add(Dictionary<string, string> headers)
        {
            Headers = headers;
        }

    }
}
