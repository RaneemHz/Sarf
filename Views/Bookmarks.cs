using System;
using System.Windows.Forms;

namespace Sarf
{
    public partial class Bookmarks : Form
    {
        private readonly MainWindow shell;
        private readonly Session session;

        public Bookmarks(MainWindow shell, Session session)
        {
            InitializeComponent();
            this.shell = shell;
            this.session = session;
            Style.Grid(table, "من عملة", "إلى عملة");
            table.RowTemplate.Height = 41;
            RefreshList();
        }

        private void RefreshList()
        {
            table.Rows.Clear();
            foreach (var pair in session.Favorites) table.Rows.Add(pair.From, pair.To);
            use.Enabled = remove.Enabled = table.Rows.Count > 0;
            status.Text = use.Enabled ? "عدد الأزواج  " + table.Rows.Count : "لم تحفظ أي زوج بعد.";
        }

        private void OpenPair(int index)
        {
            if (index < 0 || index >= session.Favorites.Count) return;
            var pair = session.Favorites[index];
            var day = session.Book.Latest;
            if (day == null || !day.Prices.ContainsKey(pair.From) || !day.Prices.ContainsKey(pair.To))
            {
                status.Text = "هذا الزوج غير متاح في أحدث ملف.";
                return;
            }
            shell.OpenCalculator(pair.From, pair.To);
        }

        private void use_Click(object sender, EventArgs e)
        {
            if (table.CurrentCell != null) OpenPair(table.CurrentCell.RowIndex);
        }

        private void table_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) OpenPair(e.RowIndex);
        }

        private void remove_Click(object sender, EventArgs args)
        {
            if (table.CurrentCell == null) return;
            session.Remove(table.CurrentCell.RowIndex);
            RefreshList();
        }
    }
}
