using System.Text.Json;

namespace Clc.Api.Models.Tests;

public class CatalogRenewalCountsTests
{
    [Fact]
    public void Renewal_counts_in_older_payloads_are_unavailable()
    {
        var details = JsonSerializer.Deserialize<CatalogItemDetails>(
            """{"YTDCircCount":7,"Items":[{"YTDCircCount":3}]}""")!;
        var copy = Assert.Single(details.Items);

        Assert.Equal(7, details.YTDCircCount);
        Assert.Equal(3, copy.YTDCircCount);
        Assert.Equal((null, null, null), (details.YTDRenewalCount, details.PrevYearRenewalCount, details.LifetimeRenewalCount));
        Assert.Equal((null, null, null), (copy.YTDRenewalCount, copy.PrevYearRenewalCount, copy.LifetimeRenewalCount));
    }

    [Fact]
    public void Renewal_counts_round_trip_zero_null_and_large_totals()
    {
        var details = new CatalogItemDetails
        {
            YTDRenewalCount = 0,
            PrevYearRenewalCount = null,
            LifetimeRenewalCount = (long)int.MaxValue + 1,
            Items = [new() { YTDRenewalCount = 0, PrevYearRenewalCount = null, LifetimeRenewalCount = 20 }]
        };

        using var payload = JsonSerializer.SerializeToDocument(details);
        Assert.Equal(0L, payload.RootElement.GetProperty("YTDRenewalCount").GetInt64());
        Assert.Equal(JsonValueKind.Null, payload.RootElement.GetProperty("PrevYearRenewalCount").ValueKind);
        Assert.Equal((long)int.MaxValue + 1, payload.RootElement.GetProperty("LifetimeRenewalCount").GetInt64());

        var copy = Assert.Single(payload.Deserialize<CatalogItemDetails>()!.Items);
        Assert.Equal((0, null, 20), (copy.YTDRenewalCount, copy.PrevYearRenewalCount, copy.LifetimeRenewalCount));
    }
}
