using System;
using System.Drawing;
using System.Windows.Forms;
using BankSystemWinForms.Core;

namespace BankSystemWinForms.UI.Dialogs
{
    public class frmUserEdit : Form
    {
        private readonly clsUser _existingUser; // null => add mode
        private TextBox _txtUserName, _txtFirstName, _txtLastName, _txtEmail, _txtPhone, _txtPassword;
        private CheckBox _chkFullAccess;
        private CheckedListBox _clbPermissions;
        private Label _lblError;

        private static readonly (string Label, clsUser.enPermissions Perm)[] AllPermissions =
        {
            ("List Clients", clsUser.enPermissions.pListClients),
            ("Add New Client", clsUser.enPermissions.pAddNewClient),
            ("Delete Client", clsUser.enPermissions.pDeleteClient),
            ("Update Clients", clsUser.enPermissions.pUpdateClients),
            ("Find Client", clsUser.enPermissions.pFindClient),
            ("Transactions", clsUser.enPermissions.pTranactions),
            ("Manage Users", clsUser.enPermissions.pManageUsers),
            ("Show Login Register", clsUser.enPermissions.pShowLogInRegister),
            ("Currency Exchange", clsUser.enPermissions.pCurrencyExchange),
        };

        public frmUserEdit(clsUser user)
        {
            _existingUser = user;
            BuildUi();
            if (_existingUser != null) FillFromExisting();
        }

        private void BuildUi()
        {
            bool isEdit = _existingUser != null;
            Text = isEdit ? "Edit User" : "Add New User";
            Size = new Size(520, 640);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            BackColor = Theme.Background;

            var card = UiFactory.MakeCard();
            card.Location = new Point(20, 20);
            card.Size = new Size(460, 560);

            var title = UiFactory.MakeTitle(isEdit ? "Edit User" : "Add New User");
            title.Location = new Point(20, 15);

            int y = 60, gap = 50;

            var lblUserName = UiFactory.MakeLabel("Username");
            lblUserName.Location = new Point(20, y);
            _txtUserName = UiFactory.MakeTextBox(200);
            _txtUserName.Location = new Point(20, y + 20);
            _txtUserName.Enabled = !isEdit;

            var lblPassword = UiFactory.MakeLabel("Password");
            lblPassword.Location = new Point(240, y);
            _txtPassword = UiFactory.MakeTextBox(180);
            _txtPassword.Location = new Point(240, y + 20);
            _txtPassword.UseSystemPasswordChar = true;
            y += gap;

            var lblFirst = UiFactory.MakeLabel("First Name");
            lblFirst.Location = new Point(20, y);
            _txtFirstName = UiFactory.MakeTextBox(400);
            _txtFirstName.Location = new Point(20, y + 20);
            y += gap;

            var lblLast = UiFactory.MakeLabel("Last Name");
            lblLast.Location = new Point(20, y);
            _txtLastName = UiFactory.MakeTextBox(400);
            _txtLastName.Location = new Point(20, y + 20);
            y += gap;

            var lblEmail = UiFactory.MakeLabel("Email");
            lblEmail.Location = new Point(20, y);
            _txtEmail = UiFactory.MakeTextBox(400);
            _txtEmail.Location = new Point(20, y + 20);
            y += gap;

            var lblPhone = UiFactory.MakeLabel("Phone");
            lblPhone.Location = new Point(20, y);
            _txtPhone = UiFactory.MakeTextBox(400);
            _txtPhone.Location = new Point(20, y + 20);
            y += gap;

            var lblPerm = UiFactory.MakeLabel("Permissions", bold: true);
            lblPerm.Location = new Point(20, y);
            y += 24;

            _chkFullAccess = new CheckBox { Text = "Full Access (Admin)", Location = new Point(20, y), AutoSize = true, Font = Theme.FontBold };
            _chkFullAccess.CheckedChanged += (s, e) => _clbPermissions.Enabled = !_chkFullAccess.Checked;
            y += 26;

            _clbPermissions = new CheckedListBox
            {
                Location = new Point(20, y),
                Size = new Size(400, 150),
                CheckOnClick = true,
                Font = Theme.FontRegular,
                BorderStyle = BorderStyle.FixedSingle
            };
            foreach (var p in AllPermissions) _clbPermissions.Items.Add(p.Label);
            y += 160;

            _lblError = new Label { Location = new Point(20, y), Size = new Size(400, 20), ForeColor = Theme.Danger, Font = Theme.FontRegular };
            y += 26;

            var btnSave = UiFactory.SuccessButton(isEdit ? "Save Changes" : "Add User", 190);
            btnSave.Location = new Point(20, y);
            btnSave.Click += BtnSave_Click;

            var btnCancel = UiFactory.GhostButton("Cancel", 190);
            btnCancel.Location = new Point(230, y);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            card.Controls.Add(title);
            card.Controls.Add(lblUserName); card.Controls.Add(_txtUserName);
            card.Controls.Add(lblPassword); card.Controls.Add(_txtPassword);
            card.Controls.Add(lblFirst); card.Controls.Add(_txtFirstName);
            card.Controls.Add(lblLast); card.Controls.Add(_txtLastName);
            card.Controls.Add(lblEmail); card.Controls.Add(_txtEmail);
            card.Controls.Add(lblPhone); card.Controls.Add(_txtPhone);
            card.Controls.Add(lblPerm);
            card.Controls.Add(_chkFullAccess);
            card.Controls.Add(_clbPermissions);
            card.Controls.Add(_lblError);
            card.Controls.Add(btnSave);
            card.Controls.Add(btnCancel);

            Controls.Add(card);
            AcceptButton = btnSave;
        }

