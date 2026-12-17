using System;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public partial class AdminLoginForm : Form
    {
        private int failedAttempts;
        private DateTime lockedUntil = DateTime.MinValue;

        public AdminLoginForm()
        {
            InitializeComponent();
            Theme.ApplyBackdrop(this);
            picLogo.Image = Icons.Logo(picLogo.Width, Theme.Tan, Theme.Dark);
        }

        private void AdminLoginForm_Load(object sender, EventArgs e)
        {
            Theme.ApplyBrand(lblShopName, lblTagline);
            Session.CurrentUser = null;
        }

        private void AdminLoginForm_Shown(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (DateTime.Now < lockedUntil)
            {
                int wait = (int)Math.Ceiling((lockedUntil - DateTime.Now).TotalSeconds);
                lblError.Text = "Too many failed attempts. Try again in " + wait + " seconds.";
                return;
            }

            string username = txtUsername.Text.Trim();
            if (username.Length == 0 || txtPassword.Text.Length == 0)
            {
                lblError.Text = "Please enter your username and password.";
                return;
            }

            Account account = DataStore.Authenticate(username, txtPassword.Text);
            if (account == null)
            {
                failedAttempts++;
                DataStore.Log(username, "Failed login attempt");
                if (failedAttempts >= 3)
                {
                    failedAttempts = 0;
                    lockedUntil = DateTime.Now.AddSeconds(30);
                    lblError.Text = "Too many failed attempts. Login is locked for 30 seconds.";
                }
                else
                {
                    lblError.Text = "Invalid username or password.";
                }
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            Session.CurrentUser = account;
            DataStore.Log(account.Username, "Logged in");
            Nav.Open(new AdminDashboardForm(), this);
        }

        private void lnkForgot_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show(this, "Please ask the Super Admin to reset your password from the Super Admin > Accounts page.",
                "Forgot Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBackToKiosk_Click(object sender, EventArgs e)
        {
            Nav.Open(new WelcomeForm(), this);
        }
    }
}
