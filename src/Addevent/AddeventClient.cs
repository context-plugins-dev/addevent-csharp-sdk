using System.Net.Http;
using Addevent.Api;
using Addevent.Core;
using Addevent.Core.Configuration;
using Addevent.Core.Logging;
using Addevent.Core.Models;

namespace Addevent;

public sealed class AddeventClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AddeventClient(HttpClient httpClient, AddeventClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var httpStatusPolicy = new HttpStatusPolicy([]);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AddeventClient/v2.14.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "v2.14.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var resiliencePipelineFactory = new ResiliencePipelineFactory(options.Retry, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("ADDEVENT_LOG"),
            "AddeventClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                httpStatusPolicy,
                headersFactory,
                resiliencePipelineFactory,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public CalendarSubscribers CalendarSubscribers => field ??= new CalendarSubscribers(_rawClient, _server, _auth);

    public Calendars Calendars => field ??= new Calendars(_rawClient, _server, _auth);

    public Events Events => field ??= new Events(_rawClient, _server, _auth);

    public RsvpAttendees RsvpAttendees => field ??= new RsvpAttendees(_rawClient, _server, _auth);

    public Templates Templates => field ??= new Templates(_rawClient, _server, _auth);

    public Timezones Timezones => field ??= new Timezones(_rawClient, _server);
}
