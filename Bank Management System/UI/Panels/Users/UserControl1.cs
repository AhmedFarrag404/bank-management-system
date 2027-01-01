using Bank_Management_System.UI.Dialogs.Clients;
using Bank_Management_System.UI.Dialogs.Users;
using BankBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Principal;
using System.Text;
using System.Windows.Forms;

namespace Bank_Management_System.UI.Panels.Users
{
    public partial class UserControl1 : UserControl
    {
        private DataTable _dtUsers;
        public UserControl1()
        {
            InitializeComponent();
        }
        private void _Filter()
        {
            if (_dtUsers == null) return;

            string text = txtSearch.Text.Trim()
                .Replace("[", "[[]").Replace("%", "[%]")
                .Replace("*", "[*]").Replace("'", "''");

            _dtUsers.DefaultView.RowFilter = text == ""
                ? ""
                : $"FullName LIKE '{text}%' OR UserName LIKE '{text}%'";
            lblUserCount.Text = _dtUsers.DefaultView.Count.ToString();
        }
        private void _LoadUsers()
        {
            _dtUsers = clsUser.GetAllUsers();
            dgvAllUsers.DataSource = _dtUsers;
            _Filter();
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _Filter();
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            _LoadUsers();
        }
        private string _GetSelectedUserName()
        {
            if (dgvAllUsers.CurrentRow == null) return null;
            return dgvAllUsers.CurrentRow.Cells["UserName"].Value?.ToString();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            string UserName = _GetSelectedUserName();
            if (UserName == null)
            {
                MessageBox.Show("Select a User first.", "Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (UserName == clsGlobal.CurrentUser.UserName)
            {
                MessageBox.Show("You Cannot Delete the Account You're Currently Logged in with", "Not Allowed", MessageBoxButtons.OK);
                return;
            }
            clsUser target = clsUser.Find(UserName);
            if (target != null && target.Permissions == -1 && clsGlobal.CurrentUser.Permissions != -1)
            {
                MessageBox.Show("Only a full access user can delete this account.");
                return;
            }
            string name = dgvAllUsers.CurrentRow.Cells["FullName"].Value.ToString();
            if (MessageBox.Show($"Delete User {name} (UserName: {UserName})?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            if (!clsUser.DeleteUser(UserName))
                MessageBox.Show("Could not delete this User. They may have transactions or log records linked to them.",
                    "Delete", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _LoadUsers();

        }
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            using Form frm = new frmAddEditUser(frmAddEditUser.UserFormMode.Add);
            frm.ShowDialog();
            _LoadUsers();
        }
        private void _OpenEdit()
        {
            string UserName = _GetSelectedUserName();
            if (UserName == null)
            {
                MessageBox.Show("Select a User first.", "Edit",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            clsUser User = clsUser.Find(UserName);
            if (User == null)
            {
                MessageBox.Show("This User no longer exists.");
                _LoadUsers();
                return;
            }
            using Form frm = new frmAddEditUser(frmAddEditUser.UserFormMode.Edit,User);
            frm.ShowDialog(this);
            _LoadUsers();
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            _OpenEdit();
        }
        private void dgvAllUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _OpenEdit();
        }
        private void UserControl1_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            _LoadUsers();
        }

    }
}
