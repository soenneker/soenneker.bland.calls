using Microsoft.Extensions.Logging;
using Soenneker.Bland.Calls.Abstract;
using Soenneker.Bland.Calls.Requests;
using Soenneker.Bland.Calls.Responses;
using Soenneker.Bland.Client.Abstract;
using Soenneker.Extensions.HttpClient;
using Soenneker.Extensions.ValueTask;
using System.Globalization;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Extensions.Object;

namespace Soenneker.Bland.Calls;

public sealed class BlandCallUtil : IBlandCallUtil
{
    private readonly IBlandClientUtil _blandClientUtil;
    private readonly ILogger<BlandCallUtil> _logger;

    public BlandCallUtil(IBlandClientUtil blandClientUtil, ILogger<BlandCallUtil> logger)
    {
        _blandClientUtil = blandClientUtil;
        _logger = logger;
    }

    public async ValueTask<CreateCallResponse?> Create(CreateCallRequest request, CancellationToken cancellationToken = default)
    {
        HttpClient client = await _blandClientUtil.Get(cancellationToken).NoSync();

        return await client.SendToType(HttpMethod.Post, "calls", request,
            BlandCallHttpJsonContext.Default.CreateCallRequest, BlandCallHttpJsonContext.Default.CreateCallResponse, _logger, cancellationToken).NoSync();
    }

    public async ValueTask<CallDetailsResponse?> Get(string id, CancellationToken cancellationToken = default)
    {
        HttpClient client = await _blandClientUtil.Get(cancellationToken).NoSync();

        return await client.SendToType(BlandCallHttpJsonContext.Default.CallDetailsResponse, $"calls/{id}", _logger, cancellationToken).NoSync();
    }

    public async ValueTask<CallsResponse?> Get(CallFilterRequest filter, CancellationToken cancellationToken = default)
    {
        HttpClient client = await _blandClientUtil.Get(cancellationToken).NoSync();

        string uri = GetCallsUri(filter);
        return await client.SendToType(BlandCallHttpJsonContext.Default.CallsResponse, uri, _logger, cancellationToken).NoSync();
    }

    private static string GetCallsUri(CallFilterRequest filter)
    {
        if (filter is
        {
            FromNumber: null, ToNumber: null, From: null, To: null, Limit: int limit, Ascending: bool ascending,
            StartDate: null, EndDate: null, CreatedAt: null, BatchId: null, AnsweredBy: null, Inbound: null,
            DurationGreaterThan: null, DurationLessThan: null, CampaignId: null
        })
        {
            if (limit == 1000 && !ascending && filter.Completed is null)
                return "calls?limit=1000&ascending=false";

            string order = ascending ? "true" : "false";
            string completed = filter.Completed switch
            {
                true => "&completed=true",
                false => "&completed=false",
                null => string.Empty
            };

            return string.Create(CultureInfo.InvariantCulture, $"calls?limit={limit}&ascending={order}{completed}");
        }

        return "calls" + filter.ToQueryString(BlandCallJsonContext.Default.CallFilterRequest);
    }

    public async ValueTask<CallStatusResponse?> Stop(string id, CancellationToken cancellationToken = default)
    {
        HttpClient client = await _blandClientUtil.Get(cancellationToken).NoSync();

        return await client.SendToType(BlandCallHttpJsonContext.Default.CallStatusResponse, HttpMethod.Post, $"calls/{id}/stop", _logger, cancellationToken).NoSync();
    }

    public async ValueTask<CallStatusResponse?> StopAllActive(CancellationToken cancellationToken = default)
    {
        HttpClient client = await _blandClientUtil.Get(cancellationToken).NoSync();

        return await client.SendToType(BlandCallHttpJsonContext.Default.CallStatusResponse, HttpMethod.Post, "calls/active/stop", _logger, cancellationToken).NoSync();
    }
}
