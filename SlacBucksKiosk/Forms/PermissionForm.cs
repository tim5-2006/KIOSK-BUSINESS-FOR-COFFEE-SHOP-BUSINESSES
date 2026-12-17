using System;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public partial class PermissionForm : Form
    {
        private bool loading;

        public PermissionForm()
        {
            InitializeComponent();
        }

        private void PermissionForm_Load(object sender, EventArgs e)
        {
            AdminNav.ApplyHeader(this, picLogo, lblShopName, lblPageTitle, lblUser);
            picUsers.Image = Icons.Users(100);
            picAdmin.Image = Icons.AdminUser(100);

            loading = true;
            tglUserPermission.Checked = DataStore.Settings.KioskEnabled;
            tglAdminPermission.Checked = DataStore.Settings.AdminPermission;
            loading = false;

            tglUserPermission.Enabled = Session.CanEdit;
            tglAdminPermission.Enabled = Session.IsSuperAdmin;

            if (Session.IsSuperAdmin)
            {
                lblNote.Text = "You are signed in as Super Admin, so you can change both settings. Every change is saved right away and written to the audit log.";
            }
            else if (Session.CanEdit)
            {
                lblNote.Text = "Only the Super Admin can change the Admin permission. You can still turn customer ordering on or off.";
            }
            else
            {
                lblNote.Text = "Admin permission is turned off, so this page is view only. Ask the Super Admin to turn it back on.";
            }
            ShowStatus();
        }

        private void ShowStatus()
        {
            lblUserStatus.Text = tglUserPermission.Checked ? "Ordering ON" : "Ordering OFF";
            lblUserStatus.ForeColor = tglUserPermission.Checked ? Theme.Good : Theme.Warn;
            lblAdminStatus.Text = tglAdminPermission.Checked ? "Can Edit" : "View Only";
            lblAdminStatus.ForeColor = tglAdminPermission.Checked ? Theme.Good : Theme.Warn;
        }

        private void tglUserPermission_CheckedChanged(object sender, EventArgs e)
        {
            if (loading) return;
            DataStore.Settings.KioskEnabled = tglUserPermission.Checked;
            DataStore.SaveSettings();
            DataStore.Log(Session.UserName, "Customer ordering turned " + (tglUserPermission.Checked ? "ON" : "OFF"));
            ShowStatus();
        }

        private void tglAdminPermission_CheckedChanged(object sender, EventArgs e)
        {
            if (loading) return;
            if (!Session.IsSuperAdmin)
            {
                loading = true;
                tglAdminPermission.Checked = DataStore.Settings.AdminPermission;
                loading = false;
                return;
            }
            DataStore.Settings.AdminPermission = tglAdminPermission.Checked;
            DataStore.SaveSettings();
            DataStore.Log(Session.UserName, "Admin edit permission turned " + (tglAdminPermission.Checked ? "ON" : "OFF"));
            ShowStatus();
        }
    }
}
