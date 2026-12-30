using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace Sarf
{
    public sealed class Session
    {
        public PriceBook Book { get; } = new PriceBook(new JsonReader());
        private readonly List<(string From, string To)> pairs = new List<(string, string)>();
        public IReadOnlyList<(string From, string To)> Favorites => pairs.AsReadOnly();

        public List<string> LoadFolder(string folder)
        {
            if (!Directory.Exists(folder)) return new List<string> { "لم يُعثر على مجلد البيانات. استورد الملفات من شاشة الأسعار." };
            try { return Book.Import(Directory.GetFiles(folder, "*.json").OrderBy(p => p)); }
            catch (UnauthorizedAccessException) { return new List<string> { "لا توجد صلاحية لقراءة المجلد." }; }
            catch (IOException) { return new List<string> { "تعذّرت قراءة مجلد البيانات." }; }
        }

        public bool Save(string from, string to)
        {
            var pair = (from, to);
            if (pairs.Contains(pair)) return false;
            pairs.Add(pair);
            return true;
        }

        public void Remove(int index) => pairs.RemoveAt(index);
    }
}

