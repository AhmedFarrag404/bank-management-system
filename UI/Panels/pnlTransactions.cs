using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BankSystemWinForms.Core;
using BankSystemWinForms.UI.Dialogs;
using BankSystemWinForms.UI;

namespace BankSystemWinForms.UI.Panels
{
    public class pnlTransactions : Panel
    {
        private DataGridView _grid;
        private Label _lblCount;
        private Label _lblTotalBalances;

        private TextBox _txtFilterAccount;
        private TextBox _txtFilterUser;
        private ComboBox _cmbFilterType;
        private DateTimePicker _dtpFrom;
        private DateTimePicker _dtpTo;
        private CheckBox _chkUseDateRange;

        public pnlTransactions()
        {
            BuildUi();
            LoadData();
        }

        private void BuildUi()
        {
            BackColor = Theme.Background;

            // ---- Header with actions ----
            var header = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 70, FlowDirection = FlowDirection.LeftToRight };
            var title = UiFactory.MakeTitle("Transactions");
            title.Margin = new Padding(0, 0, 24, 0);

            var btnDeposit = UiFactory.SuccessButton("Deposit", 110);
            btnDeposit.Margin = new Padding(0, 4, 8, 0);
            btnDeposit.Click += (s, e) => { using var dlg = new frmDeposit(); if (dlg.ShowDialog() == DialogResult.OK) LoadData(); };

            var btnWithdraw = UiFactory.DangerButton("Withdraw", 110);
            btnWithdraw.Margin = new Padding(0, 4, 8, 0);
            btnWithdraw.Click += (s, e) => { using var dlg = new frmWithdraw(); if (dlg.ShowDialog() == DialogResult.OK) LoadData(); };

            var btnTransfer = UiFactory.PrimaryButton("Transfer", 110);
            btnTransfer.Margin = new Padding(0, 4, 8, 0);
            btnTransfer.Click += (s, e) => { using var dlg = new frmTransfer(); if (dlg.ShowDialog() == DialogResult.OK) LoadData(); };

            var btnRefresh = UiFactory.GhostButton("Refresh", 100);
            btnRefresh.Margin = new Padding(0, 4, 0, 0);
            btnRefresh.Click += (s, e) => LoadData();

            header.Controls.Add(title);
            header.Controls.Add(btnDeposit);
            header.Controls.Add(btnWithdraw);
            header.Controls.Add(btnTransfer);
            header.Controls.Add(btnRefresh);

            // ---- Total balances strip ----
            _lblTotalBalances = new Label
            {
                Dock = DockStyle.Top,
                Height = 30,
                Font = Theme.FontBold,
                ForeColor = Theme.Success,
                TextAlign = ContentAlignment.MiddleLeft
            };

            // ---- Filters ----
            var filterBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 60, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(0, 6, 0, 6) };

            _txtFilterAccount = UiFactory.MakeTextBox(140);
            _txtFilterAccount.Margin = new Padding(0, 6, 8, 0);
            _txtFilterAccount.PlaceholderText_Compat("Account #");
            _txtFilterAccount.TextChanged += (s, e) => ApplyFilter();

            _txtFilterUser = UiFactory.MakeTextBox(120);
            _txtFilterUser.Margin = new Padding(0, 6, 8, 0);
            _txtFilterUser.PlaceholderText_Compat("Username");
            _txtFilterUser.TextChanged += (s, e) => ApplyFilter();

            _cmbFilterType = new ComboBox { Width = 130, DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.FontRegular, Margin = new Padding(0, 6, 8, 0) };
            _cmbFilterType.Items.AddRange(new object[] { "All Types", "Deposit", "Withdraw", "Transfer" });
            _cmbFilterType.SelectedIndex = 0;
            _cmbFilterType.SelectedIndexChanged += (s, e) => ApplyFilter();

            _chkUseDateRange = new CheckBox { Text = "Filter by date:", AutoSize = true, Font = Theme.FontRegular, Margin = new Padding(0, 10, 6, 0) };
            _chkUseDateRange.CheckedChanged += (s, e) => ApplyFilter();

