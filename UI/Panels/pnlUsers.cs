using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BankSystemWinForms.Core;
using BankSystemWinForms.UI.Dialogs;
using BankSystemWinForms.UI;

namespace BankSystemWinForms.UI.Panels
{
    public class pnlUsers : Panel
    {
        private DataGridView _grid;
        private TextBox _txtSearch;
        private Label _lblCount;

        private class UserRow
        {
            public string UserName { get; set; }
            public string FullName { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
            public string Permissions { get; set; }
        }

        public pnlUsers()
        {
            BuildUi();
            LoadData();
        }

        private void BuildUi()
        {
            BackColor = Theme.Background;

            var header = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 70, FlowDirection = FlowDirection.LeftToRight };
            var title = UiFactory.MakeTitle("Users");
            title.Margin = new Padding(0, 0, 24, 0);

            _txtSearch = UiFactory.MakeTextBox(240);
            _txtSearch.Margin = new Padding(0, 8, 12, 0);
            _txtSearch.PlaceholderText_Compat("Search by username or name...");
            _txtSearch.TextChanged += (s, e) => LoadData();

            var btnAdd = UiFactory.SuccessButton("+ Add User", 130);
            btnAdd.Margin = new Padding(0, 4, 8, 0);
            btnAdd.Click += (s, e) => OpenEditDialog(null);

            var btnEdit = UiFactory.PrimaryButton("Edit", 100);
            btnEdit.Margin = new Padding(0, 4, 8, 0);
            btnEdit.Click += (s, e) => EditSelected();

            var btnDelete = UiFactory.DangerButton("Delete", 100);
            btnDelete.Margin = new Padding(0, 4, 8, 0);
            btnDelete.Click += (s, e) => DeleteSelected();

            var btnRefresh = UiFactory.GhostButton("Refresh", 100);
            btnRefresh.Margin = new Padding(0, 4, 0, 0);
            btnRefresh.Click += (s, e) => LoadData();

            header.Controls.Add(title);
            header.Controls.Add(_txtSearch);
            header.Controls.Add(btnAdd);
            header.Controls.Add(btnEdit);
            header.Controls.Add(btnDelete);
            header.Controls.Add(btnRefresh);

            _lblCount = UiFactory.MakeSubTitle("");
            _lblCount.Dock = DockStyle.Top;
            _lblCount.Padding = new Padding(0, 0, 0, 8);

            var card = UiFactory.MakeCard();
            card.Dock = DockStyle.Fill;
            _grid = UiFactory.MakeGrid();
            _grid.CellDoubleClick += (s, e) => EditSelected();
            card.Controls.Add(_grid);

            Controls.Add(card);
            Controls.Add(_lblCount);
            Controls.Add(header);
        }

        private void LoadData()
        {
            var all = clsUser.GetUsersList();
            string filter = _txtSearch.Text.Trim().ToLower();

            var rows = all
                .Where(u => string.IsNullOrEmpty(filter)
                    || u.GetUserName().ToLower().Contains(filter)
                    || u.FullName().ToLower().Contains(filter))
                .Select(u => new UserRow
                {
                    UserName = u.GetUserName(),
                    FullName = u.FullName(),
                    Phone = u.getPhone(),
                    Email = u.getEmail(),
                    Permissions = u.GetPermissions() == (int)clsUser.enPermissions.eAll ? "Full Access" : u.GetPermissions().ToString()
                }).ToList();

            _grid.DataSource = rows;
            _lblCount.Text = $"{rows.Count} user(s)";
        }

        private clsUser GetSelectedUser()
        {
            if (_grid.CurrentRow == null) return null;
            var row = (UserRow)_grid.CurrentRow.DataBoundItem;
            return clsUser.Find(row.UserName);
        }

        private void EditSelected()
        {
            var user = GetSelectedUser();
            if (user == null)
            {
                MessageBox.Show("Please select a user first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            OpenEditDialog(user);
        }

        private void OpenEditDialog(clsUser user)
        {
            using var dlg = new frmUserEdit(user);
            if (dlg.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void DeleteSelected()
        {
            var user = GetSelectedUser();
            if (user == null)
            {
                MessageBox.Show("Please select a user first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (user.GetUserName() == AppSession.CurrentUser?.GetUserName())
            {
                MessageBox.Show("You cannot delete the account you're currently logged in with.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Delete user '{user.FullName()}' ({user.GetUserName()})?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                user.Delete();
                LoadData();
            }
        }
    }
}
