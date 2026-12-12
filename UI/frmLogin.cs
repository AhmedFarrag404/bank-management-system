using System;
using System.Drawing;
using System.Windows.Forms;
using BankSystemWinForms.Core;

namespace BankSystemWinForms.UI
{
    public class frmLogin : Form
    {
        private TextBox _txtUserName;
        private TextBox _txtPassword;
        private Label _lblError;
        private short _failedAttempts = 0;

        public clsUser LoggedInUser { get; private set; }

        public frmLogin()
        {
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Bank System - Login";
            Size = new Size(420, 480);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Theme.Background;

            var card = UiFactory.MakeCard();
            card.Size = new Size(340, 340);
            card.Location = new Point(40, 60);
            card.Anchor = AnchorStyles.None;

            var title = UiFactory.MakeTitle("Welcome Back");
            title.Location = new Point(20, 20);

            var subtitle = UiFactory.MakeSubTitle("Sign in to the Bank System");
            subtitle.Location = new Point(20, 55);

            var lblUser = UiFactory.MakeLabel("Username");
            lblUser.Location = new Point(20, 100);

            _txtUserName = UiFactory.MakeTextBox(280);
            _txtUserName.Location = new Point(20, 122);

            var lblPass = UiFactory.MakeLabel("Password");
            lblPass.Location = new Point(20, 160);

            _txtPassword = UiFactory.MakeTextBox(280);
            _txtPassword.Location = new Point(20, 182);
            _txtPassword.UseSystemPasswordChar = true;

            var btnLogin = UiFactory.PrimaryButton("Login", 280, 40);
            btnLogin.Location = new Point(20, 230);
            btnLogin.Click += BtnLogin_Click;

            _lblError = new Label
            {
                Location = new Point(20, 280),
                Size = new Size(280, 40),
                ForeColor = Theme.Danger,
                Font = Theme.FontRegular,
                Text = ""
            };

            card.Controls.Add(title);
            card.Controls.Add(subtitle);
            card.Controls.Add(lblUser);
            card.Controls.Add(_txtUserName);
            card.Controls.Add(lblPass);
            card.Controls.Add(_txtPassword);
            card.Controls.Add(btnLogin);
            card.Controls.Add(_lblError);

            Controls.Add(card);

            AcceptButton = btnLogin;
        }

        // avoid name clash with the Controls factory class

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (_failedAttempts >= 3)
            {
                _lblError.Text = "You are locked out after 3 failed attempts.";
                return;
            }

            var user = clsUser.Find(_txtUserName.Text.Trim(), _txtPassword.Text);
            if (user.IsEmpty())
            {
                _failedAttempts++;
                _lblError.Text = $"Invalid username/password. {3 - _failedAttempts} attempt(s) left.";
                _txtPassword.Clear();
                _txtPassword.Focus();
                return;
            }

            user.RegisterLogIn();
            LoggedInUser = user;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
