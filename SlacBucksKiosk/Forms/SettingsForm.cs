using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            AdminNav.ApplyHeader(this, picLogo, lblShopName, lblPageTitle, lblUser);

            AppSettings s = DataStore.Settings;
            txtShopName.Text = s.ShopName;
            txtTagline.Text = s.Tagline;
            nudResetSeconds.Value = Math.Max(nudResetSeconds.Minimum, Math.Min(nudResetSeconds.Maximum, s.ResetSeconds));
            chkAutoPrint.Checked = s.AutoPrint;

            grpShop.Enabled = Session.IsSuperAdmin;
            if (!Session.IsSuperAdmin) grpShop.Text = "Kiosk Settings (Super Admin only)";

            Account me = Session.CurrentUser;
            lblAccount.Text = me == null ? "" : "Signed in as " + me.FullName + " (" + me.Username + ")  •  " + me.Role;
            lblDataPath.Text = "Orders, menu, inventory, accounts and the audit log are saved as text files in:\n" + DataStore.DataFolder;
            lblImagesHint.Text = "To use a real photo for a menu item, put a .png or .jpg file in the Images folder named exactly like the item, " +
                                 "for example \"Caffe Misto.png\". Items without a photo use the drawn picture.";
        }

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            if (!Session.IsSuperAdmin) return;
            string name = txtShopName.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show(this, "The shop name can't be empty.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            AppSettings s = DataStore.Settings;
            s.ShopName = name;
            s.Tagline = txtTagline.Text.Trim();
            s.ResetSeconds = (int)nudResetSeconds.Value;
            s.AutoPrint = chkAutoPrint.Checked;
            DataStore.SaveSettings();
            DataStore.Log(Session.UserName, "Kiosk settings updated");
            AdminNav.ApplyHeader(this, picLogo, lblShopName, lblPageTitle, lblUser);
            MessageBox.Show(this, "Settings saved.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            Account me = Session.CurrentUser;
            if (me == null) return;
            if (me.PasswordHash != DataStore.Hash(txtCurrentPassword.Text))
            {
                MessageBox.Show(this, "Your current password is incorrect.", "Change Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtNewPassword.Text.Length < 6)
            {
                MessageBox.Show(this, "The new password must be at least 6 characters.", "Change Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show(this, "The new passwords do not match.", "Change Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            me.PasswordHash = DataStore.Hash(txtNewPassword.Text);
            DataStore.SaveAccounts();
            DataStore.Log(me.Username, "Changed own password");
            txtCurrentPassword.Clear();
            txtNewPassword.Clear();
            txtConfirmPassword.Clear();
            MessageBox.Show(this, "Your password was changed.", "Change Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnOpenDataFolder_Click(object sender, EventArgs e)
        {
            Directory.CreateDirectory(DataStore.DataFolder);
            Process.Start("explorer.exe", "\"" + DataStore.DataFolder + "\"");
        }
    }
}
