using Bank_Management_System.UI.Dialogs.Transactions;
using Bank_Management_System.UI.Dialogs.Transactions.Transfer;
using Bank_Management_System.UI.Dialogs.Transactions.Withdraw;
using BankBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Bank_Management_System.UI.Panels.Transactions
{
    public partial class TransactionsControl : UserControl
    {
        private DataTable _dtTransactions;
        private DataTable _dtClients;
        private static string _Escape(string text)
        {
            return text.Trim()
                .Replace("[", "[[]").Replace("%", "[%]")
                .Replace("*", "[*]").Replace("'", "''");
        }
        private void _ApplyFilter()
        {
            if (_dtTransactions == null) return;

            var filters = new List<string>();

            string account = _Escape(_txtFilterAccount.Text);
            if (account != "")
                filters.Add($"([Account] LIKE '{account}%' OR [To Account] LIKE '{account}%')");

            string user = _Escape(_txtFilterUser.Text);
            if (user != "")
                filters.Add($"[UserName] LIKE '{user}%'");

            if (_cmbFilterType.SelectedIndex > 0)
                filters.Add($"[Type] = '{_cmbFilterType.SelectedItem}'");

            if (_chkUseDateRange.Checked)
            {
                var culture = System.Globalization.CultureInfo.InvariantCulture;
                string from = _dtpFrom.Value.Date.ToString("MM/dd/yyyy", culture);
                string to = _dtpTo.Value.Date.AddDays(1).ToString("MM/dd/yyyy", culture);
                filters.Add($"[DateTime] >= #{from}# AND [DateTime] < #{to}#");
            }

            _dtTransactions.DefaultView.RowFilter = string.Join(" AND ", filters);
            lblTransactionCount.Text = $"{_dtTransactions.DefaultView.Count} transaction(s)";
        }
        private string NumberToText(long Number)
        {

            if (Number == 0)
            {
                return "";
            }

            if (Number >= 1 && Number <= 19)
            {
                string[] arr = { "", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
                return arr[Number] + " ";

            }

            if (Number >= 20 && Number <= 99)
            {
                string[] arr = { "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };
                return arr[Number / 10] + " " + NumberToText(Number % 10);
            }

            if (Number >= 100 && Number <= 199)
            {
                return "One Hundred " + NumberToText(Number % 100);
            }

            if (Number >= 200 && Number <= 999)
            {
                return NumberToText(Number / 100) + "Hundred " + NumberToText(Number % 100);
            }

            if (Number >= 1000 && Number <= 1999)
            {
                return "One Thousand " + NumberToText(Number % 1000);
            }

            if (Number >= 2000 && Number <= 999999)
            {
                return NumberToText(Number / 1000) + "Thousand " + NumberToText(Number % 1000);
            }

            if (Number >= 1000000 && Number <= 1999999)
            {
                return "One Million " + NumberToText(Number % 1000000);
            }

            if (Number >= 2000000 && Number <= 999999999)
            {
                return NumberToText(Number / 1000000) + "Million " + NumberToText(Number % 1000000);
            }

            if (Number >= 1000000000 && Number <= 1999999999)
            {
                return "One Billion " + NumberToText(Number % 1000000000);
            }
            else
            {
                return NumberToText(Number / 1000000000) + "Billion " + NumberToText(Number % 1000000000);
            }
        }
        private string _SetLblTotalBalances()
        {
            if (_dtClients.Rows.Count == 0) return "0.00";
            return Convert.ToDecimal(_dtClients.Compute("SUM(Balance)", string.Empty)).ToString("N2") + "  (" +
                NumberToText(Convert.ToInt64(_dtClients.Compute("SUM(Balance)", string.Empty))) + " )";
        }
        private void _LoadTransactions()
        {
            _dtTransactions = clsTransaction.GettAllTransactions();
            _dtClients = clsClient.GetAllClients();
            _ApplyFilter();
            dgvAllTransactions.DataSource = _dtTransactions;
            dgvAllTransactions.Columns["DateTime"].DefaultCellStyle.Format = "dd'/'MM'/'yyyy - HH:mm:ss";
            dgvAllTransactions.Columns["Amount"].DefaultCellStyle.Format = "N2";
            dgvAllTransactions.Columns["Balance After"].DefaultCellStyle.Format = "N2";
            lblTotalBalances.Text = "Total Balances: " + _SetLblTotalBalances();
        }
        public TransactionsControl()
        {
            InitializeComponent();
        }
        private void TransactionsControl_Load(object sender, EventArgs e)
        {
            _cmbFilterType.SelectedIndex = 0;
            _LoadTransactions();
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            _LoadTransactions();
        }
        private void _txtFilterAccount_TextChanged(object sender, EventArgs e)
        {
            _ApplyFilter();
        }
        private void _txtFilterUser_TextChanged(object sender, EventArgs e)
        {
            _ApplyFilter();
        }
        private void _cmbFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            _ApplyFilter();
        }
        private void _chkUseDateRange_CheckedChanged(object sender, EventArgs e)
        {
            _ApplyFilter();
        }
        private void _dtpFrom_ValueChanged(object sender, EventArgs e)
        {
            _ApplyFilter();
        }
        private void _dtpTo_ValueChanged(object sender, EventArgs e)
        {
            _ApplyFilter();
        }
        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            _txtFilterAccount.Clear();
            _txtFilterUser.Clear();
            _cmbFilterType.SelectedIndex = 0;
            _chkUseDateRange.Checked = false;
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            using Form frm = new frmDeposit();
            frm.ShowDialog();
            _LoadTransactions();
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            using Form frm = new frmWithdraw();
            frm.ShowDialog();
            _LoadTransactions();
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            using Form frm = new frmTransfer();
            frm.ShowDialog();
            _LoadTransactions();
        }
    }
}
