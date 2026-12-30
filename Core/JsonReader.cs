using System;
using System.Globalization;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace Sarf
{
    public sealed class JsonReader : IPriceReader
    {
        public QuoteDay Read(string path)
        {
            var json = new JavaScriptSerializer();
            var root = json.DeserializeObject(File.ReadAllText(path)) as Dictionary<string, object>;
            if (root == null || !root.ContainsKey("date") || !root.ContainsKey("base") || !root.ContainsKey("rates"))
                throw new InvalidDataException("يجب توفير التاريخ والعملة الأساسية والأسعار.");

            DateTime date;
            if (!DateTime.TryParseExact(root["date"] as string, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                throw new InvalidDataException("صيغة التاريخ المطلوبة هي yyyy-MM-dd.");
            if ((root["base"] as string) != "USD")
                throw new InvalidDataException("يجب أن تكون العملة الأساسية USD.");

            var values = root["rates"] as Dictionary<string, object>;
            if (values == null) throw new InvalidDataException("قائمة الأسعار غير صحيحة.");
            var prices = new Dictionary<string, decimal>();
            foreach (var pair in values)
            {
                object number = pair.Value;
                if (!Regex.IsMatch(pair.Key, @"\A[A-Z]{3}\z") ||
                    !(number is decimal || number is int || number is long || number is double))
                    throw new InvalidDataException("يلزم رمز عملة من ثلاثة أحرف لاتينية كبيرة وسعر رقمي.");
                decimal rate = Convert.ToDecimal(number, CultureInfo.InvariantCulture);
                if (rate <= 0) throw new InvalidDataException("يجب أن تكون جميع الأسعار موجبة.");
                prices.Add(pair.Key, rate);
            }
            if (!prices.ContainsKey("USD") || prices["USD"] != 1m)
                throw new InvalidDataException("يجب أن يتوفر الدولار بسعر 1.");
            return new QuoteDay(date, prices);
        }
    }
}

