using BankBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Bank_Management_System.UI.Dialogs.Transactions.Withdraw
{
    public partial class frmWithdraw : Form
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
            if (amount > _Client.Balance)
            {
                lblError.Text = "Insufficient balance. Available: " + _Client.Balance;
                return;
            }
            _Transaction.TranactionDateTime = DateTime.Now;
            _Transaction.TransactionType = "Withdraw";
            _Transaction.ClientID = _Client.ID;
            _Transaction.Amount = amount;
            _Transaction.UserID = clsGlobal.CurrentUser.ID;
            if (_Transaction.Withdraw())
            {
                MessageBox.Show($"Withdraw Successful.\nNew Balance:{_Client.Balance - amount}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                lblError.Text = "Could not save the transaction.";
            }
        }

        public frmWithdraw()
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

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            _SaveTransaction();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
