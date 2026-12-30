using System;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Sarf
{
    internal static class Style
    {
        internal static readonly Color Blue = Color.SteelBlue;
        internal static readonly Color Ink = SystemColors.ControlText;
        internal static readonly Color Error = Color.FromArgb(172, 49, 77);
        static readonly Dictionary<string, string> names = new Dictionary<string, string>
        {
            {"USD","دولار أمريكي"}, {"ILS","شيكل"}, {"JOD","دينار أردني"}, {"EGP","جنيه مصري"},
            {"SAR","ريال سعودي"}, {"AED","درهم إماراتي"}, {"KWD","دينار كويتي"}, {"QAR","ريال قطري"},
            {"BHD","دينار بحريني"}, {"OMR","ريال عُماني"}, {"TRY","ليرة تركية"}, {"EUR","يورو"},
            {"GBP","جنيه إسترليني"}, {"JPY","ين ياباني"}, {"CAD","دولار كندي"}, {"CHF","فرنك سويسري"}
        };
        public static string Currency(string code) => names.ContainsKey(code) ? names[code] : code;

        public static void Grid(DataGridView grid, params string[] headers)
        {
            grid.AllowUserToResizeRows = false;
            grid.RowHeadersVisible = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.ColumnHeadersHeight = 32;
            grid.RowTemplate.Height = 26;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            foreach (string label in headers)
                grid.Columns.Add(new DataGridViewTextBoxColumn {
                    HeaderText = label, SortMode = DataGridViewColumnSortMode.NotSortable
                });
        }

        public static void ShowPrices(DataGridView grid, QuoteDay day)
        {
            grid.Rows.Clear();
            if (day == null) return;
            foreach (var item in day.Prices)
                grid.Rows.Add(item.Key, Currency(item.Key), "\u200E" + item.Value.ToString("F4"));
            grid.ClearSelection();
        }
    }
}
