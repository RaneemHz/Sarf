using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Sarf
{
    public partial class MainWindow : Form
    {
        private readonly Session session;
        private readonly Button[] links;
        private readonly string[] labels;
        private readonly string[] icons = { "⌂", "≡", "⇄", "★", "↗", "↪" };
        private readonly ToolTip tips = new ToolTip();
        private Form current;
        private bool compact;
        public bool LoggedOut { get; private set; }

        public MainWindow(Session session)
        {
            InitializeComponent();
            this.session = session;
            links = new[] { home, prices, calc, saved, history, logout };
            labels = Array.ConvertAll(links, button => button.Text);
            foreach (var button in links) tips.SetToolTip(button, button.Text);
            tips.SetToolTip(toggle, "طي القائمة أو توسيعها");

            FormClosed += (s, e) => tips.Dispose();
            Load += Start;
        }

        private void home_Click(object sender, EventArgs e)
        {
            OpenHome();
        }

        private void prices_Click(object sender, EventArgs e)
        {
            OpenPrices();
        }

        private void calc_Click(object sender, EventArgs e)
        {
            OpenCalculator();
        }

        private void saved_Click(object sender, EventArgs e)
        {
            OpenFavorites();
        }

        private void history_Click(object sender, EventArgs e)
        {
            OpenAnalysis();
        }

        private void logout_Click(object sender, EventArgs e)
        {
            LoggedOut = true;
            Close();
        }

        private void Start(object sender, EventArgs e)
        {
            var errors = session.LoadFolder(Path.Combine(Application.StartupPath, "Data"));
            OpenHome();
            if (errors.Count > 0)
                MessageBox.Show(this, string.Join(Environment.NewLine, errors), "قراءة الأسعار",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }

        internal void OpenHome() => Display(new Dashboard(this, session), home);
        internal void OpenPrices() => Display(new DailyPrices(session.Book), prices);
        internal void OpenCalculator(string from = null, string to = null)
            => Display(new Calculator(session, from, to), calc);
        internal void OpenFavorites() => Display(new Bookmarks(this, session), saved);
        internal void OpenAnalysis() => Display(new Analysis(session.Book), history);

        private void Display(Form next, Button link)
        {
            if (current != null) current.Dispose();
            foreach (Button b in links)
            {
                b.UseVisualStyleBackColor = true;
                if (b == link) b.BackColor = Color.LightBlue;
            }
            current = next;
            next.TopLevel = false;
            next.Location = new Point((stage.Width - next.Width) / 2, 0);
            stage.Controls.Add(next);
            next.Show();
        }

        private void toggle_Click(object sender, EventArgs e)
        {
            compact = !compact;
            rail.Width = compact ? 70 : 174;
            rail.Left = ClientSize.Width - rail.Width;
            stage.Width = rail.Left;
            menuLabel.Visible = !compact;
            for (int i = 0; i < links.Length; i++)
            {
                links[i].Width = compact ? 46 : 150;
                links[i].Text = compact ? icons[i] : labels[i];
            }
            current.Left = (stage.Width - current.Width) / 2;
        }
    }
}
