using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public partial class SuperAdminForm : Form
    {
        private bool loading;
        private string pendingPhoto;

        public SuperAdminForm()
        {
            InitializeComponent();
            Theme.StyleGrid(dgvAccounts);
            Theme.StyleGrid(dgvMenu);
            Theme.StyleGrid(dgvAudit);

            dgvAccounts.Columns.Add("colUsername", "Username");
            dgvAccounts.Columns.Add("colFullName", "Full Name");
            dgvAccounts.Columns.Add("colRole", "Role");
            dgvAccounts.Columns.Add("colActive", "Status");

            dgvMenu.Columns.Add("colMenuName", "Item");
            dgvMenu.Columns.Add("colMenuPrice", "Price");
            dgvMenu.Columns.Add("colMenuAvailable", "Available");
            dgvMenu.Columns[0].FillWeight = 220;

            dgvAudit.Columns.Add("colAuditTime", "Date & Time");
            dgvAudit.Columns.Add("colAuditUser", "User");
            dgvAudit.Columns.Add("colAuditAction", "Action");
            dgvAudit.Columns[2].FillWeight = 300;
        }

        private void SuperAdminForm_Load(object sender, EventArgs e)
        {
            AdminNav.ApplyHeader(this, picLogo, lblShopName, lblPageTitle, lblUser);
            if (!Session.IsSuperAdmin)
            {
                BeginInvoke(new Action(delegate
                {
                    MessageBox.Show(this, "Only the Super Admin can open this page.", "Super Admin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    AdminNav.Go(this, "Dashboard");
                }));
                return;
            }

            loading = true;
            cboNewRole.Items.AddRange(new object[] { Roles.Admin, Roles.SuperAdmin });
            cboNewRole.SelectedIndex = 0;
            cboMenuFilter.Items.Add("All Categories");
            cboMenuFilter.Items.AddRange(Categories.All);
            cboMenuFilter.SelectedIndex = 0;
            cboMenuCategory.Items.AddRange(Categories.All);
            cboMenuCategory.SelectedIndex = 0;
            dtpAuditFrom.Value = DateTime.Today.AddDays(-30);
            dtpAuditTo.Value = DateTime.Today;
            loading = false;

            LoadAccounts();
            LoadMenuGrid(null);
            ClearMenuFields();
            LoadAudit();
            LoadBackups();
        }

        private Account SelectedAccount
        {
            get
            {
                if (dgvAccounts.SelectedRows.Count == 0) return null;
                return dgvAccounts.SelectedRows[0].Tag as Account;
            }
        }

        private void LoadAccounts()
        {
            dgvAccounts.Rows.Clear();
            foreach (Account a in DataStore.Accounts.OrderBy(a => a.Role).ThenBy(a => a.Username))
            {
                int index = dgvAccounts.Rows.Add(a.Username, a.FullName, a.Role, a.Active ? "Active" : "Disabled");
                dgvAccounts.Rows[index].Tag = a;
            }
            dgvAccounts.ClearSelection();
        }

        private Account RequireAccount()
        {
            Account account = SelectedAccount;
            if (account == null)
            {
                MessageBox.Show(this, "Please select an account in the table first.", "Accounts", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return account;
        }

        private int ActiveSuperAdmins()
        {
            return DataStore.Accounts.Count(a => a.Role == Roles.SuperAdmin && a.Active);
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            string username = txtNewUsername.Text.Trim();
            string fullName = txtNewFullName.Text.Trim();
            if (username.Length < 3 || username.Contains(" "))
            {
                MessageBox.Show(this, "The username must be at least 3 characters with no spaces.", "Create Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (fullName.Length == 0)
            {
                MessageBox.Show(this, "Please enter the full name.", "Create Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtNewPassword.Text.Length < 6)
            {
                MessageBox.Show(this, "The password must be at least 6 characters.", "Create Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (DataStore.FindAccount(username) != null)
            {
                MessageBox.Show(this, "The username \"" + username + "\" is already taken.", "Create Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Account account = new Account
            {
                Username = username,
                FullName = fullName,
                PasswordHash = DataStore.Hash(txtNewPassword.Text),
                Role = (string)cboNewRole.SelectedItem,
                Active = true
            };
            DataStore.Accounts.Add(account);
            DataStore.SaveAccounts();
            DataStore.Log(Session.UserName, "Created account " + username + " (" + account.Role + ")");
            txtNewUsername.Clear();
            txtNewFullName.Clear();
            txtNewPassword.Clear();
            LoadAccounts();
            MessageBox.Show(this, "Account created.", "Create Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            Account account = RequireAccount();
            if (account == null) return;
            if (txtNewPassword.Text.Length < 6)
            {
                MessageBox.Show(this, "Type the new password (at least 6 characters) in the Password box, then click Reset Password again.",
                    "Reset Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNewPassword.Focus();
                return;
            }
            DialogResult answer = MessageBox.Show(this, "Set a new password for " + account.Username + "?", "Reset Password",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;
            account.PasswordHash = DataStore.Hash(txtNewPassword.Text);
            DataStore.SaveAccounts();
            DataStore.Log(Session.UserName, "Reset the password of " + account.Username);
            txtNewPassword.Clear();
            MessageBox.Show(this, "Password updated.", "Reset Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            Account account = RequireAccount();
            if (account == null) return;
            if (account == Session.CurrentUser)
            {
                MessageBox.Show(this, "You can't disable your own account.", "Accounts", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (account.Active && account.Role == Roles.SuperAdmin && ActiveSuperAdmins() <= 1)
            {
                MessageBox.Show(this, "At least one Super Admin must stay active.", "Accounts", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            account.Active = !account.Active;
            DataStore.SaveAccounts();
            DataStore.Log(Session.UserName, (account.Active ? "Enabled" : "Disabled") + " account " + account.Username);
            LoadAccounts();
        }

        private void btnRemoveAccount_Click(object sender, EventArgs e)
        {
            Account account = RequireAccount();
            if (account == null) return;
            if (account == Session.CurrentUser)
            {
                MessageBox.Show(this, "You can't remove your own account.", "Accounts", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (account.Role == Roles.SuperAdmin && DataStore.Accounts.Count(a => a.Role == Roles.SuperAdmin) <= 1)
            {
                MessageBox.Show(this, "You can't remove the last Super Admin.", "Accounts", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult answer = MessageBox.Show(this, "Remove the account " + account.Username + "?", "Remove Account",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;
            DataStore.Accounts.Remove(account);
            DataStore.SaveAccounts();
            DataStore.Log(Session.UserName, "Removed account " + account.Username);
            LoadAccounts();
        }

        private MenuItem SelectedMenuItem
        {
            get
            {
                if (dgvMenu.SelectedRows.Count == 0) return null;
                return dgvMenu.SelectedRows[0].Tag as MenuItem;
            }
        }

        private void LoadMenuGrid(MenuItem keep)
        {
            string category = cboMenuFilter.SelectedIndex <= 0 ? null : (string)cboMenuFilter.SelectedItem;
            List<MenuItem> items = DataStore.Menu
                .Where(m => category == null || m.Category == category)
                .OrderBy(m => Array.IndexOf(Categories.All, m.Category))
                .ThenBy(m => m.Name)
                .ToList();

            loading = true;
            dgvMenu.Rows.Clear();
            foreach (MenuItem m in items)
            {
                string price = m.HasSizes ? Theme.MoneyShort(m.RegularPrice) + " / " + Theme.MoneyShort(m.UpsizePrice) : Theme.MoneyShort(m.RegularPrice);
                int index = dgvMenu.Rows.Add(m.Name, price, m.Available ? "Yes" : "No");
                dgvMenu.Rows[index].Tag = m;
            }
            dgvMenu.ClearSelection();
            if (keep != null)
            {
                foreach (DataGridViewRow row in dgvMenu.Rows)
                {
                    if (row.Tag == keep)
                    {
                        row.Selected = true;
                        dgvMenu.FirstDisplayedScrollingRowIndex = row.Index;
                        break;
                    }
                }
            }
            loading = false;
        }

        private void cboMenuFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!loading) LoadMenuGrid(SelectedMenuItem);
        }

        private void dgvMenu_SelectionChanged(object sender, EventArgs e)
        {
            if (loading) return;
            MenuItem item = SelectedMenuItem;
            if (item == null) return;
            loading = true;
            txtMenuName.Text = item.Name;
            cboMenuCategory.SelectedItem = item.Category;
            nudRegularPrice.Value = Math.Min(nudRegularPrice.Maximum, item.RegularPrice);
            nudUpsizePrice.Value = Math.Min(nudUpsizePrice.Maximum, item.UpsizePrice);
            chkHasSizes.Checked = item.HasSizes;
            chkAvailable.Checked = item.Available;
            txtMenuDescription.Text = item.Description;
            txtRecipe.Text = item.Recipe;
            nudUpsizePrice.Enabled = item.HasSizes;
            loading = false;
            pendingPhoto = null;
            ShowPhoto(item);
        }

        private void ShowPhoto(MenuItem item)
        {
            if (item == null && pendingPhoto != null)
            {
                picMenuPhoto.Image = Icons.LoadPreview(pendingPhoto, 152);
                lblPhotoInfo.Text = Path.GetFileName(pendingPhoto) + "\n(saved when you click Add New Item)";
                btnRemovePhoto.Enabled = true;
                return;
            }
            if (item == null)
            {
                picMenuPhoto.Image = null;
                lblPhotoInfo.Text = "No photo chosen. A new item uses a drawn picture unless you add one.";
                btnRemovePhoto.Enabled = false;
                return;
            }
            string path = Icons.PhotoPath(item.Name);
            picMenuPhoto.Image = Icons.Product(item, 152);
            lblPhotoInfo.Text = path == null ? "No photo yet. The kiosk shows a drawn picture." : "Photo: " + Path.GetFileName(path);
            btnRemovePhoto.Enabled = path != null;
        }

        private void btnChoosePhoto_Click(object sender, EventArgs e)
        {
            string file;
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Choose a photo for this menu item";
                dialog.Filter = "Images (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                file = dialog.FileName;
            }
            try
            {
                using (System.Drawing.Image test = Icons.LoadPreview(file, 16)) { }
            }
            catch (Exception)
            {
                MessageBox.Show(this, "That file could not be opened as a picture.", "Photo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MenuItem item = SelectedMenuItem;
            if (item == null)
            {
                pendingPhoto = file;
                ShowPhoto(null);
                return;
            }
            try
            {
                Icons.SavePhoto(item.Name, file);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "The photo could not be saved: " + ex.Message, "Photo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataStore.Log(Session.UserName, "Menu: new photo for " + item.Name);
            ShowPhoto(item);
        }

        private void btnRemovePhoto_Click(object sender, EventArgs e)
        {
            MenuItem item = SelectedMenuItem;
            if (item == null)
            {
                pendingPhoto = null;
                ShowPhoto(null);
                return;
            }
            if (Icons.PhotoPath(item.Name) == null) return;
            DialogResult answer = MessageBox.Show(this, "Remove the photo of " + item.Name + "? The kiosk will show a drawn picture instead.",
                "Remove Photo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;
            Icons.DeletePhoto(item.Name);
            DataStore.Log(Session.UserName, "Menu: removed photo of " + item.Name);
            ShowPhoto(item);
        }

        private void cboMenuCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading) return;
            bool drink = Categories.IsDrink((string)cboMenuCategory.SelectedItem);
            chkHasSizes.Checked = drink;
            chkHasSizes.Enabled = drink;
        }

        private void chkHasSizes_CheckedChanged(object sender, EventArgs e)
        {
            nudUpsizePrice.Enabled = chkHasSizes.Checked;
        }

        private void ClearMenuFields()
        {
            loading = true;
            dgvMenu.ClearSelection();
            txtMenuName.Clear();
            cboMenuCategory.SelectedIndex = 0;
            nudRegularPrice.Value = 0;
            nudUpsizePrice.Value = 0;
            chkHasSizes.Checked = true;
            chkHasSizes.Enabled = true;
            chkAvailable.Checked = true;
            txtMenuDescription.Clear();
            txtRecipe.Clear();
            loading = false;
            pendingPhoto = null;
            ShowPhoto(null);
        }

        private bool ReadMenuFields(MenuItem target, MenuItem existing)
        {
            string name = txtMenuName.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show(this, "Please enter the item name.", "Menu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            if (DataStore.Menu.Any(m => m != existing && string.Equals(m.Name, name, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(this, "There is already a menu item named \"" + name + "\".", "Menu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (nudRegularPrice.Value <= 0)
            {
                MessageBox.Show(this, "Please enter the price.", "Menu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            if (chkHasSizes.Checked && nudUpsizePrice.Value < nudRegularPrice.Value)
            {
                MessageBox.Show(this, "The upsize price should not be lower than the regular price.", "Menu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            string recipe = txtRecipe.Text.Replace("\r", "").Replace("\n", "").Trim();
            string recipeError = DataStore.RecipeError(recipe);
            if (recipeError != null)
            {
                MessageBox.Show(this, "Recipe problem: " + recipeError, "Menu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            target.Name = name;
            target.Category = (string)cboMenuCategory.SelectedItem;
            target.RegularPrice = nudRegularPrice.Value;
            target.HasSizes = chkHasSizes.Checked;
            target.UpsizePrice = chkHasSizes.Checked ? nudUpsizePrice.Value : nudRegularPrice.Value;
            target.Available = chkAvailable.Checked;
            target.Description = txtMenuDescription.Text.Trim();
            target.Recipe = recipe;
            return true;
        }

        private void btnAddMenu_Click(object sender, EventArgs e)
        {
            MenuItem item = new MenuItem();
            if (!ReadMenuFields(item, null)) return;
            item.Id = DataStore.NextMenuId();
            DataStore.Menu.Add(item);
            DataStore.SaveMenu();
            Icons.ClearCache();
            DataStore.Log(Session.UserName, "Menu: added " + item.Name + " (" + item.Category + ")");
            if (pendingPhoto != null)
            {
                try
                {
                    Icons.SavePhoto(item.Name, pendingPhoto);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "The item was added, but its photo could not be saved: " + ex.Message, "Photo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                pendingPhoto = null;
            }
            LoadMenuGrid(item);
            ShowPhoto(item);
        }

        private void btnUpdateMenu_Click(object sender, EventArgs e)
        {
            MenuItem item = SelectedMenuItem;
            if (item == null)
            {
                MessageBox.Show(this, "Select the item to change in the table first.", "Menu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string oldName = item.Name;
            if (!ReadMenuFields(item, item)) return;
            DataStore.SaveMenu();
            try
            {
                Icons.RenamePhoto(oldName, item.Name);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "The item was saved, but its photo could not be renamed: " + ex.Message, "Photo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            Icons.ClearCache();
            DataStore.Log(Session.UserName, "Menu: updated " + item.Name);
            LoadMenuGrid(item);
            ShowPhoto(item);
        }

        private void btnDeleteMenu_Click(object sender, EventArgs e)
        {
            MenuItem item = SelectedMenuItem;
            if (item == null)
            {
                MessageBox.Show(this, "Select the item to delete in the table first.", "Menu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult answer = MessageBox.Show(this, "Delete " + item.Name + " from the menu?\n\nIts photo is removed too. Past orders will still show it. To hide it for now, untick Available instead.",
                "Delete Item", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;
            DataStore.Menu.Remove(item);
            DataStore.SaveMenu();
            try
            {
                Icons.DeletePhoto(item.Name);
            }
            catch (Exception)
            {
            }
            Icons.ClearCache();
            DataStore.Log(Session.UserName, "Menu: deleted " + item.Name);
            LoadMenuGrid(null);
            ClearMenuFields();
        }

        private void btnClearMenu_Click(object sender, EventArgs e)
        {
            ClearMenuFields();
        }

        private void LoadAudit()
        {
            DateTime from = dtpAuditFrom.Value.Date;
            DateTime to = dtpAuditTo.Value.Date.AddDays(1);
            string search = txtAuditSearch.Text.Trim().ToLower();
            List<AuditEntry> entries = DataStore.Audit
                .Where(a => a.Time >= from && a.Time < to)
                .Where(a => search.Length == 0 || a.Username.ToLower().Contains(search) || a.Action.ToLower().Contains(search))
                .OrderByDescending(a => a.Time)
                .ToList();
            dgvAudit.Rows.Clear();
            foreach (AuditEntry entry in entries.Take(1000))
            {
                dgvAudit.Rows.Add(entry.Time.ToString("yyyy-MM-dd hh:mm:ss tt"), entry.Username, entry.Action);
            }
            lblAuditCount.Text = entries.Count + " entr" + (entries.Count == 1 ? "y" : "ies") + (entries.Count > 1000 ? " (showing the latest 1,000)" : "");
        }

        private void btnAuditSearch_Click(object sender, EventArgs e)
        {
            LoadAudit();
        }

        private void txtAuditSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            LoadAudit();
        }

        private void LoadBackups()
        {
            lstBackups.Items.Clear();
            foreach (string name in DataStore.ListBackups()) lstBackups.Items.Add(name);
            if (lstBackups.Items.Count == 0) lstBackups.Items.Add("(no backups yet)");
        }

        private void btnBackupNow_Click(object sender, EventArgs e)
        {
            string name = DataStore.Backup();
            DataStore.Log(Session.UserName, "Backup created: " + name);
            LoadBackups();
            MessageBox.Show(this, "Backup saved as " + name + ".", "Backup", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            string name = lstBackups.SelectedItem as string;
            if (name == null || name.StartsWith("("))
            {
                MessageBox.Show(this, "Please select a backup in the list first.", "Restore", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult answer = MessageBox.Show(this, "Restore the backup from " + name + "?\n\nAll current data will be replaced by the data in that backup.",
                "Restore", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            string me = Session.UserName;
            DataStore.Restore(name);
            DataStore.Log(me, "Restored backup " + name);

            Account account = DataStore.FindAccount(me);
            if (account == null || !account.Active || account.Role != Roles.SuperAdmin)
            {
                Session.CurrentUser = null;
                MessageBox.Show(this, "The data was restored. Your account is different in that backup, so please log in again.",
                    "Restore", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Nav.Open(new AdminLoginForm(), this);
                return;
            }
            Session.CurrentUser = account;
            MessageBox.Show(this, "The data was restored.", "Restore", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Nav.Open(new SuperAdminForm(), this);
        }

        private void btnOpenBackupFolder_Click(object sender, EventArgs e)
        {
            Directory.CreateDirectory(DataStore.BackupFolder);
            Process.Start("explorer.exe", "\"" + DataStore.BackupFolder + "\"");
        }

        private void btnClearOrders_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(this, "Delete ALL " + DataStore.Orders.Count.ToString("#,##0") + " orders?\n\nA backup will be made first.",
                "Clear All Orders", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;
            string backup = DataStore.Backup();
            DataStore.Orders.Clear();
            DataStore.SaveOrders();
            DataStore.Log(Session.UserName, "Cleared all orders (backup " + backup + ")");
            LoadBackups();
            MessageBox.Show(this, "All orders were cleared. Backup saved as " + backup + ".", "Clear All Orders", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
