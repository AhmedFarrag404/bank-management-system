using System;
using System.Drawing;
using System.Windows.Forms;
using BankSystemWinForms.Core;

namespace BankSystemWinForms.UI.Dialogs
{
    public class frmTransfer : Form
    {
        private TextBox _txtFromAccount, _txtToAccount, _txtAmount;
        private Label _lblFromInfo, _lblToInfo, _lblError;
        private clsBankClient _fromClient, _toClient;

        public frmTransfer() { BuildUi(); }

        private void BuildUi()
        {
            Text = "Transfer";
            Size = new Size(440, 500);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            BackColor = Theme.Background;

            var card = UiFactory.MakeCard();
            card.Location = new Point(20, 20);
            card.Size = new Size(380, 420);

            var title = UiFactory.MakeTitle("Transfer");
            title.Location = new Point(20, 15);

            var lblFrom = UiFactory.MakeLabel("From Account");
            lblFrom.Location = new Point(20, 60);
            _txtFromAccount = UiFactory.MakeTextBox(320);
            _txtFromAccount.Location = new Point(20, 82);
            _txtFromAccount.Leave += (s, e) => LoadFromInfo();

            _lblFromInfo = new Label { Location = new Point(20, 112), Size = new Size(320, 40), ForeColor = Theme.TextMuted, Font = Theme.FontRegular };

            var lblTo = UiFactory.MakeLabel("To Account");
            lblTo.Location = new Point(20, 160);
            _txtToAccount = UiFactory.MakeTextBox(320);
            _txtToAccount.Location = new Point(20, 182);
            _txtToAccount.Leave += (s, e) => LoadToInfo();

            _lblToInfo = new Label { Location = new Point(20, 212), Size = new Size(320, 40), ForeColor = Theme.TextMuted, Font = Theme.FontRegular };

            var lblAmount = UiFactory.MakeLabel("Amount");
            lblAmount.Location = new Point(20, 260);
            _txtAmount = UiFactory.MakeTextBox(320);
            _txtAmount.Location = new Point(20, 282);

            _lblError = new Label { Location = new Point(20, 314), Size = new Size(320, 30), ForeColor = Theme.Danger, Font = Theme.FontRegular };

            var btnConfirm = UiFactory.PrimaryButton("Transfer", 160);
            btnConfirm.Location = new Point(20, 355);
            btnConfirm.Click += BtnConfirm_Click;

            var btnCancel = UiFactory.GhostButton("Cancel", 160);
            btnCancel.Location = new Point(200, 355);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            card.Controls.Add(title);
            card.Controls.Add(lblFrom); card.Controls.Add(_txtFromAccount); card.Controls.Add(_lblFromInfo);
            card.Controls.Add(lblTo); card.Controls.Add(_txtToAccount); card.Controls.Add(_lblToInfo);
            card.Controls.Add(lblAmount); card.Controls.Add(_txtAmount);
            card.Controls.Add(_lblError);
            card.Controls.Add(btnConfirm);
            card.Controls.Add(btnCancel);

            Controls.Add(card);
            AcceptButton = btnConfirm;
        }

        private void LoadFromInfo()
        {
            string acc = _txtFromAccount.Text.Trim();
            if (string.IsNullOrEmpty(acc)) { _lblFromInfo.Text = ""; _fromClient = null; return; }

            if (!clsBankClient.IsClientExist(acc))
            {
                _lblFromInfo.Text = "Client not found.";
                _lblFromInfo.ForeColor = Theme.Danger;
                _fromClient = null;
                return;
            }
            _fromClient = clsBankClient.Find(acc);
            _lblFromInfo.ForeColor = Theme.TextMuted;
            _lblFromInfo.Text = $"{_fromClient.FullName()} - Balance: {_fromClient.GetAccountBalance():N2}";
        }

        private void LoadToInfo()
        {
            string acc = _txtToAccount.Text.Trim();
            if (string.IsNullOrEmpty(acc)) { _lblToInfo.Text = ""; _toClient = null; return; }

            if (!clsBankClient.IsClientExist(acc))
            {
                _lblToInfo.Text = "Client not found.";
                _lblToInfo.ForeColor = Theme.Danger;
                _toClient = null;
                return;
            }
            _toClient = clsBankClient.Find(acc);
            _lblToInfo.ForeColor = Theme.TextMuted;
            _lblToInfo.Text = $"{_toClient.FullName()} - Balance: {_toClient.GetAccountBalance():N2}";
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            _lblError.Text = "";
            LoadFromInfo();
            LoadToInfo();

            if (_fromClient == null || _toClient == null)
            {
                _lblError.Text = "Please enter two valid account numbers.";
                return;
            }
            if (_fromClient.AccountNumber() == _toClient.AccountNumber())
            {
                _lblError.Text = "You can't transfer to the same account.";
                return;
            }
            if (!double.TryParse(_txtAmount.Text.Trim(), out double amount) || amount <= 0)
            {
                _lblError.Text = "Please enter a valid positive amount.";
                return;
            }
            if (amount > _fromClient.GetAccountBalance())
            {
                _lblError.Text = $"Insufficient balance. Available: {_fromClient.GetAccountBalance():N2}";
                return;
            }

            if (_fromClient.Transfer(amount, _toClient, AppSession.CurrentUser?.GetUserName() ?? ""))
            {
                MessageBox.Show(
                    $"Transfer successful.\n{_fromClient.FullName()} new balance: {_fromClient.GetAccountBalance():N2}\n{_toClient.FullName()} new balance: {_toClient.GetAccountBalance():N2}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                _lblError.Text = "Transfer failed.";
            }
        }
    }
}
