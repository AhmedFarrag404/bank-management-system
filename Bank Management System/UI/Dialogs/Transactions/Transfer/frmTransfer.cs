using BankBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Bank_Management_System.UI.Dialogs.Transactions.Transfer
{
    public partial class frmTransfer : Form
    {
        private clsClient _Receiver;
        private clsClient _Sender;
        private clsTransaction _Transaction = new clsTransaction();
        private void _SaveTransaction()
        {
            _Sender = clsClient.Find(txtFromAccount.Text.Trim());
            _Receiver = clsClient.Find(txtToAccount.Text.Trim());
            if (string.IsNullOrEmpty(txtFromAccount.Text))
            {
                lblError.Text = "Please enter Two valid account numbers";
                lblFromClientInfo.Text = "";
                return;
            }
            if (string.IsNullOrEmpty(txtToAccount.Text))
            {
                lblError.Text = "Please enter Two valid account numbers";
                lblToClientInfo.Text = "";
                return;
            }
            if (_Sender != null)
            {
                lblFromClientInfo.Text = _Sender.FullName() + " - Balance: " + _Sender.Balance;
                lblFromClientInfo.ForeColor = Color.Gray;
            }
            else
            {
                lblFromClientInfo.Text = "Client Not Found";
                lblFromClientInfo.ForeColor = Color.Red;
                return;
            }
            if (_Receiver != null)
            {
                lblToClientInfo.Text = _Receiver.FullName() + " - Balance: " + _Receiver.Balance;
                lblToClientInfo.ForeColor = Color.Gray;
            }
            else
            {
                lblToClientInfo.Text = "Client Not Found";
                lblToClientInfo.ForeColor = Color.Red;
                return;
            }
            if (_Sender.ID == _Receiver.ID)
            {
                lblError.Text = "You can't transfer to the same account";
                return;
            }
            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0 || amount != Math.Round(amount, 2))
            {
                lblError.Text = "Please enter a valid positive amount";
                return;
            }
            if (amount > _Sender.Balance)
            {
                lblError.Text = "Insufficient balance. Available: " + _Sender.Balance;
                return;
            }
            _Transaction.TranactionDateTime = DateTime.Now;
            _Transaction.TransactionType = "Transfer";
            _Transaction.ClientID = _Sender.ID;
            _Transaction.ToClientID = _Receiver.ID;
            _Transaction.Amount = amount;
            _Transaction.UserID = clsGlobal.CurrentUser.ID;
            if (_Transaction.Transfere())
            {
                MessageBox.Show($"Transfer Successful.\n{_Sender.FullName()} new Balance:{_Sender.Balance - amount}\n{_Receiver.FullName()} new Balance:{_Receiver.Balance + amount}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                lblError.Text = "Could not save the transaction.";
            }
        }
        public frmTransfer()
        {
            InitializeComponent();
        }

        private void txtFromAccount_Leave(object sender, EventArgs e)
        {
            _Sender = clsClient.Find(txtFromAccount.Text.Trim());
            if (_Sender != null)
            {
                lblFromClientInfo.Text = _Sender.FullName() + " - Balance: " + _Sender.Balance;
                lblFromClientInfo.ForeColor = Color.Gray;
            }
            else
            {
                lblFromClientInfo.Text = "Client Not Found";
                lblFromClientInfo.ForeColor = Color.Red;
            }
        }

        private void txtToAccount_Leave(object sender, EventArgs e)
        {
            _Receiver = clsClient.Find(txtToAccount.Text.Trim());
            if (_Receiver != null)
            {
                lblToClientInfo.Text = _Receiver.FullName() + " - Balance: " + _Receiver.Balance;
                lblToClientInfo.ForeColor = Color.Gray;
            }
            else
            {
                lblToClientInfo.Text = "Client Not Found";
                lblToClientInfo.ForeColor = Color.Red;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            _SaveTransaction();
        }
    }
}
