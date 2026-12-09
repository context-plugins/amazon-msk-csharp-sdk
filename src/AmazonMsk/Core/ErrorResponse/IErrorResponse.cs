using System.Threading;
using System.Threading.Tasks;
using AmazonMsk.Core.Models;

namespace AmazonMsk.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
