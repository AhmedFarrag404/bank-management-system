namespace Bank_Management_System.UI.Panels.Transactions
{
    partial class TransactionsControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlClients = new Panel();
            btnClearFilters = new Button();
            label1 = new Label();
            _dtpTo = new DateTimePicker();
            _dtpFrom = new DateTimePicker();
            _chkUseDateRange = new CheckBox();
            _cmbFilterType = new ComboBox();
            _txtFilterUser = new TextBox();
            _txtFilterAccount = new TextBox();
            lblTotalBalances = new Label();
            lblTransactionCount = new Label();
            panel4 = new Panel();
            dgvAllTransactions = new DataGridView();
            label4 = new Label();
            btnRefresh = new Button();
            btnWithdraw = new Button();
            btnTransfer = new Button();
            btnDeposit = new Button();
            label3 = new Label();
            pnlClients.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAllTransactions).BeginInit();
            SuspendLayout();
            // 
            // pnlClients
            // 
            pnlClients.BackColor = Color.FromArgb(243, 244, 246);
            pnlClients.Controls.Add(btnClearFilters);
            pnlClients.Controls.Add(label1);
            pnlClients.Controls.Add(_dtpTo);
            pnlClients.Controls.Add(_dtpFrom);
            pnlClients.Controls.Add(_chkUseDateRange);
            pnlClients.Controls.Add(_cmbFilterType);
            pnlClients.Controls.Add(_txtFilterUser);
            pnlClients.Controls.Add(_txtFilterAccount);
            pnlClients.Controls.Add(lblTotalBalances);
            pnlClients.Controls.Add(lblTransactionCount);
            pnlClients.Controls.Add(panel4);
            pnlClients.Controls.Add(label4);
            pnlClients.Controls.Add(btnRefresh);
            pnlClients.Controls.Add(btnWithdraw);
            pnlClients.Controls.Add(btnTransfer);
            pnlClients.Controls.Add(btnDeposit);
            pnlClients.Controls.Add(label3);
            pnlClients.Dock = DockStyle.Fill;
            pnlClients.Location = new Point(0, 0);
            pnlClients.Name = "pnlClients";
            pnlClients.Size = new Size(1141, 673);
            pnlClients.TabIndex = 5;
            // 
            // btnClearFilters
            // 
            btnClearFilters.BackColor = Color.White;
            btnClearFilters.Cursor = Cursors.Hand;
            btnClearFilters.FlatAppearance.BorderSize = 0;
            btnClearFilters.FlatStyle = FlatStyle.Flat;
            btnClearFilters.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClearFilters.Location = new Point(855, 141);
            btnClearFilters.Name = "btnClearFilters";
            btnClearFilters.Size = new Size(100, 33);
            btnClearFilters.TabIndex = 17;
            btnClearFilters.Text = "Clear Filters";
            btnClearFilters.UseVisualStyleBackColor = false;
            btnClearFilters.Click += btnClearFilters_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(700, 154);
            label1.Name = "label1";
            label1.Size = new Size(18, 15);
            label1.TabIndex = 16;
            label1.Text = "to";
            // 
            // _dtpTo
            // 
            _dtpTo.Format = DateTimePickerFormat.Custom;
            _dtpTo.Location = new Point(725, 148);
            _dtpTo.Name = "_dtpTo";
            _dtpTo.Size = new Size(120, 23);
            _dtpTo.TabIndex = 15;
            _dtpTo.ValueChanged += _dtpTo_ValueChanged;
            // 
            // _dtpFrom
            // 
            _dtpFrom.Format = DateTimePickerFormat.Custom;
            _dtpFrom.Location = new Point(570, 148);
            _dtpFrom.Name = "_dtpFrom";
            _dtpFrom.Size = new Size(120, 23);
            _dtpFrom.TabIndex = 14;
            _dtpFrom.ValueChanged += _dtpFrom_ValueChanged;
            // 
            // _chkUseDateRange
            // 
            _chkUseDateRange.AutoSize = true;
            _chkUseDateRange.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _chkUseDateRange.Location = new Point(470, 152);
            _chkUseDateRange.Name = "_chkUseDateRange";
            _chkUseDateRange.Size = new Size(97, 17);
            _chkUseDateRange.TabIndex = 13;
            _chkUseDateRange.Text = "Filter By Date:";
            _chkUseDateRange.UseVisualStyleBackColor = true;
            _chkUseDateRange.CheckedChanged += _chkUseDateRange_CheckedChanged;
            // 
            // _cmbFilterType
            // 
            _cmbFilterType.FormattingEnabled = true;
            _cmbFilterType.Items.AddRange(new object[] { "All Types", "Deposit", "Withdraw", "Transfer" });
            _cmbFilterType.Location = new Point(330, 148);
            _cmbFilterType.Name = "_cmbFilterType";
            _cmbFilterType.Size = new Size(130, 23);
            _cmbFilterType.TabIndex = 12;
            _cmbFilterType.SelectedIndexChanged += _cmbFilterType_SelectedIndexChanged;
            // 
            // _txtFilterUser
            // 
            _txtFilterUser.Location = new Point(178, 148);
            _txtFilterUser.Name = "_txtFilterUser";
            _txtFilterUser.PlaceholderText = "UserName";
            _txtFilterUser.Size = new Size(140, 23);
            _txtFilterUser.TabIndex = 11;
            _txtFilterUser.TextChanged += _txtFilterUser_TextChanged;
            // 
            // _txtFilterAccount
            // 
            _txtFilterAccount.Location = new Point(30, 148);
            _txtFilterAccount.Name = "_txtFilterAccount";
            _txtFilterAccount.PlaceholderText = "Account #";
            _txtFilterAccount.Size = new Size(140, 23);
            _txtFilterAccount.TabIndex = 10;
            _txtFilterAccount.TextChanged += _txtFilterAccount_TextChanged;
            // 
            // lblTotalBalances
            // 
            lblTotalBalances.AutoSize = true;
            lblTotalBalances.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalBalances.ForeColor = Color.FromArgb(25, 135, 84);
            lblTotalBalances.Location = new Point(30, 103);
            lblTotalBalances.Name = "lblTotalBalances";
            lblTotalBalances.Size = new Size(112, 19);
            lblTotalBalances.TabIndex = 9;
            lblTotalBalances.Text = "Total Balances: ";
            // 
            // lblTransactionCount
            // 
            lblTransactionCount.AutoSize = true;
            lblTransactionCount.Location = new Point(26, 193);
            lblTransactionCount.Name = "lblTransactionCount";
            lblTransactionCount.Size = new Size(13, 15);
            lblTransactionCount.TabIndex = 8;
            lblTransactionCount.Text = "0";
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(dgvAllTransactions);
            panel4.Location = new Point(26, 211);
            panel4.Name = "panel4";
            panel4.Size = new Size(1255, 504);
            panel4.TabIndex = 0;
            // 
            // dgvAllTransactions
            // 
            dgvAllTransactions.AllowUserToAddRows = false;
            dgvAllTransactions.AllowUserToDeleteRows = false;
            dgvAllTransactions.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dgvAllTransactions.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvAllTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAllTransactions.BackgroundColor = Color.White;
            dgvAllTransactions.BorderStyle = BorderStyle.None;
            dgvAllTransactions.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvAllTransactions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvAllTransactions.ColumnHeadersHeight = 32;
            dgvAllTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvAllTransactions.DefaultCellStyle = dataGridViewCellStyle3;
            dgvAllTransactions.EnableHeadersVisualStyles = false;
            dgvAllTransactions.GridColor = Color.FromArgb(209, 213, 219);
            dgvAllTransactions.Location = new Point(24, 17);
            dgvAllTransactions.Name = "dgvAllTransactions";
            dgvAllTransactions.ReadOnly = true;
            dgvAllTransactions.RowHeadersVisible = false;
            dgvAllTransactions.RowHeadersWidth = 51;
            dgvAllTransactions.RowTemplate.Height = 30;
            dgvAllTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAllTransactions.Size = new Size(1209, 560);
            dgvAllTransactions.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(50, 193);
            label4.Name = "label4";
            label4.Size = new Size(81, 15);
            label4.TabIndex = 7;
            label4.Text = "Transaction(s)";
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.White;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(526, 36);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 33);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnWithdraw
            // 
            btnWithdraw.BackColor = Color.FromArgb(220, 38, 38);
            btnWithdraw.Cursor = Cursors.Hand;
            btnWithdraw.FlatAppearance.BorderSize = 0;
            btnWithdraw.FlatStyle = FlatStyle.Flat;
            btnWithdraw.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnWithdraw.ForeColor = Color.White;
            btnWithdraw.Location = new Point(310, 34);
            btnWithdraw.Name = "btnWithdraw";
            btnWithdraw.Size = new Size(100, 37);
            btnWithdraw.TabIndex = 5;
            btnWithdraw.Text = "Withdraw";
            btnWithdraw.UseVisualStyleBackColor = false;
            btnWithdraw.Click += btnWithdraw_Click;
            // 
            // btnTransfer
            // 
            btnTransfer.BackColor = Color.FromArgb(37, 99, 235);
            btnTransfer.Cursor = Cursors.Hand;
            btnTransfer.FlatAppearance.BorderSize = 0;
            btnTransfer.FlatStyle = FlatStyle.Flat;
            btnTransfer.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTransfer.ForeColor = Color.White;
            btnTransfer.Location = new Point(420, 34);
            btnTransfer.Name = "btnTransfer";
            btnTransfer.Size = new Size(100, 37);
            btnTransfer.TabIndex = 4;
            btnTransfer.Text = "Transfer";
            btnTransfer.UseVisualStyleBackColor = false;
            btnTransfer.Click += btnTransfer_Click;
            // 
            // btnDeposit
            // 
            btnDeposit.BackColor = Color.FromArgb(22, 163, 74);
            btnDeposit.Cursor = Cursors.Hand;
            btnDeposit.FlatAppearance.BorderSize = 0;
            btnDeposit.FlatStyle = FlatStyle.Flat;
            btnDeposit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeposit.ForeColor = Color.White;
            btnDeposit.Location = new Point(184, 34);
            btnDeposit.Name = "btnDeposit";
            btnDeposit.Size = new Size(120, 37);
            btnDeposit.TabIndex = 3;
            btnDeposit.Text = "Deposit";
            btnDeposit.UseVisualStyleBackColor = false;
            btnDeposit.Click += btnDeposit_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(33, 38);
            label3.Name = "label3";
            label3.Size = new Size(123, 25);
            label3.TabIndex = 2;
            label3.Text = "Transactions";
            // 
            // TransactionsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlClients);
            Name = "TransactionsControl";
            Size = new Size(1141, 673);
            Load += TransactionsControl_Load;
            pnlClients.ResumeLayout(false);
            pnlClients.PerformLayout();
            panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAllTransactions).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlClients;
        private Label lblTransactionCount;
        private Panel panel4;
        private DataGridView dgvAllTransactions;
        private Label label4;
        private Button btnWithdraw;
        private Button btnTransfer;
        private Button btnDeposit;
        private Label label3;
        private Label lblTotalBalances;
        private TextBox _txtFilterAccount;
        private TextBox _txtFilterUser;
        private ComboBox _cmbFilterType;
        private CheckBox _chkUseDateRange;
        private DateTimePicker _dtpFrom;
        private Label label1;
        private DateTimePicker _dtpTo;
        private Button btnClearFilters;
        private Button btnRefresh;
    }
}
