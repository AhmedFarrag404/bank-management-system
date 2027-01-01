using Bank_Management_System.UI.Dialogs.Clients;
using BankBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Principal;
using System.Text;
using System.Windows.Forms;

namespace Bank_Management_System
{
    public partial class ClientControl : UserControl
    {
        private DataTable _dtClients;

        public ClientControl()
        {
            InitializeComponent();
        }
        private void _ApplyPermissions()
        {
            clsUser user = clsGlobal.CurrentUser;
            bool canViewClientList =
            user.HasPermission(enPermissions.ListClients) ||
            user.HasPermission(enPermissions.AddNewClient) ||
            user.HasPermission(enPermissions.UpdateClient) ||
            user.HasPermission(enPermissions.DeleteClient);
            txtSearch.Visible = canViewClientList;
            dgvAllClients.Visible = canViewClientList;
            btnRefresh.Visible = canViewClientList;
            lblClientCountLabel.Visible = canViewClientList;
            lblClientsCount.Visible = canViewClientList;
            lblAccessDenied.Text = "Access Denied! You don't have permission to view the client list.\r\nContact your Admin.";
            lblAccessDenied.Visible = !canViewClientList;
            btnAddClient.Visible = user.HasPermission(enPermissions.AddNewClient);
            btnDelete.Visible = user.HasPermission(enPermissions.DeleteClient);
            btnEdit.Visible = user.HasPermission(enPermissions.UpdateClient);
            if(canViewClientList)
                _LoadClients();
        }
        private void _Filter()
        {
            if (_dtClients == null) return;

            string text = txtSearch.Text.Trim()
                .Replace("[", "[[]").Replace("%", "[%]")
                .Replace("*", "[*]").Replace("'", "''");

            _dtClients.DefaultView.RowFilter = text == ""
                ? ""
                : $"FullName LIKE '{text}%' OR AccountNumber LIKE '{text}%'";
            lblClientsCount.Text = _dtClients.DefaultView.Count.ToString();
        }
        private void _LoadClients()
        {
            _dtClients = clsClient.GetAllClients();
            dgvAllClients.DataSource = _dtClients;
            _Filter();

        }
        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            _Filter();
        }
        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            _LoadClients();
        }
        private string _GetSelectedAccount()
        {
            if (dgvAllClients.CurrentRow == null) return null;
            return dgvAllClients.CurrentRow.Cells["AccountNumber"].Value?.ToString();
        }
        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.HasPermission(enPermissions.DeleteClient))
            {
                MessageBox.Show("You don't have permission to delete clients.");
                return;
            }
            string account = _GetSelectedAccount();
            if (account == null)
            {
                MessageBox.Show("Select a client first.", "Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string name = dgvAllClients.CurrentRow.Cells["FullName"].Value.ToString();
            if (MessageBox.Show($"Delete client {name} (Account: {account})?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            if (!clsClient.DeleteClient(account))
                MessageBox.Show("Could not delete this client. They may have transactions or log records linked to them.",
                    "Delete", MessageBoxButtons.OK, MessageBoxIcon.Error);

            _LoadClients();
        }
        private void dgvAllClients_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvAllClients.Columns[e.ColumnIndex].Name == "PinCode" && e.Value != null)
                e.Value = "••••";
        }
        private void btnAddClient_Click_1(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.HasPermission(enPermissions.AddNewClient))
            {
                MessageBox.Show("You don't have permission to Add clients.");
                return;
            }
            using Form frm = new frmAddEditClient(frmAddEditClient.ClientFormMode.Add);
            frm.ShowDialog(this);
            _LoadClients();
        }
        private void _OpenEdit()
        {
            if (!clsGlobal.CurrentUser.HasPermission(enPermissions.UpdateClient))
            {
                MessageBox.Show("You don't have permission to Update clients.");
                return;
            }
            string Account = _GetSelectedAccount();
            if (Account == null)
            {
                MessageBox.Show("Select a client first.", "Edit",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            clsClient client = clsClient.Find(Account);
            if (client == null)
            {
                MessageBox.Show("This client no longer exists.");
                _LoadClients();
                return;
            }
            using Form frm = new frmAddEditClient(frmAddEditClient.ClientFormMode.Edit, client);
            frm.ShowDialog(this);
            _LoadClients();
        }
        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            _OpenEdit();
        }
        private void dgvAllClients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!clsGlobal.CurrentUser.HasPermission(enPermissions.UpdateClient))
                return;
            if (e.RowIndex < 0) return;
            _OpenEdit();
        }
        private void ClientControl_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            _ApplyPermissions();

        }
        
    }
}
