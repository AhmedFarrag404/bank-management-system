using Bank_Management_System;
using Bank_Management_System.UI.Panels;
using Bank_Management_System.UI.Panels.LoginRegister;
using Bank_Management_System.UI.Panels.Transactions;
using Bank_Management_System.UI.Panels.Users;
using BankBusinessLayer;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankMangementSystem
{
    public partial class BankSystem : Form
    {
        private void _ClearContent()
        {
            while (pnlConent.Controls.Count > 0)
                pnlConent.Controls[0].Dispose();
        }
        private void _SetActiveButton(Button activeButton)
        {
            Button[] buttons = { btnClients, btnTransactions, btnManageUsers,
                         btnShowLoginRegister, btnShowCurrencyExchange };

            Color blue = Color.FromArgb(37, 99, 235);
            Color hover = Color.FromArgb(38, 49, 66);

            foreach (Button button in buttons)
            {
                button.BackColor = btnLogout.BackColor;
                button.FlatAppearance.MouseOverBackColor = hover;
            }

            activeButton.BackColor = blue;
        }
        private void _ShowClients()
        {
            _SetActiveButton(btnClients);
            _ClearContent();
            pnlConent.Controls.Add(new ClientControl { Dock = DockStyle.Fill });
        }

        private void _ShowUsers()
        {
            _SetActiveButton(btnManageUsers);
            _ClearContent();
            pnlConent.Controls.Add(new UserControl1 { Dock = DockStyle.Fill });
        }

        private void _ShowLoginRegister()
        {
            _SetActiveButton(btnShowLoginRegister);
            _ClearContent();
            pnlConent.Controls.Add(new LoginControl { Dock = DockStyle.Fill });
        }
        private void _ShowTransactions()
        {
            _SetActiveButton(btnTransactions);
            _ClearContent();
            pnlConent.Controls.Add(new TransactionsControl { Dock = DockStyle.Fill });
        }
        private void _ShowCurrencyExchange()
        {
            _SetActiveButton(btnShowCurrencyExchange);
            _ClearContent();
            pnlConent.Controls.Add(new CurrencyControl { Dock = DockStyle.Fill });
        }
        private void _ApplyPermissions()
        {
            var user = clsGlobal.CurrentUser;
            btnClients.Visible = btnClients.Visible =
            user.HasPermission(enPermissions.ListClients) ||
            user.HasPermission(enPermissions.AddNewClient) ||
            user.HasPermission(enPermissions.UpdateClient) ||
            user.HasPermission(enPermissions.DeleteClient);
            btnManageUsers.Visible = user.HasPermission(enPermissions.ManageUsers);
            btnTransactions.Visible = user.HasPermission(enPermissions.Transactions);
            btnShowLoginRegister.Visible = user.HasPermission(enPermissions.ShowLoginRegister);
            btnShowCurrencyExchange.Visible = user.HasPermission(enPermissions.CurrencyExchange);
        }
        public BankSystem()
        {
            InitializeComponent();

        }
        private void BankSystem_Load(object sender, EventArgs e)
        {
            lblDate.Text = "Date: " + DateTime.Now.ToString();
            lblCurrentUser.Text = clsGlobal.CurrentUser.UserName;
            _ApplyPermissions();
            _ShowClients();
        }

        private void btnClients_Click_1(object sender, EventArgs e)
        {

            _ShowClients();

        }

        private void btnManageUsers_Click_1(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.HasPermission(enPermissions.ManageUsers))
            {
                MessageBox.Show("You don't have permission to Manage Users.");
                return;
            }
            _ShowUsers();
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;
            DialogResult = DialogResult.Retry;
            Close();
        }

        private void btnShowLoginRegister_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.HasPermission(enPermissions.ShowLoginRegister))
            {
                MessageBox.Show("You don't have permission to Login Resgister.");
                return;
            }
            _ShowLoginRegister();
        }

        private void btnTransactions_Click(object sender, EventArgs e)
        {

            if (!clsGlobal.CurrentUser.HasPermission(enPermissions.Transactions))
            {
                MessageBox.Show("You don't have permission to Transactions.");
                return;
            }
            _ShowTransactions();
        }

        private void btnShowCurrencyExchange_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CurrentUser.HasPermission(enPermissions.CurrencyExchange))
            {
                MessageBox.Show("You don't have permission to Currency exchange.");
                return;
            }
            _ShowCurrencyExchange();
        }
    }
}
