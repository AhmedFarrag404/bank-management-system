using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BankSystemWinForms.Core;
using BankSystemWinForms.UI.Dialogs;
using BankSystemWinForms.UI;

namespace BankSystemWinForms.UI.Panels
{
    public class pnlClients : Panel
    {
        private DataGridView _grid;
        private TextBox _txtSearch;
        private Label _lblCount;

        private class ClientRow
        {
            public string AccountNumber { get; set; }
            public string FullName { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
            public string PinCode { get; set; }
            public double Balance { get; set; }
        }

        public pnlClients()
        {
            BuildUi();
            LoadData();
        }

        private void BuildUi()
        {
            BackColor = Theme.Background;

            var header = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 70, FlowDirection = FlowDirection.LeftToRight };
            var title = UiFactory.MakeTitle("Clients");
            title.Margin = new Padding(0, 0, 24, 0);

            _txtSearch = UiFactory.MakeTextBox(240);
            _txtSearch.Margin = new Padding(0, 8, 12, 0);
            _txtSearch.PlaceholderText_Compat("Search by account number or name...");
            _txtSearch.TextChanged += (s, e) => LoadData();

            var btnAdd = UiFactory.SuccessButton("+ Add Client", 130);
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

            this.Controls.Add(card);
            this.Controls.Add(_lblCount);
            this.Controls.Add(header);
        }

        private void LoadData()
        {
            var all = clsBankClient.GetClientsList();
            string filter = _txtSearch.Text.Trim().ToLower();

            var rows = all
                .Where(c => string.IsNullOrEmpty(filter)
                    || c.AccountNumber().ToLower().Contains(filter)
                    || c.FullName().ToLower().Contains(filter))
                .Select(c => new ClientRow
                {
                    AccountNumber = c.AccountNumber(),
                    FullName = c.FullName(),
                    Phone = c.getPhone(),
                    Email = c.getEmail(),
                    PinCode = string.IsNullOrEmpty(c.GetPinCode()) ? "" : new string('•', c.GetPinCode().Length),
                    Balance = c.GetAccountBalance()
                }).ToList();

            _grid.DataSource = rows;
            if (_grid.Columns.Contains("Balance"))
                _grid.Columns["Balance"].DefaultCellStyle.Format = "N2";

            _lblCount.Text = $"{rows.Count} client(s)";
        }

        private clsBankClient GetSelectedClient()
        {
            if (_grid.CurrentRow == null) return null;
            var row = (ClientRow)_grid.CurrentRow.DataBoundItem;
            return clsBankClient.Find(row.AccountNumber);
        }

        private void EditSelected()
        {
            var client = GetSelectedClient();
            if (client == null)
            {
                MessageBox.Show("Please select a client first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            OpenEditDialog(client);
        }

        private void OpenEditDialog(clsBankClient client)
        {
            using var dlg = new frmClientEdit(client);
            if (dlg.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void DeleteSelected()
        {
            var client = GetSelectedClient();
            if (client == null)
            {
                MessageBox.Show("Please select a client first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Delete client '{client.FullName()}' (Account: {client.AccountNumber()})?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                client.Delete();
                LoadData();
            }
        }
    }
}
