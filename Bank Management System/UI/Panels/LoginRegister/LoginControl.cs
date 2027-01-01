using BankBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Bank_Management_System.UI.Panels.LoginRegister
{
    public partial class LoginControl : UserControl
    {
        private DataTable _dtLogins;
        public LoginControl()
        {
            InitializeComponent();
        }
        private void _LoadLogins()
        {

            _dtLogins = clsLogins.GetAllLogins();
            dgvAllLogins.DataSource = _dtLogins;
            lblLoginsCount.Text = _dtLogins.DefaultView.Count.ToString();
        }
        private void LoginControl_Load(object sender, EventArgs e)
        {
            _LoadLogins();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            _LoadLogins();
        }

        private void dgvAllLogins_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvAllLogins.Columns[e.ColumnIndex].DataPropertyName == "Permissions" && e.Value is int value && value == -1)
            {
                e.Value = "Full Access";
                e.FormattingApplied = true;
            }
        }
    }
}
