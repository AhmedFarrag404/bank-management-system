namespace Bank_Management_System.UI.Dialogs.Clients
{
    partial class frmAddEditClient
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
            panel1 = new Panel();
            btnCancel = new Button();
            btnAddClient = new Button();
            lblError = new Label();
            txtBalance = new TextBox();
            label7 = new Label();
            txtPinCode = new TextBox();
            label6 = new Label();
            txtPhone = new TextBox();
            label5 = new Label();
            txtEmail = new TextBox();
            label4 = new Label();
            txtLastName = new TextBox();
            label3 = new Label();
            txtFirstName = new TextBox();
            label2 = new Label();
            txtAccountNumber = new TextBox();
            label1 = new Label();
            lblTitle = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(btnCancel);
            panel1.Controls.Add(btnAddClient);
            panel1.Controls.Add(lblError);
            panel1.Controls.Add(txtBalance);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(txtPinCode);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txtPhone);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtLastName);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtFirstName);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtAccountNumber);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(20, 20);
            panel1.Name = "panel1";
            panel1.Size = new Size(400, 440);
            panel1.TabIndex = 0;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(224, 224, 224);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.Black;
            btnCancel.Location = new Point(200, 398);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(160, 34);
            btnCancel.TabIndex = 18;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnAddClient
            // 
            btnAddClient.BackColor = Color.FromArgb(22, 163, 74);
            btnAddClient.Cursor = Cursors.Hand;
            btnAddClient.FlatAppearance.BorderSize = 0;
            btnAddClient.FlatStyle = FlatStyle.Flat;
            btnAddClient.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddClient.ForeColor = Color.White;
            btnAddClient.Location = new Point(20, 398);
            btnAddClient.Name = "btnAddClient";
            btnAddClient.Size = new Size(160, 34);
            btnAddClient.TabIndex = 17;
            btnAddClient.Text = "Add Client";
            btnAddClient.UseVisualStyleBackColor = false;
            btnAddClient.Click += btnAddClient_Click;
            // 
            // lblError
            // 
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(20, 372);
            lblError.Name = "lblError";
            lblError.Size = new Size(320, 20);
            lblError.TabIndex = 16;
            // 
            // txtBalance
            // 
            txtBalance.Location = new Point(200, 340);
            txtBalance.Name = "txtBalance";
            txtBalance.Size = new Size(160, 23);
            txtBalance.TabIndex = 14;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(200, 320);
            label7.Name = "label7";
            label7.Size = new Size(48, 15);
            label7.TabIndex = 13;
            label7.Text = "Balance";
            // 
            // txtPinCode
            // 
            txtPinCode.Location = new Point(20, 340);
            txtPinCode.Name = "txtPinCode";
            txtPinCode.Size = new Size(160, 23);
            txtPinCode.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 320);
            label6.Name = "label6";
            label6.Size = new Size(55, 15);
            label6.TabIndex = 11;
            label6.Text = "Pin Code";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(20, 288);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(340, 23);
            txtPhone.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 268);
            label5.Name = "label5";
            label5.Size = new Size(41, 15);
            label5.TabIndex = 9;
            label5.Text = "Phone";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(20, 236);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(340, 23);
            txtEmail.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 216);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 7;
            label4.Text = "Email";
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(20, 184);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(340, 23);
            txtLastName.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 164);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 5;
            label3.Text = "Last Name";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(20, 132);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(340, 23);
            txtFirstName.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 112);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 3;
            label2.Text = "First Name";
            // 
            // txtAccountNumber
            // 
            txtAccountNumber.Location = new Point(20, 80);
            txtAccountNumber.Name = "txtAccountNumber";
            txtAccountNumber.Size = new Size(340, 23);
            txtAccountNumber.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 60);
            label1.Name = "label1";
            label1.Size = new Size(99, 15);
            label1.TabIndex = 1;
            label1.Text = "Account Number";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(150, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add New Client";
            // 
            // frmAddEditClient
            // 
            AcceptButton = btnAddClient;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            CancelButton = btnCancel;
            ClientSize = new Size(444, 481);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmAddEditClient";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "frmAddEditClient";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblTitle;
        private TextBox txtAccountNumber;
        private Label label1;
        private TextBox txtFirstName;
        private Label label2;
        private TextBox txtLastName;
        private Label label3;
        private TextBox txtBalance;
        private Label label7;
        private TextBox txtPinCode;
        private Label label6;
        private TextBox txtPhone;
        private Label label5;
        private TextBox txtEmail;
        private Label label4;
        private Label lblError;
        private Button btnCancel;
        private Button btnAddClient;
    }
}