namespace SystemOneClient
{
    public class Client : IDisposable
    {
        HttpClient _client;
        bool _ownsClient;


        Client()
        {
            _client = new HttpClient();
            _ownsClient = true;
        }

        Client(HttpClient client)
        {
            _client = client;
            _ownsClient = false;
        }



        public void Dispose()
        {
            if (_ownsClient) { _client.Dispose(); }
        }
    }
}
