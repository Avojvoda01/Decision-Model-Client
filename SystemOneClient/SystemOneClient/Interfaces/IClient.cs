using SystemOneClient.Models.Requests;
using SystemOneClient.Models.Responses;

namespace SystemOneClient.Interfaces
{
    public interface IClient
    {
        Task<ResponseDto> SendRequestAsync(Request request);
    }
}
