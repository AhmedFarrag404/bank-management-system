using System;
using System.Drawing;
using System.Windows.Forms;
using BankSystemWinForms.Core;

namespace BankSystemWinForms.UI.Dialogs
{
    public class frmWithdraw : Form
    {
        private TextBox _txtAccount, _txtAmount;
        private Label _lblClientInfo, _lblError;
        private clsBankClient _client;

        public frmWithdraw() { BuildUi(); }

        private void BuildUi()
        {
            Text = "Withdraw";
            Size = new Size(420, 380);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            BackColor = Theme.Background;

            var card = UiFactory.MakeCard();
            card.Location = new Point(20, 20);
            card.Size = new Size(360, 300);

            var title = UiFactory.MakeTitle("Withdraw");
            title.Location = new Point(20, 15);

            var lblAcc = UiFactory.MakeLabel("Account Number");
            lblAcc.Location = new Point(20, 60);
            _txtAccount = UiFactory.MakeTextBox(300);
            _txtAccount.Location = new Point(20, 82);
            _txtAccount.Leave += (s, e) => LoadClientInfo();

            _lblClientInfo = new Label { Location = new Point(20, 112), Size = new Size(300, 40), ForeColor = Theme.TextMuted, Font = Theme.FontRegular };

            var lblAmount = UiFactory.MakeLabel("Amount");
            lblAmount.Location = new Point(20, 160);
            _txtAmount = UiFactory.MakeTextBox(300);
            _txtAmount.Location = new Point(20, 182);

            _lblError = new Label { Location = new Point(20, 214), Size = new Size(300, 20), ForeColor = Theme.Danger, Font = Theme.FontRegular };

            var btnConfirm = UiFactory.DangerButton("Withdraw", 150);
            btnConfirm.Location = new Point(20, 245);
            btnConfirm.Click += BtnConfirm_Click;

            var btnCancel = UiFactory.GhostButton("Cancel", 150);
            btnCancel.Location = new Point(190, 245);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            card.Controls.Add(title);
            card.Controls.Add(lblAcc); card.Controls.Add(_txtAccount);
            card.Controls.Add(_lblClientInfo);
            card.Controls.Add(lblAmount); card.Controls.Add(_txtAmount);
            card.Controls.Add(_lblError);
            card.Controls.Add(btnConfirm);
            card.Controls.Add(btnCancel);

            Controls.Add(card);
            AcceptButton = btnConfirm;
        }

        private void LoadClientInfo()
        {
            string acc = _txtAccount.Text.Trim();
            if (string.IsNullOrEmpty(acc)) { _lblClientInfo.Text = ""; _client = null; return; }

            if (!clsBankClient.IsClientExist(acc))
            {
                _lblClientInfo.Text = "Client not found.";
                _lblClientInfo.ForeColor = Theme.Danger;
                _client = null;
                return;
            }

            _client = clsBankClient.Find(acc);
            _lblClientInfo.ForeColor = Theme.TextMuted;
            _lblClientInfo.Text = $"{_client.FullName()}\nCurrent Balance: {_client.GetAccountBalance():N2}";
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            _lblError.Text = "";
            LoadClientInfo();

            if (_client == null)
            {
                _lblError.Text = "Please enter a valid account number.";
                return;
            }
            if (!double.TryParse(_txtAmount.Text.Trim(), out double amount) || amount <= 0)
            {
                _lblError.Text = "Please enter a valid positive amount.";
                return;
            }
            if (amount > _client.GetAccountBalance())
            {
                _lblError.Text = $"Insufficient balance. Available: {_client.GetAccountBalance():N2}";
                return;
            }

            if (_client.Withdraw(amount))
            {
                _client.RegisterTransactionsLog(amount, AppSession.CurrentUser?.GetUserName() ?? "", "Withdraw");
                MessageBox.Show($"Withdraw successful.\nNew balance: {_client.GetAccountBalance():N2}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                _lblError.Text = "Withdraw failed. Insufficient balance.";
            }
        }
    }
}
