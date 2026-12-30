using System;
using System.Linq;
using System.Windows.Forms;

namespace Sarf
{
    public partial class Calculator : Form
    {
        private readonly Session session;
        private readonly QuoteDay latest;
        public Calculator(Session session, string from = null, string to = null)
        {
            InitializeComponent();
            this.session = session;
            latest = session.Book.Latest;
            Style.Grid(rates, "الرمز", "العملة", "لكل دولار");
            Style.ShowPrices(rates, latest);
            if (latest == null)
            {
                subtitle.Text = "لا توجد بيانات. استورد ملفًا من شاشة أسعار العملات.";
                inputs.Enabled = calculate.Enabled = favorite.Enabled = false;
                return;
            }
            subtitle.Text = "أحدث أسعار متاحة بتاريخ  \u200E" + latest.Date.ToString("dd-MM-yyyy");
            var codes = latest.Prices.Keys.ToArray();
            source.Items.AddRange(codes);
            target.Items.AddRange(codes);
            source.SelectedItem = from ?? "USD";
            target.SelectedItem = to ?? (codes.Contains("ILS") ? "ILS" : codes.FirstOrDefault(c => c != "USD") ?? "USD");
            amount.Text = "100";
            source.SelectedIndexChanged += Recalculate;
            target.SelectedIndexChanged += Recalculate;
            amount.TextChanged += Recalculate;
            Recalculate(this, EventArgs.Empty);
        }

        private void Recalculate(object sender, EventArgs args)
        {
            string from = source.SelectedItem as string, to = target.SelectedItem as string;
            result.Text = "—";
            message.Text = unit.Text = "";
            message.ForeColor = Style.Error;
            if (from == null || to == null) { message.Text = "اختر العملتين."; return; }
            try
            {
                unit.Text = "1 " + from + " = " + Exchange.Unit(latest, from, to).ToString("F6") + " " + to;
                decimal value;
                if (!Exchange.TryAmount(amount.Text, out value))
                {
                    message.Text = "أدخل مبلغًا غير سالب، مثل 25.50 أو ٢٥٫٥٠";
                    return;
                }
                var total = Exchange.ConvertAmount(latest, from, to, value);
                result.Text = total.ToString("F4") + " " + to;
            }
            catch (OverflowException) { message.Text = "القيمة كبيرة جدًا للحساب."; }
        }

        private void rates_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            target.SelectedItem = rates.Rows[e.RowIndex].Cells[0].Value;
        }

        private void calculate_Click(object sender, EventArgs e)
        {
            Recalculate(sender, e);
        }

        private void swap_Click(object sender, EventArgs e)
        {
            var previous = source.SelectedItem;
            source.SelectedItem = target.SelectedItem;
            target.SelectedItem = previous;
            Recalculate(sender, e);
        }

        private void favorite_Click(object sender, EventArgs e)
        {
            if (source.SelectedItem == null || target.SelectedItem == null) return;
            message.ForeColor = Style.Blue;
            message.Text = session.Save(source.Text, target.Text)
                ? "أُضيف الزوج إلى مفضلة هذه الجلسة." : "هذا الزوج موجود في المفضلة.";
        }
    }
}
