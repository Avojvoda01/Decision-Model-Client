using SystemOneClient.Interfaces;
using SystemOneClient.Models.Requests;
using SystemOneClient.Models.Responses;
using SystemOneClient.Exceptions;
using SystemOneClient.Models.DTOs;

namespace SystemOneClient
{
    public class Client : IClient, IDisposable
    {
        private HttpClient _client;
        private string _endpoint;
        private bool _ownsClient;
        private string _apiKey;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="endpoint">Endpoint URI for Model access</param>
        /// <param name="apiKey">Api Key for endpoint access</param>
        /// <param name="client">Http Client is an Optional parameter, defined by null. If the HttpClient is passed in the constructor, the Class doesn't own the HttpClient.</param>
        public Client(string endpoint,string apiKey, HttpClient client = null)
        {
            _endpoint = endpoint;
            _apiKey = apiKey;
            if (client != null)
            {
                _ownsClient = false;
                _client = client;
            }
            else
            {
                _ownsClient = true;
                _client = new HttpClient();
            }
        }

        public async Task<ResponseDto> SendRequestAsync(Request request) {
            try
            {
                var header = request.Header;
                var body = request.Body;

                var requestMessage = new HttpRequestMessage(HttpMethod.Post, _endpoint);
                

                foreach (var headerLine in header.Headers)
                {
                    requestMessage.Headers.Add(headerLine.Key, headerLine.Value);
                }

                var response = await _client.SendAsync(requestMessage);
            }
            catch (HeaderKeyNotNullException)
            {
                throw new HeaderKeyNotNullException("Header Key cannot be null");
            }

            throw new NotImplementedException();
        }

        public void AddDefaultHeader(string key, string value)
        {
            if(key == null)
            {
                throw new HeaderKeyNotNullException("Header Key cannot be null");
            }

            if(value == null)
            {
                throw new HeaderValueNotNullException("Header Value cannot be null");
            }
            _client.DefaultRequestHeaders.Add(key, value);
        }

        //public void AddHeader(Dictionary<string, string> headers)
        //{
        //    throw new NotImplementedException();
        //}

        public void Dispose()
        {
            if (_ownsClient) { _client.Dispose(); }
        }
    }
}
