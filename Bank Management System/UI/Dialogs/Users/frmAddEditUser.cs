using BankBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Bank_Management_System.UI.Dialogs.Users
{
    public partial class frmAddEditUser : Form
    {
        public enum UserFormMode
        {
            Add,
            Edit,
        }
        private UserFormMode _mode;
        private clsUser _User;
        private enPermissions[] _Permissions =
        {
            enPermissions.ListClients,
            enPermissions.AddNewClient,
            enPermissions.DeleteClient,
            enPermissions.UpdateClient,
            enPermissions.Transactions,
            enPermissions.ManageUsers,
            enPermissions.ShowLoginRegister,
            enPermissions.CurrencyExchange
        };
        private bool _isEditingCurrentUser;
        private int _GetPermissions()
        {
            if (cbFullAccess.Checked) { return -1; }
            int Result = 0;
            for (int i = 0; i < _Permissions.Length; i++)
            {
                if (clbPermissions.GetItemChecked(i))
                    Result |= (int)_Permissions[i];
            }
            if (clbPermissions.GetItemChecked(1) || clbPermissions.GetItemChecked(2) || clbPermissions.GetItemChecked(3))
                Result |= (int)_Permissions[0];
            return Result;
        }
        private void _SaveUser()
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblError.Text = "You Must Enter all Fields";
                return;
            }
            if (txtPassword.Text.Contains(' '))
            {
                lblError.Text = "Password cannot contain spaces.";
                return;
            }

            _User.UserName = txtUserName.Text.Trim();
            _User.FirstName = txtFirstName.Text.Trim();
            _User.LastName = txtLastName.Text.Trim();
            _User.Email = txtEmail.Text.Trim();
            _User.Phone = txtPhone.Text.Trim();
            _User.Password = txtPassword.Text;
            if (!_isEditingCurrentUser)
                _User.Permissions = _GetPermissions();
            if (_User.Save())
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                lblError.Text = "Could not save the User.";
            }
        }
        private void _SetAddUserForm()
        {
            _User = new clsUser();
            this.Text = "Add New User";
            lblTitle.Text = "Add New User";
            btnAddUser.Text = "Add User";
        }
        private void _SetEditUserForm()
        {
            if (clsGlobal.CurrentUser != null && clsGlobal.CurrentUser.UserName == _User.UserName)
            {
                _isEditingCurrentUser = true;
            }
            this.Text = "Edit User";
            lblTitle.Text = "Edit User";
            btnAddUser.Text = "Save Changes";
            txtUserName.Text = _User.UserName;
            txtUserName.ReadOnly = true;
            txtPassword.Text = _User.Password;
            txtFirstName.Text = _User.FirstName;
            txtLastName.Text = _User.LastName;
            txtEmail.Text = _User.Email;
            txtPhone.Text = _User.Phone;
            if (_isEditingCurrentUser)
            {
                cbFullAccess.Enabled = false;
                clbPermissions.Enabled = false;
            }
            cbFullAccess.Checked = _User.HasPermission(enPermissions.All);
            if (cbFullAccess.Checked)
            {
                clbPermissions.Enabled = false;
            }
            else
            {
                for (int i = 0; i < _Permissions.Length; i++)
                {
                    clbPermissions.SetItemChecked(i, _User.HasPermission(_Permissions[i]));

                }
            }
            if (_User.Permissions == -1 && clsGlobal.CurrentUser.Permissions != -1)
            {
                btnAddUser.Enabled = false;
                btnShowPassword.Enabled = false;
                lblError.Text = "Only a full access user can edit this account.";
            }

        }
        public frmAddEditUser(UserFormMode Mode, clsUser User = null)
        {
            InitializeComponent();
            _mode = Mode;
            _User = User;
            if (Mode == UserFormMode.Add)
            {
                _SetAddUserForm();
            }
            else if (Mode == UserFormMode.Edit)
            {
                _SetEditUserForm();
            }
            if (clsGlobal.CurrentUser.Permissions != -1)
                cbFullAccess.Enabled = false;
        }
        private void cbFullAccess_CheckedChanged(object sender, EventArgs e)
        {
            clbPermissions.Enabled = !cbFullAccess.Checked;
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            if (_mode == UserFormMode.Add)
            {
                if (clsUser.IsUserExist(txtUserName.Text.Trim()))
                {
                    lblError.Text = "This UserName is already used.";
                    txtUserName.Focus();
                    return;
                }
            }
            _SaveUser();
        }

        private void btnShowPassword_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;

            btnShowPassword.Text = txtPassword.UseSystemPasswordChar ? "👁" : "🙈";
        }
    }
}
