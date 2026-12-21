using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Stripe.OpenApiClient;

namespace Soenneker.Stripe.Subscriptions.Tests;

public sealed class PaginationTests
{
    [Test]
    public async Task ShortPageWithMoreUsesLastItemAsCursor()
    {
        using var handler = new PageHandler();
        using var http = new HttpClient(handler);
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: http);
        using var provider = new PageClient(new StripeOpenApiClient(adapter));
        var util = new StripeSubscriptionsUtil(provider);
        var results = await util.GetAll();
        if (handler.Requests != 2 || results is null || !results.Select(item => item.Id).SequenceEqual(new[] { "first", "last" }))
            throw new InvalidOperationException("Unexpected page count or results.");
    }
}
