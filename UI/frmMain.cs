using System;
using System.Drawing;
using System.Windows.Forms;
using BankSystemWinForms.Core;
using BankSystemWinForms.UI.Panels;

namespace BankSystemWinForms.UI
{
    public class frmMain : Form
    {
        private Panel _sidebar;
        private Panel _content;
        private Label _lblUser;
        private Label _lblDate;
        private Button _activeNavButton;

        public frmMain()
        {
            BuildUi();
            LoadDefaultView();
        }

        private void BuildUi()
        {
            Text = "Bank System";
            Size = new Size(1180, 720);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            BackColor = Theme.Background;

            _sidebar = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = Theme.Sidebar };

            var brand = new Label
            {
                Text = "   Bank System",
                ForeColor = Theme.White,
                Font = Theme.FontSidebarBold,
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };
            _sidebar.Controls.Add(brand);

            var navHost = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                Padding = new Padding(0, 10, 0, 0)
            };
            _sidebar.Controls.Add(navHost);
            navHost.BringToFront();

            AddNav(navHost, "Clients", clsUser.enPermissions.pListClients, () => new pnlClients());
            AddNav(navHost, "Transactions", clsUser.enPermissions.pTranactions, () => new pnlTransactions());
            AddNav(navHost, "Manage Users", clsUser.enPermissions.pManageUsers, () => new pnlUsers());
            AddNav(navHost, "Login Register", clsUser.enPermissions.pShowLogInRegister, () => new pnlLoginRegister());
            AddNav(navHost, "Currency Exchange", clsUser.enPermissions.pCurrencyExchange, () => new pnlCurrencies());

            var btnLogout = MakeNavButton("Logout", isLogout: true);
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.Click += (s, e) => Logout();
            _sidebar.Controls.Add(btnLogout);

            // Top bar
            var topBar = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Theme.White };
            _lblUser = new Label
            {
                Text = "",
                Font = Theme.FontBold,
                ForeColor = Theme.TextDark,
                AutoSize = true,
                Location = new Point(24, 18)
            };
            _lblDate = new Label
            {
                Text = "",
                Font = Theme.FontRegular,
                ForeColor = Theme.TextMuted,
                AutoSize = true,
                Location = new Point(24, 18),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            topBar.Controls.Add(_lblUser);
            topBar.Controls.Add(_lblDate);
            topBar.Paint += (s, e) =>
            {
                using var pen = new Pen(Theme.Border);
                e.Graphics.DrawLine(pen, 0, topBar.Height - 1, topBar.Width, topBar.Height - 1);
            };
            topBar.Resize += (s, e) => _lblDate.Location = new Point(topBar.Width - _lblDate.Width - 24, 18);

            _content = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Background, Padding = new Padding(24) };

            this.Controls.Add(_content);
            this.Controls.Add(topBar);
            this.Controls.Add(_sidebar);

            var user = AppSession.CurrentUser;
            _lblUser.Text = "User: " + (user?.GetUserName() ?? "");
            _lblDate.Text = "Date: " + clsDate.DateToString(new clsDate());
        }

        private void AddNav(FlowLayoutPanel host, string text, clsUser.enPermissions permission, Func<Control> viewFactory)
        {
            if (AppSession.CurrentUser == null || !AppSession.CurrentUser.CheckAccessPermission(permission))
                return;

            var btn = MakeNavButton(text);
            btn.Click += (s, e) =>
            {
                SetActive(btn);
                ShowView(viewFactory());
            };
            host.Controls.Add(btn);
        }

        private Button MakeNavButton(string text, bool isLogout = false)
        {
            var btn = new Button
            {
                Text = "    " + text,
                Width = 230,
                Height = 46,
                TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.Sidebar,
                ForeColor = isLogout ? ColorTranslator.FromHtml("#FCA5A5") : Theme.White,
                Font = Theme.FontSidebar,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            return btn;
        }

        private void SetActive(Button btn)
        {
            if (_activeNavButton != null) _activeNavButton.BackColor = Theme.Sidebar;
            _activeNavButton = btn;
            btn.BackColor = Theme.SidebarActive;
        }

        private void ShowView(Control view)
        {
            _content.Controls.Clear();
            view.Dock = DockStyle.Fill;
            _content.Controls.Add(view);
        }

        private void LoadDefaultView()
        {
            var user = AppSession.CurrentUser;
            if (user == null) return;

            if (user.CheckAccessPermission(clsUser.enPermissions.pListClients))
                ShowView(new pnlClients());
            else
                ShowView(new Label
                {
                    Text = "Welcome. You don't have access to any module yet - contact your admin.",
                    Font = Theme.FontRegular,
                    AutoSize = true
                });
        }

        private void Logout()
        {
            AppSession.CurrentUser = null;
            Hide();
            using var login = new frmLogin();
            if (login.ShowDialog() == DialogResult.OK)
            {
                AppSession.CurrentUser = login.LoggedInUser;
                var fresh = new frmMain();
                fresh.Show();
            }
            Close();
        }
    }
}
