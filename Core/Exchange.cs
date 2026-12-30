using System;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;

namespace Sarf
{
    public static class Exchange
    {
        public static decimal Unit(QuoteDay day, string from, string to)
        {
            return day.Prices[to] / day.Prices[from];
        }

        public static decimal ConvertAmount(QuoteDay day, string from, string to, decimal amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            return amount * Unit(day, from, to);
        }

        public static bool TryAmount(string text, out decimal value)
        {
            // تقبل لوحة المفاتيح العربية والإنجليزية والفاصلة العشرية العربية.
            string normalized = new string(text.Trim().Select(c => c >= '٠' && c <= '٩'
                ? (char)('0' + c - '٠') : c).ToArray()).Replace('٫', '.');
            return decimal.TryParse(normalized, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out value) && value >= 0;
        }
    }

    public class Statistics
    {
        public int Count { get; }
        public decimal Low { get; }
        public decimal High { get; }
        public decimal Mean { get; }
        public Statistics(IEnumerable<decimal> prices)
        {
            decimal[] values = prices.ToArray();
            Count = values.Length;
            Low = values.Min();
            High = values.Max();
            Mean = values.Average();
        }
    }
}

