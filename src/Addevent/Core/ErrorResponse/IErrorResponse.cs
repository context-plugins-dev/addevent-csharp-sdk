using System.Threading;
using System.Threading.Tasks;
using Addevent.Core.Models;

namespace Addevent.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
