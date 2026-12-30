namespace Sarf
{
    partial class Dashboard
    {
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label welcome;
        private System.Windows.Forms.Label update;
        private System.Windows.Forms.DataGridView summary;
        private System.Windows.Forms.Button goPrices;
        private System.Windows.Forms.Button goCalc;

        private void InitializeComponent()
        {
            this.title = new System.Windows.Forms.Label();
            this.welcome = new System.Windows.Forms.Label();
            this.update = new System.Windows.Forms.Label();
            this.summary = new System.Windows.Forms.DataGridView();
            this.goPrices = new System.Windows.Forms.Button();
            this.goCalc = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.summary)).BeginInit();
            this.SuspendLayout();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(754, 502);
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.Name = "Dashboard";
            this.Text = "الرئيسية";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.title.Name = "title";
            this.title.Location = new System.Drawing.Point(24, 48);
            this.title.Size = new System.Drawing.Size(706, 55);
            this.title.TabIndex = 0;
            this.title.Text = "نظام تحويل العملات";
            this.title.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.title.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.title.AutoEllipsis = true;
            this.welcome.Name = "welcome";
            this.welcome.Location = new System.Drawing.Point(22, 107);
            this.welcome.Size = new System.Drawing.Size(710, 38);
            this.welcome.TabIndex = 1;
            this.welcome.Text = "أهلًا بك. اختر إحدى الوظائف من القائمة الجانبية.";
            this.welcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.welcome.AutoEllipsis = true;
            this.update.Name = "update";
            this.update.Location = new System.Drawing.Point(22, 151);
            this.update.Size = new System.Drawing.Size(710, 32);
            this.update.TabIndex = 2;
            this.update.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.update.ForeColor = System.Drawing.Color.FromArgb(68, 68, 68);
            this.update.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.update.AutoEllipsis = true;
            this.summary.Name = "summary";
            this.summary.Location = new System.Drawing.Point(134, 208);
            this.summary.Size = new System.Drawing.Size(486, 126);
            this.summary.TabIndex = 3;
            this.summary.ReadOnly = true;
            this.summary.AllowUserToAddRows = false;
            this.summary.AllowUserToDeleteRows = false;
            this.summary.AutoGenerateColumns = false;
            this.goPrices.Name = "goPrices";
            this.goPrices.Location = new System.Drawing.Point(384, 352);
            this.goPrices.Size = new System.Drawing.Size(236, 40);
            this.goPrices.TabIndex = 4;
            this.goPrices.Text = "عرض كل الأسعار";
            this.goPrices.UseVisualStyleBackColor = true;
            this.goCalc.Name = "goCalc";
            this.goCalc.Location = new System.Drawing.Point(134, 352);
            this.goCalc.Size = new System.Drawing.Size(236, 40);
            this.goCalc.TabIndex = 5;
            this.goCalc.Text = "تحويل العملات";
            this.goCalc.UseVisualStyleBackColor = true;
            this.goPrices.Click += new System.EventHandler(this.goPrices_Click);
            this.goCalc.Click += new System.EventHandler(this.goCalc_Click);
            this.Controls.Add(this.goCalc);
            this.Controls.Add(this.goPrices);
            this.Controls.Add(this.summary);
            this.Controls.Add(this.update);
            this.Controls.Add(this.welcome);
            this.Controls.Add(this.title);
            ((System.ComponentModel.ISupportInitialize)(this.summary)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
