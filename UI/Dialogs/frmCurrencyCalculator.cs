using System;
using System.Drawing;
using System.Windows.Forms;
using BankSystemWinForms.Core;

namespace BankSystemWinForms.UI.Dialogs
{
    public class frmCurrencyCalculator : Form
    {
        private TextBox _txtFromCode, _txtToCode, _txtAmount;
        private Label _lblResult, _lblError;

        public frmCurrencyCalculator()
        {
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Currency Calculator";
            Size = new Size(420, 420);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            BackColor = Theme.Background;

            var card = UiFactory.MakeCard();
            card.Location = new Point(20, 20);
            card.Size = new Size(360, 340);

            var title = UiFactory.MakeTitle("Currency Calculator");
            title.Location = new Point(20, 15);

            var lblFrom = UiFactory.MakeLabel("From Currency Code (e.g. EUR)");
            lblFrom.Location = new Point(20, 60);
            _txtFromCode = UiFactory.MakeTextBox(300);
            _txtFromCode.Location = new Point(20, 82);
            _txtFromCode.CharacterCasing = CharacterCasing.Upper;

            var lblTo = UiFactory.MakeLabel("To Currency Code (e.g. USD)");
            lblTo.Location = new Point(20, 120);
            _txtToCode = UiFactory.MakeTextBox(300);
            _txtToCode.Location = new Point(20, 142);
            _txtToCode.CharacterCasing = CharacterCasing.Upper;

            var lblAmount = UiFactory.MakeLabel("Amount");
            lblAmount.Location = new Point(20, 180);
            _txtAmount = UiFactory.MakeTextBox(300);
            _txtAmount.Location = new Point(20, 202);

            var btnConvert = UiFactory.PrimaryButton("Convert", 300, 38);
            btnConvert.Location = new Point(20, 240);
            btnConvert.Click += BtnConvert_Click;

            _lblResult = new Label
            {
                Location = new Point(20, 288),
                Size = new Size(300, 30),
                Font = Theme.FontBold,
                ForeColor = Theme.Success
            };
            _lblError = new Label
            {
                Location = new Point(20, 288),
                Size = new Size(300, 30),
                Font = Theme.FontRegular,
                ForeColor = Theme.Danger
            };

            card.Controls.Add(title);
            card.Controls.Add(lblFrom); card.Controls.Add(_txtFromCode);
            card.Controls.Add(lblTo); card.Controls.Add(_txtToCode);
            card.Controls.Add(lblAmount); card.Controls.Add(_txtAmount);
            card.Controls.Add(btnConvert);
            card.Controls.Add(_lblResult);
            card.Controls.Add(_lblError);

            Controls.Add(card);
            AcceptButton = btnConvert;
        }

        private void BtnConvert_Click(object sender, EventArgs e)
        {
            _lblResult.Text = "";
            _lblError.Text = "";

            string fromCode = _txtFromCode.Text.Trim();
            string toCode = _txtToCode.Text.Trim();

            if (!float.TryParse(_txtAmount.Text.Trim(), out float amount))
            {
                _lblError.Text = "Please enter a valid amount.";
                return;
            }
            if (!clsCurrency.IsCurrencyExist(fromCode))
            {
                _lblError.Text = $"Currency '{fromCode}' was not found.";
                return;
            }
            if (!clsCurrency.IsCurrencyExist(toCode))
            {
                _lblError.Text = $"Currency '{toCode}' was not found.";
                return;
            }

            var from = clsCurrency.FindByCode(fromCode);
            var to = clsCurrency.FindByCode(toCode);
            float converted = from.ConvertToOtherCurrency(amount, to);

            _lblResult.Text = $"{amount} {from.CurrencyCode()} = {converted:0.####} {to.CurrencyCode()}";
        }
    }
}
