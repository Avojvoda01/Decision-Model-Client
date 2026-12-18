using SystemOneClient.Interfaces;
using SystemOneClient.Models.Requests;
using SystemOneClient.Models.Responses;

namespace SystemOneClient
{
    public class Client : IClient, IDisposable
    {
        private HttpClient _client;
        private string _endpoint;
        private bool _ownsClient;
        private string _apiKey;

        internal RequestBody Body;
        internal RequestHeader Header;


        public Client(string endpoint,string apiKey, HttpClient client = null)
        {
            _endpoint = endpoint;
            _apiKey = apiKey;
            if(client != null)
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
            //try
            //{

            //}
            //catch ()
            //{

            //}

            throw new NotImplementedException();
        }

        public void AddHeader(string key, string value)
        {
            throw new NotImplementedException();
        }

        public void AddHeader(Dictionary<string, string> headers)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            if (_ownsClient) { _client.Dispose(); }
        }
    }
}
