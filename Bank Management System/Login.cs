using BankBusinessLayer;
using BankMangementSystem;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Bank_Management_System
{
    public partial class Login : Form
    {
        private int _failedAttempts = 3;
        public Login()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = clsUser.Login(txtUserName.Text.Trim(), txtPassword.Text);

            if (clsGlobal.CurrentUser != null)
            {
                DialogResult = DialogResult.OK;
                Close();
                return;
            }
            _failedAttempts--;
            if (_failedAttempts == 0)
            {
                MessageBox.Show("You are locked after 3 failed attempts.", "Locked out", MessageBoxButtons.OK, MessageBoxIcon.Error);

                DialogResult = DialogResult.Abort;
                Close();
                return;
            }
            else
            {
                lblError.Text = $"Invalid username/password. {_failedAttempts} attempt(s) left.";
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnShowPassword_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;

            btnShowPassword.Text = txtPassword.UseSystemPasswordChar ? "👁" : "🙈";
        }
    }
}
