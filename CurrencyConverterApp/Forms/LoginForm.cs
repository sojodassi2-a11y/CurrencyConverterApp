using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    public partial class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblError;

        public LoginForm()
        {
            InitializeComponent();
            BuildUi();
        }

        private void BuildUi()
        {
            this.Text = "تسجيل الدخول - محول العملات";
            this.Size = new Size(400, 260);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label lblTitle = new Label();
            lblTitle.Text = "تسجيل الدخول";
            lblTitle.Font = new Font("Tahoma", 14, FontStyle.Bold);
            lblTitle.Location = new Point(130, 20);
            lblTitle.AutoSize = true;

            Label lblUser = new Label();
            lblUser.Text = "اسم المستخدم:";
            lblUser.Location = new Point(250, 70);
            lblUser.AutoSize = true;

            txtUsername = new TextBox();
            txtUsername.Location = new Point(70, 67);
            txtUsername.Size = new Size(165, 25);

            Label lblPass = new Label();
            lblPass.Text = "كلمة المرور:";
            lblPass.Location = new Point(250, 110);
            lblPass.AutoSize = true;

            txtPassword = new TextBox();
            txtPassword.Location = new Point(70, 107);
            txtPassword.Size = new Size(165, 25);
            txtPassword.UseSystemPasswordChar = true;

            btnLogin = new Button();
            btnLogin.Text = "دخول";
            btnLogin.Location = new Point(140, 155);
            btnLogin.Size = new Size(110, 35);
            btnLogin.Click += BtnLogin_Click;

            lblError = new Label();
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(70, 198);
            lblError.Size = new Size(260, 25);
            lblError.TextAlign = ContentAlignment.MiddleCenter;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(lblError);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;

            if (user == "Admin" && pass == "123")
            {
                this.Hide();
                MainForm main = new MainForm();
                main.FormClosed += (s, args) => this.Close();
                main.Show();
            }
            else
            {
                lblError.Text = "اسم المستخدم أو كلمة المرور غير صحيحة";
            }
        }
    }
}