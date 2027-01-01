namespace Bank_Management_System.UI.Dialogs.Users
{
    partial class frmAddEditUser
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            label1 = new Label();
            label2 = new Label();
            txtUserName = new TextBox();
            txtPassword = new TextBox();
            label3 = new Label();
            txtFirstName = new TextBox();
            label4 = new Label();
            txtLastName = new TextBox();
            label5 = new Label();
            txtEmail = new TextBox();
            label6 = new Label();
            txtPhone = new TextBox();
            label7 = new Label();
            cbFullAccess = new CheckBox();
            panel1 = new Panel();
            btnShowPassword = new Button();
            btnCancel = new Button();
            btnAddUser = new Button();
            lblError = new Label();
            clbPermissions = new CheckedListBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(139, 25);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Add New User";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 60);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 2;
            label1.Text = "UserName";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(240, 60);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 3;
            label2.Text = "Password";
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(20, 80);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(200, 23);
            txtUserName.TabIndex = 4;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(240, 80);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(180, 23);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 110);
            label3.Name = "label3";
            label3.Size = new Size(61, 15);
            label3.TabIndex = 6;
            label3.Text = "FirstName";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(20, 130);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(400, 23);
            txtFirstName.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 160);
            label4.Name = "label4";
            label4.Size = new Size(60, 15);
            label4.TabIndex = 8;
            label4.Text = "LastName";
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(20, 180);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(400, 23);
            txtLastName.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 210);
            label5.Name = "label5";
            label5.Size = new Size(36, 15);
            label5.TabIndex = 10;
            label5.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(20, 230);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(400, 23);
            txtEmail.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 260);
            label6.Name = "label6";
            label6.Size = new Size(41, 15);
            label6.TabIndex = 12;
            label6.Text = "Phone";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(20, 280);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(400, 23);
            txtPhone.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(20, 310);
            label7.Name = "label7";
            label7.Size = new Size(88, 19);
            label7.TabIndex = 14;
            label7.Text = "Permissions";
            // 
            // cbFullAccess
            // 
            cbFullAccess.AutoSize = true;
            cbFullAccess.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cbFullAccess.Location = new Point(20, 334);
            cbFullAccess.Name = "cbFullAccess";
            cbFullAccess.Size = new Size(157, 23);
            cbFullAccess.TabIndex = 15;
            cbFullAccess.Tag = "-1";
            cbFullAccess.Text = "Full Access (Admin)";
            cbFullAccess.UseVisualStyleBackColor = true;
            cbFullAccess.CheckedChanged += cbFullAccess_CheckedChanged;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(btnShowPassword);
            panel1.Controls.Add(btnCancel);
            panel1.Controls.Add(btnAddUser);
            panel1.Controls.Add(lblError);
            panel1.Controls.Add(clbPermissions);
            panel1.Controls.Add(cbFullAccess);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(txtPhone);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtLastName);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtFirstName);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(txtUserName);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(20, 20);
            panel1.Name = "panel1";
            panel1.Size = new Size(460, 600);
            panel1.TabIndex = 0;
            // 
            // btnShowPassword
            // 
            btnShowPassword.FlatAppearance.BorderSize = 0;
            btnShowPassword.FlatStyle = FlatStyle.Flat;
            btnShowPassword.Location = new Point(426, 80);
            btnShowPassword.Name = "btnShowPassword";
            btnShowPassword.Size = new Size(22, 23);
            btnShowPassword.TabIndex = 21;
            btnShowPassword.Text = "👁";
            btnShowPassword.UseVisualStyleBackColor = true;
            btnShowPassword.Click += btnShowPassword_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(224, 224, 224);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.Black;
            btnCancel.Location = new Point(240, 556);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(160, 34);
            btnCancel.TabIndex = 20;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnAddUser
            // 
            btnAddUser.BackColor = Color.FromArgb(22, 163, 74);
            btnAddUser.Cursor = Cursors.Hand;
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddUser.ForeColor = Color.White;
            btnAddUser.Location = new Point(20, 556);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(160, 34);
            btnAddUser.TabIndex = 19;
            btnAddUser.Text = "Add User";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // lblError
            // 
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(20, 530);
            lblError.Name = "lblError";
            lblError.Size = new Size(400, 20);
            lblError.TabIndex = 17;
            // 
            // clbPermissions
            // 
            clbPermissions.BorderStyle = BorderStyle.FixedSingle;
            clbPermissions.FormattingEnabled = true;
            clbPermissions.Items.AddRange(new object[] { "List Clients", "Add New Client", "Delete Client", "Update Client", "Transactions", "Manage Users", "Show Login Register", "Currency Exchange" });
            clbPermissions.Location = new Point(20, 370);
            clbPermissions.Name = "clbPermissions";
            clbPermissions.Size = new Size(400, 146);
            clbPermissions.TabIndex = 16;
            // 
            // frmAddEditUser
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(504, 641);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmAddEditUser";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "frmAddEditUser";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label label1;
        private Label label2;
        private TextBox txtUserName;
        private TextBox txtPassword;
        private Label label3;
        private TextBox txtFirstName;
        private Label label4;
        private TextBox txtLastName;
        private Label label5;
        private TextBox txtEmail;
        private Label label6;
        private TextBox txtPhone;
        private Label label7;
        private CheckBox cbFullAccess;
        private Panel panel1;
        private CheckedListBox clbPermissions;
        private Label lblError;
        private Button btnCancel;
        private Button btnAddUser;
        private Button btnShowPassword;
    }
}