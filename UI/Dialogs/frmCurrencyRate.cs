using System;
using System.Drawing;
using System.Windows.Forms;
using BankSystemWinForms.Core;

namespace BankSystemWinForms.UI.Dialogs
{
    public class frmCurrencyRate : Form
    {
        private readonly clsCurrency _currency;
        private TextBox _txtRate;
        private Label _lblError;

        public frmCurrencyRate(clsCurrency currency)
        {
            _currency = currency;
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Update Currency Rate";
            Size = new Size(400, 320);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            BackColor = Theme.Background;

            var card = UiFactory.MakeCard();
            card.Location = new Point(20, 20);
            card.Size = new Size(340, 240);

            var title = UiFactory.MakeTitle(_currency.CurrencyCode());
            title.Location = new Point(20, 15);

            var sub = UiFactory.MakeSubTitle($"{_currency.CurrencyName()} - {_currency.Country()}");
            sub.Location = new Point(20, 50);

            var lblCurrent = UiFactory.MakeLabel($"Current rate (1 USD = {_currency.Rate()} {_currency.CurrencyCode()})");
            lblCurrent.Location = new Point(20, 90);

            var lblNew = UiFactory.MakeLabel("New Rate");
            lblNew.Location = new Point(20, 120);
            _txtRate = UiFactory.MakeTextBox(280);
            _txtRate.Location = new Point(20, 142);
            _txtRate.Text = _currency.Rate().ToString();

            _lblError = new Label { Location = new Point(20, 172), Size = new Size(280, 20), ForeColor = Theme.Danger, Font = Theme.FontRegular };

            var btnSave = UiFactory.SuccessButton("Update", 130);
            btnSave.Location = new Point(20, 195);
            btnSave.Click += BtnSave_Click;

            var btnCancel = UiFactory.GhostButton("Cancel", 130);
            btnCancel.Location = new Point(170, 195);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            card.Controls.Add(title);
            card.Controls.Add(sub);
            card.Controls.Add(lblCurrent);
            card.Controls.Add(lblNew);
            card.Controls.Add(_txtRate);
            card.Controls.Add(_lblError);
            card.Controls.Add(btnSave);
            card.Controls.Add(btnCancel);

            Controls.Add(card);
            AcceptButton = btnSave;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!float.TryParse(_txtRate.Text.Trim(), out float rate) || rate <= 0)
            {
                _lblError.Text = "Please enter a valid positive rate.";
                return;
            }

            _currency.UpdateRate(rate);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
