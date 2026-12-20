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

        internal RequestBody Body = new RequestBody();
        internal RequestHeader Header = new RequestHeader();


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

        public async Task<ResponseDto> SendRequestAsync(RequestDto request) {
            try
            {
                Header = request.header;
            }
            catch (HeaderKeyNotNullException)
            {
                throw new HeaderKeyNotNullException("Header Key cannot be null");
            }

            throw new NotImplementedException();
        }

        //public void AddHeader(string key, string value)
        //{
        //    throw new NotImplementedException();
        //}

        //public void AddHeader(Dictionary<string, string> headers)
        //{
        //    throw new NotImplementedException();
        //}

        public void Dispose()
        {
            if (_ownsClient) { _client.Dispose(); }
        }
    }

    public class RequestBody
    {
        private string? Model { get; set; }
        private string State { get; set; }
        private Question Questions { get; set; }
    }
}
