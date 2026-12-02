using Addevent.Core;
using Addevent.Core.Authentication;
using Addevent.Core.Authentication.Bearer;

namespace Addevent;

internal sealed class AuthSchemes
{
    public IAuthScheme BearerAuth { get; }

    public AuthSchemes(AddeventClientOptions options)
    {
        BearerAuth =
            BearerAuthScheme.Create(
                "BearerAuth",
                options.BearerAuthProvider,
                options.BearerAuth ?? EnvironmentVariables.Get("ADDEVENT_BEARER_AUTH"));
    }
}
