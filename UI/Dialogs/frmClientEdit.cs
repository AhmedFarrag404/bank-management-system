using System;
using System.Drawing;
using System.Windows.Forms;
using BankSystemWinForms.Core;

namespace BankSystemWinForms.UI.Dialogs
{
    public class frmClientEdit : Form
    {
        private readonly clsBankClient _existingClient; // null => add mode
        private TextBox _txtAccountNumber, _txtFirstName, _txtLastName, _txtEmail, _txtPhone, _txtPin, _txtBalance;
        private Label _lblError;

        public frmClientEdit(clsBankClient client)
        {
            _existingClient = client;
            BuildUi();
            if (_existingClient != null) FillFromExisting();
        }

        private void BuildUi()
        {
            bool isEdit = _existingClient != null;
            Text = isEdit ? "Edit Client" : "Add New Client";
            Size = new Size(460, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            BackColor = Theme.Background;

            var card = UiFactory.MakeCard();
            card.Location = new Point(20, 20);
            card.Size = new Size(400, 440);

            var title = UiFactory.MakeTitle(isEdit ? "Edit Client" : "Add New Client");
            title.Location = new Point(20, 15);

            int y = 60;
            int gap = 52;

            var lblAcc = UiFactory.MakeLabel("Account Number");
            lblAcc.Location = new Point(20, y);
            _txtAccountNumber = UiFactory.MakeTextBox(340);
            _txtAccountNumber.Location = new Point(20, y + 20);
            _txtAccountNumber.Enabled = !isEdit;
            y += gap;

            var lblFirst = UiFactory.MakeLabel("First Name");
            lblFirst.Location = new Point(20, y);
            _txtFirstName = UiFactory.MakeTextBox(340);
            _txtFirstName.Location = new Point(20, y + 20);
            y += gap;

            var lblLast = UiFactory.MakeLabel("Last Name");
            lblLast.Location = new Point(20, y);
            _txtLastName = UiFactory.MakeTextBox(340);
            _txtLastName.Location = new Point(20, y + 20);
            y += gap;

            var lblEmail = UiFactory.MakeLabel("Email");
            lblEmail.Location = new Point(20, y);
            _txtEmail = UiFactory.MakeTextBox(340);
            _txtEmail.Location = new Point(20, y + 20);
            y += gap;

            var lblPhone = UiFactory.MakeLabel("Phone");
            lblPhone.Location = new Point(20, y);
            _txtPhone = UiFactory.MakeTextBox(340);
            _txtPhone.Location = new Point(20, y + 20);
            y += gap;

            var lblPin = UiFactory.MakeLabel("Pin Code");
            lblPin.Location = new Point(20, y);
            _txtPin = UiFactory.MakeTextBox(160);
            _txtPin.Location = new Point(20, y + 20);
            _txtPin.UseSystemPasswordChar = true;

            var lblBalance = UiFactory.MakeLabel("Balance");
            lblBalance.Location = new Point(200, y);
            _txtBalance = UiFactory.MakeTextBox(160);
            _txtBalance.Location = new Point(200, y + 20);
            y += gap;

            _lblError = new Label { Location = new Point(20, y), Size = new Size(340, 20), ForeColor = Theme.Danger, Font = Theme.FontRegular };
            y += 26;

            var btnSave = UiFactory.SuccessButton(isEdit ? "Save Changes" : "Add Client", 160);
            btnSave.Location = new Point(20, y);
            btnSave.Click += BtnSave_Click;

            var btnCancel = UiFactory.GhostButton("Cancel", 160);
            btnCancel.Location = new Point(200, y);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            card.Controls.Add(title);
            card.Controls.Add(lblAcc); card.Controls.Add(_txtAccountNumber);
            card.Controls.Add(lblFirst); card.Controls.Add(_txtFirstName);
            card.Controls.Add(lblLast); card.Controls.Add(_txtLastName);
            card.Controls.Add(lblEmail); card.Controls.Add(_txtEmail);
            card.Controls.Add(lblPhone); card.Controls.Add(_txtPhone);
            card.Controls.Add(lblPin); card.Controls.Add(_txtPin);
            card.Controls.Add(lblBalance); card.Controls.Add(_txtBalance);
            card.Controls.Add(_lblError);
            card.Controls.Add(btnSave);
            card.Controls.Add(btnCancel);

            Controls.Add(card);
            AcceptButton = btnSave;
        }

        private void FillFromExisting()
        {
            _txtAccountNumber.Text = _existingClient.AccountNumber();
            _txtFirstName.Text = _existingClient.getFirstName();
            _txtLastName.Text = _existingClient.getLastName();
            _txtEmail.Text = _existingClient.getEmail();
            _txtPhone.Text = _existingClient.getPhone();
            _txtPin.Text = _existingClient.GetPinCode();
            _txtBalance.Text = _existingClient.GetAccountBalance().ToString("0.##");
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            _lblError.Text = "";

            string accountNumber = _txtAccountNumber.Text.Trim();
            if (string.IsNullOrEmpty(accountNumber))
            {
                _lblError.Text = "Account number is required.";
                return;
            }
            if (!double.TryParse(_txtBalance.Text.Trim(), out double balance))
            {
                _lblError.Text = "Balance must be a valid number.";
                return;
            }

            clsBankClient client;
            bool isNew = _existingClient == null;

            if (isNew)
            {
                if (clsBankClient.IsClientExist(accountNumber))
                {
                    _lblError.Text = "This account number is already used.";
                    return;
                }
                client = clsBankClient.GetAddNewClientObject(accountNumber);
            }
            else
            {
                client = _existingClient;
            }

            client.setFirstName(_txtFirstName.Text.Trim());
            client.setLastName(_txtLastName.Text.Trim());
            client.setEmail(_txtEmail.Text.Trim());
            client.setPhone(_txtPhone.Text.Trim());
            client.setPinCode(_txtPin.Text.Trim());
            client.setAccountBalance(balance);

            var result = client.Save();
            if (result == clsBankClient.enSaveResults.svSucceeded)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                _lblError.Text = "Could not save the client. Please try again.";
            }
        }
    }
}
