using SystemOneClient.Models.Requests;
using SystemOneClient.Models.Responses;

namespace SystemOneClient.Interfaces
{
    internal interface IClient
    {
        Task<ResponseDto> SendRequestAsync(RequestDto request);
    }
}
