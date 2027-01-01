namespace Bank_Management_System.UI.Dialogs.Transactions.Transfer
{
    partial class frmTransfer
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
            lblToClientInfo = new Label();
            txtToAccount = new TextBox();
            label5 = new Label();
            lblError = new Label();
            btnCancel = new Button();
            btnTransfer = new Button();
            txtAmount = new TextBox();
            label3 = new Label();
            lblFromClientInfo = new Label();
            txtFromAccount = new TextBox();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(lblToClientInfo);
            panel1.Controls.Add(txtToAccount);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(lblError);
            panel1.Controls.Add(btnCancel);
            panel1.Controls.Add(btnTransfer);
            panel1.Controls.Add(txtAmount);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(lblFromClientInfo);
            panel1.Controls.Add(txtFromAccount);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(20, 20);
            panel1.Name = "panel1";
            panel1.Size = new Size(380, 420);
            panel1.TabIndex = 2;
            // 
            // lblToClientInfo
            // 
            lblToClientInfo.ForeColor = Color.Silver;
            lblToClientInfo.Location = new Point(20, 212);
            lblToClientInfo.Name = "lblToClientInfo";
            lblToClientInfo.Size = new Size(320, 40);
            lblToClientInfo.TabIndex = 23;
            // 
            // txtToAccount
            // 
            txtToAccount.BorderStyle = BorderStyle.FixedSingle;
            txtToAccount.Location = new Point(20, 182);
            txtToAccount.Name = "txtToAccount";
            txtToAccount.Size = new Size(320, 23);
            txtToAccount.TabIndex = 3;
            txtToAccount.Leave += txtToAccount_Leave;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 160);
            label5.Name = "label5";
            label5.Size = new Size(68, 15);
            label5.TabIndex = 21;
            label5.Text = "To Account";
            // 
            // lblError
            // 
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(20, 314);
            lblError.Name = "lblError";
            lblError.Size = new Size(320, 20);
            lblError.TabIndex = 20;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(224, 224, 224);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.Black;
            btnCancel.Location = new Point(200, 355);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 34);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnTransfer
            // 
            btnTransfer.BackColor = Color.FromArgb(37, 99, 235);
            btnTransfer.Cursor = Cursors.Hand;
            btnTransfer.FlatAppearance.BorderSize = 0;
            btnTransfer.FlatStyle = FlatStyle.Flat;
            btnTransfer.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTransfer.ForeColor = Color.White;
            btnTransfer.Location = new Point(20, 355);
            btnTransfer.Name = "btnTransfer";
            btnTransfer.Size = new Size(150, 37);
            btnTransfer.TabIndex = 5;
            btnTransfer.Text = "Transfer";
            btnTransfer.UseVisualStyleBackColor = false;
            btnTransfer.Click += btnTransfer_Click;
            // 
            // txtAmount
            // 
            txtAmount.BorderStyle = BorderStyle.FixedSingle;
            txtAmount.Location = new Point(20, 282);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(320, 23);
            txtAmount.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 260);
            label3.Name = "label3";
            label3.Size = new Size(44, 15);
            label3.TabIndex = 4;
            label3.Text = "Amount";
            // 
            // lblFromClientInfo
            // 
            lblFromClientInfo.ForeColor = Color.Silver;
            lblFromClientInfo.Location = new Point(20, 112);
            lblFromClientInfo.Name = "lblFromClientInfo";
            lblFromClientInfo.Size = new Size(320, 40);
            lblFromClientInfo.TabIndex = 3;
            // 
            // txtFromAccount
            // 
            txtFromAccount.BorderStyle = BorderStyle.FixedSingle;
            txtFromAccount.Location = new Point(20, 82);
            txtFromAccount.Name = "txtFromAccount";
            txtFromAccount.Size = new Size(320, 23);
            txtFromAccount.TabIndex = 2;
            txtFromAccount.Leave += txtFromAccount_Leave;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 60);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 1;
            label2.Text = "From Account";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 15);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(97, 30);
            label1.TabIndex = 0;
            label1.Text = "Transfer";
            // 
            // frmTransfer
            // 
            AcceptButton = btnTransfer;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            CancelButton = btnCancel;
            ClientSize = new Size(424, 461);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmTransfer";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Transfer";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblError;
        private Button btnCancel;
        private Button btnTransfer;
        private TextBox txtAmount;
        private Label label3;
        private Label lblFromClientInfo;
        private TextBox txtFromAccount;
        private Label label2;
        private Label label1;
        private Label lblToClientInfo;
        private TextBox txtToAccount;
        private Label label5;
    }
}