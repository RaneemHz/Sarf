using System;
using System.Windows.Forms;

namespace Sarf
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            ActiveControl = user;
        }

        private void enter_Click(object sender, EventArgs e)
        {
            if (user.Text.Trim() == "Admin" && password.Text == "123")
            {
                DialogResult = DialogResult.OK;
                return;
            }
            warning.Text = "اسم المستخدم أو كلمة المرور غير صحيحة.";
            password.Clear();
            password.Focus();
        }
    }
}
