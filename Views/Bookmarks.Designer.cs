namespace Sarf
{
    partial class Bookmarks
    {
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label subtitle;
        private System.Windows.Forms.DataGridView table;
        private System.Windows.Forms.Button use;
        private System.Windows.Forms.Button remove;
        private System.Windows.Forms.Label status;

        private void InitializeComponent()
        {
            this.title = new System.Windows.Forms.Label();
            this.subtitle = new System.Windows.Forms.Label();
            this.table = new System.Windows.Forms.DataGridView();
            this.use = new System.Windows.Forms.Button();
            this.remove = new System.Windows.Forms.Button();
            this.status = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.table)).BeginInit();
            this.SuspendLayout();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(754, 502);
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.Name = "Bookmarks";
            this.Text = "المفضلة";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.title.Name = "title";
            this.title.Location = new System.Drawing.Point(24, 12);
            this.title.Size = new System.Drawing.Size(706, 40);
            this.title.TabIndex = 0;
            this.title.Text = "التحويلات المفضلة";
            this.title.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.title.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.title.AutoEllipsis = true;
            this.subtitle.Name = "subtitle";
            this.subtitle.Location = new System.Drawing.Point(24, 55);
            this.subtitle.Size = new System.Drawing.Size(706, 32);
            this.subtitle.TabIndex = 1;
            this.subtitle.Text = "انقر مرتين على الزوج لاستخدامه. تُمسح المفضلة عند تسجيل الخروج.";
            this.subtitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.subtitle.ForeColor = System.Drawing.Color.FromArgb(68, 68, 68);
            this.subtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.subtitle.AutoEllipsis = true;
            this.table.Name = "table";
            this.table.Location = new System.Drawing.Point(24, 99);
            this.table.Size = new System.Drawing.Size(706, 315);
            this.table.TabIndex = 2;
            this.table.ReadOnly = true;
            this.table.AllowUserToAddRows = false;
            this.table.AllowUserToDeleteRows = false;
            this.table.AutoGenerateColumns = false;
            this.use.Name = "use";
            this.use.Location = new System.Drawing.Point(546, 435);
            this.use.Size = new System.Drawing.Size(184, 40);
            this.use.TabIndex = 3;
            this.use.Text = "استخدام الزوج";
            this.use.UseVisualStyleBackColor = true;
            this.remove.Name = "remove";
            this.remove.Location = new System.Drawing.Point(350, 435);
            this.remove.Size = new System.Drawing.Size(182, 40);
            this.remove.TabIndex = 4;
            this.remove.Text = "حذف المحدد";
            this.remove.UseVisualStyleBackColor = true;
            this.status.Name = "status";
            this.status.Location = new System.Drawing.Point(24, 430);
            this.status.Size = new System.Drawing.Size(311, 50);
            this.status.TabIndex = 5;
            this.status.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.status.AutoEllipsis = true;
            this.use.Click += new System.EventHandler(this.use_Click);
            this.remove.Click += new System.EventHandler(this.remove_Click);
            this.table.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.table_CellDoubleClick);
            this.Controls.Add(this.status);
            this.Controls.Add(this.remove);
            this.Controls.Add(this.use);
            this.Controls.Add(this.table);
            this.Controls.Add(this.subtitle);
            this.Controls.Add(this.title);
            ((System.ComponentModel.ISupportInitialize)(this.table)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