            _dtpFrom = new DateTimePicker { Width = 120, Format = DateTimePickerFormat.Short, Margin = new Padding(0, 6, 6, 0) };
            _dtpFrom.ValueChanged += (s, e) => ApplyFilter();

            var lblTo = UiFactory.MakeLabel("to");
            lblTo.Margin = new Padding(0, 10, 6, 0);

            _dtpTo = new DateTimePicker { Width = 120, Format = DateTimePickerFormat.Short, Margin = new Padding(0, 6, 8, 0) };
            _dtpTo.ValueChanged += (s, e) => ApplyFilter();

            var btnClear = UiFactory.GhostButton("Clear Filters", 110);
            btnClear.Margin = new Padding(0, 4, 0, 0);
            btnClear.Click += (s, e) => ClearFilters();

            filterBar.Controls.Add(_txtFilterAccount);
            filterBar.Controls.Add(_txtFilterUser);
            filterBar.Controls.Add(_cmbFilterType);
            filterBar.Controls.Add(_chkUseDateRange);
            filterBar.Controls.Add(_dtpFrom);
            filterBar.Controls.Add(lblTo);
            filterBar.Controls.Add(_dtpTo);
            filterBar.Controls.Add(btnClear);

            _lblCount = UiFactory.MakeSubTitle("");
            _lblCount.Dock = DockStyle.Top;
            _lblCount.Padding = new Padding(0, 0, 0, 8);

            var card = UiFactory.MakeCard();
            card.Dock = DockStyle.Fill;
            _grid = UiFactory.MakeGrid();
            card.Controls.Add(_grid);

            Controls.Add(card);
            Controls.Add(_lblCount);
            Controls.Add(filterBar);
            Controls.Add(_lblTotalBalances);
            Controls.Add(header);
        }

        private void ClearFilters()
        {
            _txtFilterAccount.Clear();
            _txtFilterUser.Clear();
            _cmbFilterType.SelectedIndex = 0;
            _chkUseDateRange.Checked = false;
            ApplyFilter();
        }

        private void LoadData()
        {
            _lblTotalBalances.Text = "Total Balances: " + clsBankClient.GetTotalBalances().ToString("N2")
                + "  (" + clsUtil.NumberToText(clsBankClient.GetTotalBalances()) + ")";
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            var all = clsBankClient.GetTransactionsLogList().AsEnumerable();

            string accFilter = _txtFilterAccount.Text.Trim();
            if (!string.IsNullOrEmpty(accFilter))
                all = all.Where(r => r.SourceAccountNumber.Contains(accFilter) || r.DestinationAccountNumber.Contains(accFilter));

            string userFilter = _txtFilterUser.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(userFilter))
                all = all.Where(r => r.UserName.ToLower().Contains(userFilter));

            if (_cmbFilterType.SelectedIndex > 0)
                all = all.Where(r => r.TransactionType == _cmbFilterType.SelectedItem.ToString());

            if (_chkUseDateRange.Checked)
            {
                var from = clsDate.FromDateTime(_dtpFrom.Value);
                var to = clsDate.FromDateTime(_dtpTo.Value);
                all = all.Where(r =>
                {
                    string dateOnly = r.DateTime.Substring(0, r.DateTime.IndexOf(" - "));
                    return clsDate.IsDateBetweenDates(new clsDate(dateOnly), from, to);
                });
            }

            var rows = all
                .Reverse()
                .Select(r => new
                {
                    r.DateTime,
                    Type = r.TransactionType,
                    From = r.SourceAccountNumber,
                    To = r.DestinationAccountNumber,
                    r.Amount,
                    SourceBalance = r.SourceBalanceAfter,
                    DestBalance = r.DestinationBalanceAfter == -1 ? (object)"-" : r.DestinationBalanceAfter,
                    r.UserName
                })
                .ToList();

            _grid.DataSource = rows;
            _lblCount.Text = $"{rows.Count} transaction(s)";
        }
    }
}
