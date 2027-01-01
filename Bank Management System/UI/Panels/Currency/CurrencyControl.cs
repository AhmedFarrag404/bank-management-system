using Bank_Management_System.UI.Dialogs.Currencies;
using BankBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Bank_Management_System.UI.Panels
{
    public partial class CurrencyControl : UserControl
    {
        private DataTable _dtCurrencies;
        public CurrencyControl()
        {
            InitializeComponent();
        }
        private void _Filter()
        {
            if (_dtCurrencies == null) return;

            string text = txtSearch.Text.Trim()
                .Replace("[", "[[]").Replace("%", "[%]")
                .Replace("*", "[*]").Replace("'", "''");
            _dtCurrencies.DefaultView.RowFilter = text == ""
                ? ""
                : $"Code LIKE '{text}%' OR Name LIKE '{text}%'";
            lblCurrencyCount.Text = _dtCurrencies.DefaultView.Count.ToString();
        }
        private void _LoadCurrencies()
        {
            _dtCurrencies = clsCurrency.GetAllCurrencies();
            dgvAllCurrencies.DataSource = _dtCurrencies;
            dgvAllCurrencies.Columns["RatePerUSD"].DefaultCellStyle.Format = "0.########";
            _Filter();
        }
        private async void _UpdateLiveRates()
        {
            string originalText = btnRefreshLiveRate.Text;
            btnRefreshLiveRate.Enabled = false;
            btnCalculater.Enabled = false;
            btnRefreshLiveRate.Text = "Refreshing...";
            try
            {
                await clsCurrency.UpdateCurrenciesFromApi();
                if (IsDisposed) return;
                _LoadCurrencies(); // الأفضل تغيّر اسم الدالة إلى _LoadCurrencies
                lblLastUpdate.Text = "Live Rates Updated At " + DateTime.Now.ToString("g");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to update currency rates.\n" + ex.Message,
                    "Currency Update Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnRefreshLiveRate.Enabled = true;
                btnRefreshLiveRate.Text = originalText;
                btnCalculater.Enabled = true;
            }
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _Filter();
        }

        private void CurrencyControl_Load(object sender, EventArgs e)
        {
            _UpdateLiveRates();
            _LoadCurrencies();
        }

        private void btnRefreshLiveRate_Click(object sender, EventArgs e)
        {
            _UpdateLiveRates();
        }

        private void btnCalculater_Click(object sender, EventArgs e)
        {
            using Form frm = new frmCalulater();
            frm.ShowDialog();
        }
    }
}