        private void FillFromExisting()
        {
            _txtUserName.Text = _existingUser.GetUserName();
            _txtPassword.Text = _existingUser.GetPassword();
            _txtFirstName.Text = _existingUser.getFirstName();
            _txtLastName.Text = _existingUser.getLastName();
            _txtEmail.Text = _existingUser.getEmail();
            _txtPhone.Text = _existingUser.getPhone();

            int perms = _existingUser.GetPermissions();
            if (perms == (int)clsUser.enPermissions.eAll)
            {
                _chkFullAccess.Checked = true;
            }
            else
            {
                for (int i = 0; i < AllPermissions.Length; i++)
                    _clbPermissions.SetItemChecked(i, ((int)AllPermissions[i].Perm & perms) == (int)AllPermissions[i].Perm);
            }
        }

        private int CollectPermissions()
        {
            if (_chkFullAccess.Checked) return (int)clsUser.enPermissions.eAll;

            int total = 0;
            for (int i = 0; i < AllPermissions.Length; i++)
                if (_clbPermissions.GetItemChecked(i)) total += (int)AllPermissions[i].Perm;
            return total;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            _lblError.Text = "";

            string userName = _txtUserName.Text.Trim();
            if (string.IsNullOrEmpty(userName))
            {
                _lblError.Text = "Username is required.";
                return;
            }
            if (string.IsNullOrEmpty(_txtPassword.Text))
            {
                _lblError.Text = "Password is required.";
                return;
            }

            clsUser user;
            bool isNew = _existingUser == null;

            if (isNew)
            {
                if (clsUser.IsUserExist(userName))
                {
                    _lblError.Text = "This username is already used.";
                    return;
                }
                user = clsUser.GetAddNewUserObject(userName);
            }
            else
            {
                user = _existingUser;
            }

            user.setFirstName(_txtFirstName.Text.Trim());
            user.setLastName(_txtLastName.Text.Trim());
            user.setEmail(_txtEmail.Text.Trim());
            user.setPhone(_txtPhone.Text.Trim());
            user.SetPassword(_txtPassword.Text);
            user.SetPermissions(CollectPermissions());

            var result = user.Save();
            if (result == clsUser.enSaveResults.svSucceeded)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                _lblError.Text = "Could not save the user. Please try again.";
            }
        }
    }
}
