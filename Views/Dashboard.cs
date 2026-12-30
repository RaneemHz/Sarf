using System;
using System.Linq;
using System.Windows.Forms;

namespace Sarf
{
    public partial class Dashboard : Form
    {
        private readonly MainWindow shell;

        public Dashboard(MainWindow shell, Session session)
        {
            InitializeComponent();
            this.shell = shell;
            Style.Grid(summary, "الرمز", "العملة", "لكل دولار");
            summary.RowTemplate.Height = 30;
            var day = session.Book.Latest;
            if (day == null || day.Prices.Count <= 1)
            {
                update.Text = "استورد الأسعار من شاشة أسعار العملات.";
                summary.Visible = false;
                goCalc.Enabled = day != null;
                return;
            }
            update.Text = "أحدث الأسعار بتاريخ  \u200E" + day.Date.ToString("dd-MM-yyyy");
            foreach (var item in day.Prices.Where(p => p.Key != "USD").Take(3))
                summary.Rows.Add(item.Key, Style.Currency(item.Key), "\u200E" + item.Value.ToString("F4"));
            summary.ClearSelection();
        }

        private void goPrices_Click(object sender, EventArgs e)
        {
            shell.OpenPrices();
        }

        private void goCalc_Click(object sender, EventArgs e)
        {
            shell.OpenCalculator();
        }
    }
}
