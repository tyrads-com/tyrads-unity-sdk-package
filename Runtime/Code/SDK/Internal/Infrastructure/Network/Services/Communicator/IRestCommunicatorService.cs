using System.Threading;
using System.Threading.Tasks;
using TyrAds.Internal.Infrastructure.Network.Data;

namespace TyrAds.Internal.Infrastructure.Network.Services.Communicator
{
    internal interface IRestCommunicatorService : IService
    {
        string BaseEndpoint { get; }

        Task<ResponseStatusCode> SendMessageAsync<TRequest>(TRequest request, CancellationToken cancellationToken)
            where TRequest : IRequest;

        Task<ResponseResult<TResponse>> SendMessageAsync<TRequest, TResponse>(
            TRequest request,
            bool useCustomDeserializer,
            CancellationToken cancellationToken,
            bool allowRetry = false)
            where TRequest : IRequest
            where TResponse : class;
    }
}
