using System.Net.Http;

namespace Addevent.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
