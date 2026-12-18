using SystemOneClient.Models.Requests;
using SystemOneClient.Models.Responses;

namespace SystemOneClient.Interfaces
{
    internal interface IClient
    {
        Task<ResponseDto> SendRequestAsync(RequestDto request);

        void AddHeader(string headerKey, string headerValue);

        void AddHeader(Dictionary<string, string> header);
    }
}
