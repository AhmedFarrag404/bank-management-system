using BankBusinessLayer;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Bank_Management_System.UI.Dialogs.Currencies
{
    public partial class frmCalulater : Form
    {
        private clsCurrency _FromCurrency;
        private clsCurrency _ToCurrency;
        private bool _Validation()
        {
            _FromCurrency = clsCurrency.Find(txtFromCurrency.Text.Trim());
            _ToCurrency = clsCurrency.Find(txtToCurrency.Text.Trim());
            if (string.IsNullOrEmpty(txtFromCurrency.Text))
            {
                lblError.Text = "Please enter Two valid Currency Code";
                lblFromCurrencyInfo.Text = "";
                return false;
            }
            if (string.IsNullOrEmpty(txtToCurrency.Text))
            {
                lblError.Text = "Please enter Two valid Currency Code";
                lblToCurrencyInfo.Text = "";
                return false;
            }
            if (_FromCurrency != null)
            {
                lblFromCurrencyInfo.Text= $"{_FromCurrency.Code} - Rate per USD: {_FromCurrency.RatePerUSD:0.########}";
                lblFromCurrencyInfo.ForeColor = Color.Gray;
            }
            else
            {
                lblFromCurrencyInfo.Text = "Currency Not Found";
                lblFromCurrencyInfo.ForeColor = Color.Red;
                lblError.Text = "Please enter Two valid Currency Code";
                return false;
            }
            if (_ToCurrency != null)
            {
                lblToCurrencyInfo.Text = $"{_ToCurrency.Code} - Rate per USD: {_ToCurrency.RatePerUSD:0.########}";
                lblToCurrencyInfo.ForeColor = Color.Gray;
            }
            else
            {
                lblToCurrencyInfo.Text = "Currency Not Found";
                lblToCurrencyInfo.ForeColor = Color.Red;
                lblError.Text = "Please enter Two valid Currency Code";
                return false;
            }
            if (string.Equals(_FromCurrency.Code, _ToCurrency.Code, StringComparison.OrdinalIgnoreCase))
            {
                lblError.Text = "You can't Convert to the same Currency";
                return false;
            }
            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0 || amount != Math.Round(amount, 7))
            {
                lblError.Text = "Please enter a valid positive amount";
                return false;
            }
            lblError.Text = "";
            return true;
        }
        private void _Convert()
        {
            decimal.TryParse(txtAmount.Text, out decimal amount);
            decimal result =(amount / _FromCurrency.RatePerUSD) * _ToCurrency.RatePerUSD;
            lblResult.Text =
                    $"{amount:0.########} {_FromCurrency.Code} = " +
                    $"{result:0.########} {_ToCurrency.Code}";
        }
        public frmCalulater()
        {
            InitializeComponent();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            if (_Validation())
                _Convert();
            else
                return;
        }

        private void txtFromCurrency_Leave(object sender, EventArgs e)
        {
            _FromCurrency = clsCurrency.Find(txtFromCurrency.Text.Trim());
            if (_FromCurrency != null)
            {
                lblFromCurrencyInfo.Text = $"{_FromCurrency.Code} - Rate per USD: {_FromCurrency.RatePerUSD:0.########}";
                lblFromCurrencyInfo.ForeColor = Color.Gray;
            }
            else
            {
                lblFromCurrencyInfo.Text = "Currency Not Found";
                lblFromCurrencyInfo.ForeColor = Color.Red;
            }
        }

        private void txtToCurrency_Leave(object sender, EventArgs e)
        {
            _ToCurrency = clsCurrency.Find(txtToCurrency.Text.Trim());
            if (_ToCurrency != null)
            {
                lblToCurrencyInfo.Text = $"{_ToCurrency.Code} - Rate per USD: {_ToCurrency.RatePerUSD:0.########}";
                lblToCurrencyInfo.ForeColor = Color.Gray;
            }
            else
            {
                lblToCurrencyInfo.Text = "Currency Not Found";
                lblToCurrencyInfo.ForeColor = Color.Red;
            }
        }
    }
}
