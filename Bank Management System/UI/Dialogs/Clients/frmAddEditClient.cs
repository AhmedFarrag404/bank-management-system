using BankBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Bank_Management_System.UI.Dialogs.Clients
{
    public partial class frmAddEditClient : Form
    {
        public enum ClientFormMode
        {
            Add,
            Edit,
        }
        private ClientFormMode _mode;
        private clsClient _Client;
        private void _SaveClient()
        {

            if (string.IsNullOrWhiteSpace(txtAccountNumber.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                lblError.Text = "You Must Enter all Fields";
                return;
            }
            if (txtPinCode.Text.Length != 4 || !txtPinCode.Text.All(char.IsAsciiDigit))
            {
                lblError.Text = "Enter a Valid Pincode four Numbers only";
                return;
            }

            if (!decimal.TryParse(txtBalance.Text, out decimal balance) || balance < 0)
            {
                lblError.Text = "Enter a valid balance.";
                txtBalance.Focus();
                return;
            }
            _Client.AccountNumber = txtAccountNumber.Text.Trim();
            _Client.FirstName = txtFirstName.Text.Trim();
            _Client.LastName = txtLastName.Text.Trim();
            _Client.Email = txtEmail.Text.Trim();
            _Client.Phone = txtPhone.Text.Trim();
            _Client.PinCode = txtPinCode.Text.Trim();
            _Client.Balance = balance;
            if (_Client.Save())
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                lblError.Text = "Could not save the client.";
            }

        }
        public frmAddEditClient(ClientFormMode Mode, clsClient Client = null)
        {
            InitializeComponent();
            _mode = Mode;
            _Client = Client;
            if (Mode == ClientFormMode.Add)
            {
                _Client = new clsClient();
                this.Text = "Add New Client";
                lblTitle.Text = "Add New Client";
                btnAddClient.Text = "Add Client";
            }
            else if (Mode == ClientFormMode.Edit && Client != null)
            {
                this.Text = "Edit Client";
                lblTitle.Text = "Edit Client";
                btnAddClient.Text = "Save Changes";
                txtAccountNumber.Text = Client.AccountNumber;
                txtAccountNumber.ReadOnly = true;
                txtBalance.ReadOnly = true;
                txtFirstName.Text = Client.FirstName;
                txtLastName.Text = Client.LastName;
                txtEmail.Text = Client.Email;
                txtPhone.Text = Client.Phone;
                txtPinCode.Text = Client.PinCode;
                txtBalance.Text = Client.Balance.ToString();
            }
        }

        private void btnAddClient_Click(object sender, EventArgs e)
        {
            if (_mode == ClientFormMode.Add)
            {
                if (clsClient.IsClientExist(txtAccountNumber.Text.Trim()))
                {
                    lblError.Text = "This account number is already used.";
                    txtAccountNumber.Focus();
                    return;
                }
            }
            _SaveClient();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
