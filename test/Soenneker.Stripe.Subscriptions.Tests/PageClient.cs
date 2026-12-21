using System.Threading;
using System.Threading.Tasks;
using Soenneker.Stripe.Client.Abstract;
using Soenneker.Stripe.OpenApiClient;

namespace Soenneker.Stripe.Subscriptions.Tests;

internal sealed class PageClient(StripeOpenApiClient api) : IStripeClientUtil
{
    public ValueTask<StripeOpenApiClient> Get(CancellationToken cancellationToken = default) => new(api);
    public void Dispose() { }
    public ValueTask DisposeAsync() => default;
}
