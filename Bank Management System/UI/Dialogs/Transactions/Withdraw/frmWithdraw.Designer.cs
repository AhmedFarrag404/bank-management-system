namespace Bank_Management_System.UI.Dialogs.Transactions.Withdraw
{
    partial class frmWithdraw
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
            lblError = new Label();
            btnCancel = new Button();
            btnWithdraw = new Button();
            txtAmount = new TextBox();
            label3 = new Label();
            lblClientInfo = new Label();
            txtAccountNumber = new TextBox();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(lblError);
            panel1.Controls.Add(btnCancel);
            panel1.Controls.Add(btnWithdraw);
            panel1.Controls.Add(txtAmount);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(lblClientInfo);
            panel1.Controls.Add(txtAccountNumber);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(22, 21);
            panel1.Name = "panel1";
            panel1.Size = new Size(360, 300);
            panel1.TabIndex = 1;
            // 
            // lblError
            // 
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(20, 214);
            lblError.Name = "lblError";
            lblError.Size = new Size(300, 20);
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
            btnCancel.Location = new Point(190, 245);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 34);
            btnCancel.TabIndex = 19;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnWithdraw
            // 
            btnWithdraw.BackColor = Color.FromArgb(220, 38, 38);
            btnWithdraw.Cursor = Cursors.Hand;
            btnWithdraw.FlatAppearance.BorderSize = 0;
            btnWithdraw.FlatStyle = FlatStyle.Flat;
            btnWithdraw.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnWithdraw.ForeColor = Color.White;
            btnWithdraw.Location = new Point(20, 245);
            btnWithdraw.Name = "btnWithdraw";
            btnWithdraw.Size = new Size(150, 34);
            btnWithdraw.TabIndex = 6;
            btnWithdraw.Text = "Withdraw";
            btnWithdraw.UseVisualStyleBackColor = false;
            btnWithdraw.Click += btnWithdraw_Click;
            // 
            // txtAmount
            // 
            txtAmount.BorderStyle = BorderStyle.FixedSingle;
            txtAmount.Location = new Point(20, 182);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(300, 23);
            txtAmount.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 160);
            label3.Name = "label3";
            label3.Size = new Size(44, 15);
            label3.TabIndex = 4;
            label3.Text = "Amount";
            // 
            // lblClientInfo
            // 
            lblClientInfo.ForeColor = Color.Silver;
            lblClientInfo.Location = new Point(20, 112);
            lblClientInfo.Name = "lblClientInfo";
            lblClientInfo.Size = new Size(300, 40);
            lblClientInfo.TabIndex = 3;
            // 
            // txtAccountNumber
            // 
            txtAccountNumber.BorderStyle = BorderStyle.FixedSingle;
            txtAccountNumber.Location = new Point(20, 82);
            txtAccountNumber.Name = "txtAccountNumber";
            txtAccountNumber.Size = new Size(300, 23);
            txtAccountNumber.TabIndex = 2;
            txtAccountNumber.Leave += txtAccountNumber_Leave;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 60);
            label2.Name = "label2";
            label2.Size = new Size(99, 15);
            label2.TabIndex = 1;
            label2.Text = "Account Number";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 15);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(116, 30);
            label1.TabIndex = 0;
            label1.Text = "Withdraw";
            // 
            // frmWithdraw
            // 
            AcceptButton = btnWithdraw;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            CancelButton = btnCancel;
            ClientSize = new Size(404, 341);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmWithdraw";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Withdraw";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblError;
        private Button btnCancel;
        private Button btnWithdraw;
        private TextBox txtAmount;
        private Label label3;
        private Label lblClientInfo;
        private TextBox txtAccountNumber;
        private Label label2;
        private Label label1;
    }
}
