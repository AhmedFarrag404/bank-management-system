using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BankSystemWinForms.Core;
using BankSystemWinForms.UI.Dialogs;
using BankSystemWinForms.UI;

namespace BankSystemWinForms.UI.Panels
{
    public class pnlCurrencies : Panel
    {
        private DataGridView _grid;
        private TextBox _txtSearch;
        private Label _lblCount;

        private class CurrencyRow
        {
            public string Country { get; set; }
            public string Code { get; set; }
            public string Name { get; set; }
            public float RatePerUSD { get; set; }
        }

        public pnlCurrencies()
        {
            BuildUi();
            LoadData();
        }

        private void BuildUi()
        {
            BackColor = Theme.Background;

            var header = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 70, FlowDirection = FlowDirection.LeftToRight };
            var title = UiFactory.MakeTitle("Currency Exchange");
            title.Margin = new Padding(0, 0, 24, 0);

            _txtSearch = UiFactory.MakeTextBox(220);
            _txtSearch.Margin = new Padding(0, 8, 12, 0);
            _txtSearch.PlaceholderText_Compat("Search by code or country...");
            _txtSearch.TextChanged += (s, e) => LoadData();

            var btnUpdateRate = UiFactory.PrimaryButton("Update Rate", 120);
            btnUpdateRate.Margin = new Padding(0, 4, 8, 0);
            btnUpdateRate.Click += (s, e) => UpdateSelectedRate();

            var btnCalculator = UiFactory.SuccessButton("Calculator", 120);
            btnCalculator.Margin = new Padding(0, 4, 8, 0);
            btnCalculator.Click += (s, e) => { using var dlg = new frmCurrencyCalculator(); dlg.ShowDialog(); };

            var btnRefresh = UiFactory.GhostButton("Refresh", 100);
            btnRefresh.Margin = new Padding(0, 4, 0, 0);
            btnRefresh.Click += (s, e) => LoadData();

            header.Controls.Add(title);
            header.Controls.Add(_txtSearch);
            header.Controls.Add(btnUpdateRate);
            header.Controls.Add(btnCalculator);
            header.Controls.Add(btnRefresh);

            _lblCount = UiFactory.MakeSubTitle("");
            _lblCount.Dock = DockStyle.Top;
            _lblCount.Padding = new Padding(0, 0, 0, 8);

            var card = UiFactory.MakeCard();
            card.Dock = DockStyle.Fill;
            _grid = UiFactory.MakeGrid();
            _grid.CellDoubleClick += (s, e) => UpdateSelectedRate();
            card.Controls.Add(_grid);

            Controls.Add(card);
            Controls.Add(_lblCount);
            Controls.Add(header);
        }

        private void LoadData()
        {
            var all = clsCurrency.GetCurrenciesList();
            string filter = _txtSearch.Text.Trim().ToLower();

            var rows = all
                .Where(c => string.IsNullOrEmpty(filter)
                    || c.CurrencyCode().ToLower().Contains(filter)
                    || c.Country().ToLower().Contains(filter))
                .Select(c => new CurrencyRow
                {
                    Country = c.Country(),
                    Code = c.CurrencyCode(),
                    Name = c.CurrencyName(),
                    RatePerUSD = c.Rate()
                }).ToList();

            _grid.DataSource = rows;
            _lblCount.Text = rows.Count == 1 ? "1 currency" : $"{rows.Count} currencies";
        }

        private void UpdateSelectedRate()
        {
            if (_grid.CurrentRow == null)
            {
                MessageBox.Show("Please select a currency first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var row = (CurrencyRow)_grid.CurrentRow.DataBoundItem;
            var currency = clsCurrency.FindByCode(row.Code);

            using var dlg = new frmCurrencyRate(currency);
            if (dlg.ShowDialog() == DialogResult.OK)
                LoadData();
        }
    }
}
