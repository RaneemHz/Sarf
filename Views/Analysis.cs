using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Sarf
{
    public partial class Analysis : Form
    {
        private readonly PriceBook book;
        private readonly Chart chart = new Chart { Dock = DockStyle.Fill, RightToLeft = RightToLeft.No };
        private readonly ChartArea area = new ChartArea("History");
        private readonly Series line = new Series("Rate") {
            ChartType = SeriesChartType.Line, Color = Style.Blue, BorderWidth = 3,
            MarkerStyle = MarkerStyle.Circle, MarkerSize = 10, MarkerColor = Style.Blue,
            XValueType = ChartValueType.Date, ToolTip = "#VALX{dd-MM-yyyy}   #VALY{F4}"
        };

        public Analysis(PriceBook book)
        {
            InitializeComponent();
            this.book = book;
            chart.ChartAreas.Add(area);
            chart.Series.Add(line);
            plotHost.Controls.Add(chart);
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(234,230,246);
            area.AxisY.LabelStyle.Format = "F4";
            area.AxisX.LabelStyle.Format = "dd-MM";
            area.AxisX.Title = "التاريخ";
            foreach (var axis in new[] { area.AxisX, area.AxisY })
            {
                axis.LabelStyle.ForeColor = Style.Ink;
                axis.LineColor = Color.LightGray;
                axis.MajorTickMark.Enabled = false;
                axis.TitleFont = new Font("Segoe UI", 10, FontStyle.Bold);
            }
            code.Items.AddRange(book.Currencies);
            if (code.Items.Count > 0) code.SelectedIndex = Math.Max(0, code.Items.IndexOf("ILS"));
            if (book.Latest != null)
            {
                var dates = book.Dates.Reverse().Select(d => d.ToString("dd-MM-yyyy")).ToArray();
                start.Items.AddRange(dates);
                finish.Items.AddRange(dates);
                start.SelectedIndex = 0;
                finish.SelectedIndex = dates.Length - 1;
            }
            code.SelectedIndexChanged += Draw;
            start.TextChanged += Draw;
            finish.TextChanged += Draw;
            Draw(this, EventArgs.Empty);
        }

        private static bool ReadDate(string text, out DateTime date)
        {
            string digits = new string(text.Trim().Select(c => c >= '٠' && c <= '٩'
                ? (char)('0' + c - '٠') : c).ToArray());
            return DateTime.TryParseExact(digits, new[] { "dd-MM-yyyy", "yyyy-MM-dd" },
                CultureInfo.InvariantCulture, DateTimeStyles.None, out date) && date.Year >= 100;
        }

        private void plot_Click(object sender, EventArgs e)
        {
            Draw(sender, e);
        }

        private void Draw(object sender, EventArgs e)
        {
            chart.Visible = false;
            notice.Visible = true;
            line.Points.Clear();
            low.Text = high.Text = mean.Text = count.Text = "—";
            DateTime first, last;
            if (code.SelectedItem == null) { notice.Text = "استورد أسعار العملات أولًا."; return; }
            if (!ReadDate(start.Text, out first) || !ReadDate(finish.Text, out last))
            {
                notice.Text = "اختر تاريخًا من القائمة أو اكتب تاريخًا ميلاديًا مثل 01-12-2026.";
                return;
            }
            if (first > last)
            {
                notice.Text = "اختر تاريخ بداية يسبق تاريخ النهاية أو يساويه.";
                return;
            }
            var currency = code.SelectedItem as string;
            var days = book.Between(currency, first, last);
            if (days.Count == 0) { notice.Text = "لا تتوفر أسعار لهذه العملة خلال الفترة المحددة."; return; }

            try
            {
                var stats = new Statistics(days.Select(day => day.Prices[currency]));
                count.Text = stats.Count.ToString();
                low.Text = stats.Low.ToString("F4");
                high.Text = stats.High.ToString("F4");
                mean.Text = stats.Mean.ToString("F4");
                area.AxisY.Title = currency + " / USD";
                double min = (double)stats.Low, max = (double)stats.High;
                double margin = Math.Max((max - min) * 0.18, max * 0.0005);
                area.AxisY.Minimum = Math.Max(0, min - margin);
                area.AxisY.Maximum = max + margin;
                area.AxisY.Interval = (area.AxisY.Maximum - area.AxisY.Minimum) / 4;
                area.AxisX.Minimum = days.First().Date.ToOADate() - 0.5;
                area.AxisX.Maximum = days.Last().Date.ToOADate() + 0.5;
                area.AxisX.CustomLabels.Clear();
                int step = (int)Math.Ceiling(days.Count / 7.0);
                string format = days.First().Date.Year == days.Last().Date.Year ? "dd-MM" : "dd-MM-yy";
                for (int i = 0; i < days.Count; i++)
                {
                    var day = days[i];
                    double x = day.Date.ToOADate();
                    line.Points.AddXY(x, (double)day.Prices[currency]);
                    if (i % step == 0) area.AxisX.CustomLabels.Add(x - 0.5, x + 0.5, day.Date.ToString(format));
                }
                notice.Visible = false;
                chart.Visible = true;
            }
            catch (OverflowException) { notice.Text = "قيم الأسعار خارج نطاق الرسم."; }
        }
    }
}
