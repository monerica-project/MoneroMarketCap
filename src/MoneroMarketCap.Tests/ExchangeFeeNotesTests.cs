using MoneroMarketCap.Data.Models;
using MoneroMarketCap.Pages.Coins;
using MoneroMarketCap.Web.Services;
using Xunit;

namespace MoneroMarketCap.Tests;

/// <summary>Exchanges whose fee is part of the quote show no percentage.</summary>
public class ExchangeFeeNotesTests
{
    [Fact]
    public void ChangeNow_ShowsNoFeeRange_AndHasItsOwnFaqAnswer()
    {
        var ex = new Exchange { Slug = "changenow", Name = "ChangeNOW", FeeMinPercent = 1.5m, FeeMaxPercent = 3.5m };

        Assert.Equal("—", DetailModel.FormatFees(ex));
        Assert.StartsWith("The quote shown before the swap includes ChangeNOW's service fee", ExchangeFeeNotes.For("ChangeNow"));
    }

    [Fact]
    public void OtherExchanges_KeepTheirFeeRange()
    {
        var ex = new Exchange { Slug = "some-swap", Name = "Some Swap", FeeMinPercent = 1.5m, FeeMaxPercent = 3.5m };

        Assert.Equal("1.5%–3.5%", DetailModel.FormatFees(ex));
        Assert.Null(ExchangeFeeNotes.For("some-swap"));
        Assert.Null(ExchangeFeeNotes.For(null));
    }
}
