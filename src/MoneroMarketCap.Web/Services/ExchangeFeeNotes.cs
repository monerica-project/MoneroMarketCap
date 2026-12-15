namespace MoneroMarketCap.Web.Services;

/// <summary>
/// Exchanges that asked for no fee percentage to be shown: the fee is part of the quote, so the
/// pages say that in the exchange's own words instead of printing a range.
/// </summary>
public static class ExchangeFeeNotes
{
    /// <summary>Short text for the fees row of the details table.</summary>
    public const string TableText = "Included in the quote";

    private static readonly Dictionary<string, string> Notes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["changenow"] = "The quote shown before the swap includes ChangeNOW's service fee and the network fee for "
            + "sending the exchanged funds to your receiving wallet. Your wallet may charge a separate network fee "
            + "when you send the initial deposit.",
    };

    /// <returns>The fees FAQ answer for this exchange, or null when its fee range is shown as usual.</returns>
    public static string? For(string? slug) =>
        slug != null && Notes.TryGetValue(slug, out var note) ? note : null;
}
