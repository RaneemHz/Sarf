namespace Sarf
{
    partial class Login
    {
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label labelUser;
        private System.Windows.Forms.TextBox user;
        private System.Windows.Forms.Label labelPass;
        private System.Windows.Forms.TextBox password;
        private System.Windows.Forms.Button enter;
        private System.Windows.Forms.Label warning;

        private void InitializeComponent()
        {
            this.title = new System.Windows.Forms.Label();
            this.labelUser = new System.Windows.Forms.Label();
            this.user = new System.Windows.Forms.TextBox();
            this.labelPass = new System.Windows.Forms.Label();
            this.password = new System.Windows.Forms.TextBox();
            this.enter = new System.Windows.Forms.Button();
            this.warning = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(428, 242);
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.Name = "Login";
            this.Text = "تسجيل الدخول";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.title.Name = "title";
            this.title.Location = new System.Drawing.Point(20, 14);
            this.title.Size = new System.Drawing.Size(388, 42);
            this.title.TabIndex = 0;
            this.title.Text = "نظام تحويل العملات";
            this.title.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.title.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.title.AutoEllipsis = true;
            this.labelUser.Name = "labelUser";
            this.labelUser.Location = new System.Drawing.Point(279, 69);
            this.labelUser.Size = new System.Drawing.Size(115, 28);
            this.labelUser.TabIndex = 1;
            this.labelUser.Text = "اسم المستخدم";
            this.labelUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelUser.AutoEllipsis = true;
            this.user.Name = "user";
            this.user.Location = new System.Drawing.Point(34, 69);
            this.user.Size = new System.Drawing.Size(231, 32);
            this.user.TabIndex = 2;
            this.user.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.user.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.user.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.labelPass.Name = "labelPass";
            this.labelPass.Location = new System.Drawing.Point(279, 111);
            this.labelPass.Size = new System.Drawing.Size(115, 28);
            this.labelPass.TabIndex = 3;
            this.labelPass.Text = "كلمة المرور";
            this.labelPass.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelPass.AutoEllipsis = true;
            this.password.Name = "password";
            this.password.Location = new System.Drawing.Point(34, 111);
            this.password.Size = new System.Drawing.Size(231, 32);
            this.password.TabIndex = 4;
            this.password.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.password.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.password.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.password.UseSystemPasswordChar = true;
            this.enter.Name = "enter";
            this.enter.Location = new System.Drawing.Point(34, 153);
            this.enter.Size = new System.Drawing.Size(231, 38);
            this.enter.TabIndex = 5;
            this.enter.Text = "تسجيل الدخول";
            this.enter.UseVisualStyleBackColor = true;
            this.warning.Name = "warning";
            this.warning.Location = new System.Drawing.Point(14, 197);
            this.warning.Size = new System.Drawing.Size(400, 35);
            this.warning.TabIndex = 6;
            this.warning.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.warning.ForeColor = System.Drawing.Color.FromArgb(172, 49, 77);
            this.warning.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.warning.AutoEllipsis = true;
            this.AcceptButton = this.enter;
            this.enter.Click += new System.EventHandler(this.enter_Click);
            this.Controls.Add(this.warning);
            this.Controls.Add(this.enter);
            this.Controls.Add(this.password);
            this.Controls.Add(this.labelPass);
            this.Controls.Add(this.user);
            this.Controls.Add(this.labelUser);
            this.Controls.Add(this.title);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
