using System;
using System.Globalization;

namespace Cafe101Website.Code
{
    // Every price that gets written into a CommandArgument (e.g.
    // "12|Avocado Toast|95.00") and later parsed back on postback MUST use
    // the same culture on both sides, or the number comes back wrong.
    //
    // This was the actual cause of prices showing 100x too high (R95.00
    // becoming R9500.00): the markup formatted the price using the page's
    // current culture (en-ZA, which uses "," as the decimal separator -
    // "95,00"), while the code-behind parsed it back with InvariantCulture
    // (which treats "," as a THOUSANDS separator) - so "95,00" was read as
    // the integer 9500. Rather than trying to keep every format/parse pair
    // in sync by hand, every price now always goes through InvariantCulture
    // on both sides via this helper, so it can never depend on server
    // locale again.
    public static class Fmt
    {
        // Use in markup: <%# Fmt.Price(Eval("Price")) %> when building a
        // CommandArgument that will be parsed back in code-behind.
        public static string Price(object value) =>
            Convert.ToDecimal(value).ToString(CultureInfo.InvariantCulture);

        // Use in code-behind when parsing a price back out of a
        // CommandArgument that was built with Fmt.Price(...) above.
        public static decimal ParsePrice(string value) =>
            decimal.Parse(value, NumberStyles.Number, CultureInfo.InvariantCulture);
    }
}
