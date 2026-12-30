namespace Sarf
{
    partial class DailyPrices
    {
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label dayLabel;
        private System.Windows.Forms.ComboBox days;
        private System.Windows.Forms.Button importFiles;
        private System.Windows.Forms.DataGridView table;
        private System.Windows.Forms.Label status;

        private void InitializeComponent()
        {
            this.title = new System.Windows.Forms.Label();
            this.dayLabel = new System.Windows.Forms.Label();
            this.days = new System.Windows.Forms.ComboBox();
            this.importFiles = new System.Windows.Forms.Button();
            this.table = new System.Windows.Forms.DataGridView();
            this.status = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.table)).BeginInit();
            this.SuspendLayout();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(754, 502);
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.Name = "DailyPrices";
            this.Text = "أسعار العملات";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.title.Name = "title";
            this.title.Location = new System.Drawing.Point(24, 12);
            this.title.Size = new System.Drawing.Size(706, 40);
            this.title.TabIndex = 0;
            this.title.Text = "أسعار العملات اليومية";
            this.title.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.title.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.title.AutoEllipsis = true;
            this.dayLabel.Name = "dayLabel";
            this.dayLabel.Location = new System.Drawing.Point(655, 61);
            this.dayLabel.Size = new System.Drawing.Size(75, 33);
            this.dayLabel.TabIndex = 1;
            this.dayLabel.Text = "التاريخ";
            this.dayLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.dayLabel.AutoEllipsis = true;
            this.days.Name = "days";
            this.days.Location = new System.Drawing.Point(456, 64);
            this.days.Size = new System.Drawing.Size(189, 32);
            this.days.TabIndex = 2;
            this.days.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.days.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.days.FormattingEnabled = true;
            this.importFiles.Name = "importFiles";
            this.importFiles.Location = new System.Drawing.Point(24, 59);
            this.importFiles.Size = new System.Drawing.Size(185, 37);
            this.importFiles.TabIndex = 3;
            this.importFiles.Text = "استيراد ملفات JSON";
            this.importFiles.UseVisualStyleBackColor = true;
            this.table.Name = "table";
            this.table.Location = new System.Drawing.Point(24, 109);
            this.table.Size = new System.Drawing.Size(706, 336);
            this.table.TabIndex = 4;
            this.table.ReadOnly = true;
            this.table.AllowUserToAddRows = false;
            this.table.AllowUserToDeleteRows = false;
            this.table.AutoGenerateColumns = false;
            this.status.Name = "status";
            this.status.Location = new System.Drawing.Point(24, 452);
            this.status.Size = new System.Drawing.Size(706, 38);
            this.status.TabIndex = 5;
            this.status.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.status.AutoEllipsis = true;
            this.days.SelectedIndexChanged += new System.EventHandler(this.days_SelectedIndexChanged);
            this.importFiles.Click += new System.EventHandler(this.importFiles_Click);
            this.Controls.Add(this.status);
            this.Controls.Add(this.table);
            this.Controls.Add(this.importFiles);
            this.Controls.Add(this.days);
            this.Controls.Add(this.dayLabel);
            this.Controls.Add(this.title);
            ((System.ComponentModel.ISupportInitialize)(this.table)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
