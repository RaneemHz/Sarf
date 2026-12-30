using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;

namespace Sarf
{
    public sealed class QuoteDay
    {
        public DateTime Date { get; }
        public IReadOnlyDictionary<string, decimal> Prices { get; }

        public QuoteDay(DateTime date, IDictionary<string, decimal> prices)
        {
            Date = date.Date;
            Prices = new ReadOnlyDictionary<string, decimal>(new Dictionary<string, decimal>(prices));
        }
    }

    public interface IPriceReader
    {
        QuoteDay Read(string path);
    }

    public sealed class PriceBook
    {
        private readonly SortedDictionary<DateTime, QuoteDay> days = new SortedDictionary<DateTime, QuoteDay>();
        private readonly IPriceReader reader;

        public PriceBook(IPriceReader reader) { this.reader = reader; }
        public QuoteDay Latest => days.Count == 0 ? null : days.Last().Value;
        public DateTime[] Dates => days.Keys.Reverse().ToArray();
        public QuoteDay On(DateTime date) => days[date.Date];
        public string[] Currencies => days.Values.SelectMany(d => d.Prices.Keys)
            .Where(c => c != "USD").Distinct().OrderBy(c => c).ToArray();

        public List<string> Import(IEnumerable<string> files)
        {
            var errors = new List<string>();
            foreach (string file in files)
            {
                try
                {
                    // لا نستبدل بيانات اليوم إلا بعد نجاح قراءة الملف بالكامل.
                    QuoteDay day = reader.Read(file);
                    days[day.Date] = day;
                }
                catch (Exception ex)
                {
                    string reason = ex is InvalidDataException ? ex.Message : "تعذّرت قراءة الملف. تحقّق من محتواه وصلاحياته.";
                    errors.Add(Path.GetFileName(file) + " — " + reason);
                }
            }
            return errors;
        }

        public List<QuoteDay> Between(string code, DateTime start, DateTime end)
        {
            return days.Values.Where(d => d.Date >= start.Date && d.Date <= end.Date &&
                d.Prices.ContainsKey(code)).ToList();
        }
    }
}

