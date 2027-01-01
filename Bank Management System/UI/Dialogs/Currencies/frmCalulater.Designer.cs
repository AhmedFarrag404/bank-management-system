namespace Bank_Management_System.UI.Dialogs.Currencies
{
    partial class frmCalulater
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
            lblResult = new Label();
            btnConvert = new Button();
            lblError = new Label();
            txtAmount = new TextBox();
            label6 = new Label();
            lblToCurrencyInfo = new Label();
            txtToCurrency = new TextBox();
            label4 = new Label();
            lblFromCurrencyInfo = new Label();
            txtFromCurrency = new TextBox();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(lblResult);
            panel1.Controls.Add(btnConvert);
            panel1.Controls.Add(lblError);
            panel1.Controls.Add(txtAmount);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(lblToCurrencyInfo);
            panel1.Controls.Add(txtToCurrency);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(lblFromCurrencyInfo);
            panel1.Controls.Add(txtFromCurrency);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(20, 20);
            panel1.Name = "panel1";
            panel1.Size = new Size(360, 450);
            panel1.TabIndex = 0;
            // 
            // lblResult
            // 
            lblResult.BackColor = Color.White;
            lblResult.ForeColor = Color.FromArgb(22, 163, 74);
            lblResult.Location = new Point(20, 401);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(300, 30);
            lblResult.TabIndex = 15;
            // 
            // btnConvert
            // 
            btnConvert.BackColor = Color.Blue;
            btnConvert.FlatStyle = FlatStyle.Flat;
            btnConvert.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConvert.ForeColor = Color.White;
            btnConvert.Location = new Point(20, 350);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(300, 38);
            btnConvert.TabIndex = 14;
            btnConvert.Text = "Convert";
            btnConvert.UseVisualStyleBackColor = false;
            btnConvert.Click += btnConvert_Click;
            // 
            // lblError
            // 
            lblError.BackColor = Color.White;
            lblError.ForeColor = Color.FromArgb(220, 38, 38);
            lblError.Location = new Point(20, 309);
            lblError.Name = "lblError";
            lblError.Size = new Size(300, 30);
            lblError.TabIndex = 13;
            // 
            // txtAmount
            // 
            txtAmount.BorderStyle = BorderStyle.FixedSingle;
            txtAmount.Location = new Point(20, 276);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(300, 23);
            txtAmount.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 254);
            label6.Name = "label6";
            label6.Size = new Size(51, 15);
            label6.TabIndex = 11;
            label6.Text = "Amount";
            // 
            // lblToCurrencyInfo
            // 
            lblToCurrencyInfo.ForeColor = Color.Silver;
            lblToCurrencyInfo.Location = new Point(20, 214);
            lblToCurrencyInfo.Name = "lblToCurrencyInfo";
            lblToCurrencyInfo.Size = new Size(300, 30);
            lblToCurrencyInfo.TabIndex = 10;
            // 
            // txtToCurrency
            // 
            txtToCurrency.BorderStyle = BorderStyle.FixedSingle;
            txtToCurrency.CharacterCasing = CharacterCasing.Upper;
            txtToCurrency.Location = new Point(20, 181);
            txtToCurrency.Name = "txtToCurrency";
            txtToCurrency.Size = new Size(300, 23);
            txtToCurrency.TabIndex = 9;
            txtToCurrency.Leave += txtToCurrency_Leave;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 159);
            label4.Name = "label4";
            label4.Size = new Size(156, 15);
            label4.TabIndex = 8;
            label4.Text = "To Currency Code (e.g. EUR)";
            // 
            // lblFromCurrencyInfo
            // 
            lblFromCurrencyInfo.ForeColor = Color.Silver;
            lblFromCurrencyInfo.Location = new Point(20, 115);
            lblFromCurrencyInfo.Name = "lblFromCurrencyInfo";
            lblFromCurrencyInfo.Size = new Size(300, 30);
            lblFromCurrencyInfo.TabIndex = 7;
            // 
            // txtFromCurrency
            // 
            txtFromCurrency.BorderStyle = BorderStyle.FixedSingle;
            txtFromCurrency.CharacterCasing = CharacterCasing.Upper;
            txtFromCurrency.Location = new Point(20, 82);
            txtFromCurrency.Name = "txtFromCurrency";
            txtFromCurrency.Size = new Size(300, 23);
            txtFromCurrency.TabIndex = 6;
            txtFromCurrency.Leave += txtFromCurrency_Leave;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 60);
            label2.Name = "label2";
            label2.Size = new Size(171, 15);
            label2.TabIndex = 5;
            label2.Text = "From Currency Code (e.g. EUR)";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 15);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(217, 30);
            label1.TabIndex = 4;
            label1.Text = "Currency Calculator";
            // 
            // frmCalulater
            // 
            AcceptButton = btnConvert;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(404, 491);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmCalulater";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Currency Calculator";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblFromCurrencyInfo;
        private TextBox txtFromCurrency;
        private Label label2;
        private Label label1;
        private Label lblToCurrencyInfo;
        private TextBox txtToCurrency;
        private Label label4;
        private Label lblError;
        private TextBox txtAmount;
        private Label label6;
        private Button btnConvert;
        private Label lblResult;
    }
}