using System;
using System.IO;
using System.Windows.Forms;

namespace Sarf
{
    public partial class DailyPrices : Form
    {
        private readonly PriceBook book;
        public DailyPrices(PriceBook book)
        {
            InitializeComponent();
            this.book = book;
            Style.Grid(table, "الرمز", "العملة", "لكل دولار");
            days.FormatString = "dd-MM-yyyy";
            ReloadDates();
        }

        private void ReloadDates()
        {
            days.DataSource = book.Dates;
            days.Enabled = book.Latest != null;
            if (days.Enabled) days.SelectedIndex = 0;
            ShowDay();
        }

        private void days_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowDay();
        }

        private void ShowDay()
        {
            table.Rows.Clear();
            if (!(days.SelectedItem is DateTime))
            {
                status.Text = "لا توجد أسعار. اختر ملفات للاستيراد.";
                return;
            }
            var day = book.On((DateTime)days.SelectedItem);
            Style.ShowPrices(table, day);
            status.Text = "عدد العملات  " + day.Prices.Count + "     •     تاريخ البيانات  \u200E" + day.Date.ToString("dd-MM-yyyy");
            table.ClearSelection();
        }

        private void importFiles_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Title = "اختر ملفات الأسعار", Multiselect = true,
                Filter = "JSON (*.json)|*.json", InitialDirectory = Path.Combine(Application.StartupPath, "Data") })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                var errors = book.Import(dialog.FileNames);
                ReloadDates();
                var summary = "عدد الملفات المقبولة  " + (dialog.FileNames.Length - errors.Count);
                if (errors.Count > 0) summary += Environment.NewLine + string.Join(Environment.NewLine, errors);
                MessageBox.Show(this, summary, "نتيجة الاستيراد", MessageBoxButtons.OK,
                    errors.Count == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            }
        }
    }
}
