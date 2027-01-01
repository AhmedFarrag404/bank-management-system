using BankBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Bank_Management_System.UI.Dialogs.Transactions
{
    public partial class frmDeposit : Form
    {
        private clsClient _Client;
        private clsTransaction _Transaction = new clsTransaction();
        private void _SaveTransaction()
        {
            _Client = clsClient.Find(txtAccountNumber.Text.Trim());
            if (string.IsNullOrEmpty(txtAccountNumber.Text))
            {
                lblError.Text = "Please enter a valid account number";
                lblClientInfo.Text = "";
                return;
            }
            if (_Client != null)
            {
                lblClientInfo.Text = _Client.FullName() + "\nCurrent Balance: " + _Client.Balance;
                lblClientInfo.ForeColor = Color.Gray;
            }
            else
            {
                lblClientInfo.Text = "Client Not Found";
                lblClientInfo.ForeColor = Color.Red;
                return;
            }
            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0 || amount != Math.Round(amount, 2))
            {
                lblError.Text = "Please enter a valid positive amount";
                return;
            }
            _Transaction.TranactionDateTime = DateTime.Now;
            _Transaction.TransactionType = "Deposit";
            _Transaction.ClientID = _Client.ID;
            _Transaction.Amount = amount;
            _Transaction.UserID = clsGlobal.CurrentUser.ID;
            if (_Transaction.Deposit())
            {
                MessageBox.Show($"Deposit Successful.\nNew Balance:{amount + _Client.Balance}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                lblError.Text = "Could not save the transaction.";
            }
        }
        public frmDeposit()
        {
            InitializeComponent();
        }
        private void txtAccountNumber_Leave(object sender, EventArgs e)
        {
            _Client = clsClient.Find(txtAccountNumber.Text.Trim());
            if (_Client != null)
            {
                lblClientInfo.Text = _Client.FullName() + "\nCurrent Balance: " + _Client.Balance;
                lblClientInfo.ForeColor = Color.Gray;
            }
            else
            {
                lblClientInfo.Text = "Client Not Found";
                lblClientInfo.ForeColor = Color.Red;
            }
        }
        private void btnDeposit_Click(object sender, EventArgs e)
        {
            _SaveTransaction();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
