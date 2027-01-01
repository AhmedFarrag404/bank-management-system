namespace Bank_Management_System.UI.Panels
{
    partial class CurrencyControl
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
            lblLastUpdate = new Label();
            txtSearch = new TextBox();
            lblCurrencyCount = new Label();
            panel4 = new Panel();
            dgvAllCurrencies = new DataGridView();
            label4 = new Label();
            btnCalculater = new Button();
            btnRefreshLiveRate = new Button();
            label3 = new Label();
            pnlClients.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAllCurrencies).BeginInit();
            SuspendLayout();
            // 
            // pnlClients
            // 
            pnlClients.BackColor = Color.FromArgb(243, 244, 246);
            pnlClients.Controls.Add(lblLastUpdate);
            pnlClients.Controls.Add(txtSearch);
            pnlClients.Controls.Add(lblCurrencyCount);
            pnlClients.Controls.Add(panel4);
            pnlClients.Controls.Add(label4);
            pnlClients.Controls.Add(btnCalculater);
            pnlClients.Controls.Add(btnRefreshLiveRate);
            pnlClients.Controls.Add(label3);
            pnlClients.Dock = DockStyle.Fill;
            pnlClients.Location = new Point(0, 0);
            pnlClients.Name = "pnlClients";
            pnlClients.Size = new Size(1141, 673);
            pnlClients.TabIndex = 5;
            // 
            // lblLastUpdate
            // 
            lblLastUpdate.AutoSize = true;
            lblLastUpdate.ForeColor = Color.Lime;
            lblLastUpdate.Location = new Point(142, 98);
            lblLastUpdate.Name = "lblLastUpdate";
            lblLastUpdate.Size = new Size(125, 15);
            lblLastUpdate.TabIndex = 10;
            lblLastUpdate.Text = "Live Rates Updated At ";
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Location = new Point(233, 41);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by code or country...";
            txtSearch.Size = new Size(239, 23);
            txtSearch.TabIndex = 9;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblCurrencyCount
            // 
            lblCurrencyCount.AutoSize = true;
            lblCurrencyCount.Location = new Point(36, 98);
            lblCurrencyCount.Name = "lblCurrencyCount";
            lblCurrencyCount.Size = new Size(13, 15);
            lblCurrencyCount.TabIndex = 8;
            lblCurrencyCount.Text = "0";
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(dgvAllCurrencies);
            panel4.Location = new Point(26, 129);
            panel4.Name = "panel4";
            panel4.Size = new Size(1255, 586);
            panel4.TabIndex = 0;
            // 
            // dgvAllCurrencies
            // 
            dgvAllCurrencies.AllowUserToAddRows = false;
            dgvAllCurrencies.AllowUserToDeleteRows = false;
            dgvAllCurrencies.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dgvAllCurrencies.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvAllCurrencies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAllCurrencies.BackgroundColor = Color.White;
            dgvAllCurrencies.BorderStyle = BorderStyle.None;
            dgvAllCurrencies.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvAllCurrencies.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvAllCurrencies.ColumnHeadersHeight = 32;
            dgvAllCurrencies.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvAllCurrencies.DefaultCellStyle = dataGridViewCellStyle3;
            dgvAllCurrencies.EnableHeadersVisualStyles = false;
            dgvAllCurrencies.GridColor = Color.FromArgb(209, 213, 219);
            dgvAllCurrencies.Location = new Point(24, 17);
            dgvAllCurrencies.Name = "dgvAllCurrencies";
            dgvAllCurrencies.ReadOnly = true;
            dgvAllCurrencies.RowHeadersVisible = false;
            dgvAllCurrencies.RowHeadersWidth = 51;
            dgvAllCurrencies.RowTemplate.Height = 30;
            dgvAllCurrencies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAllCurrencies.Size = new Size(1209, 560);
            dgvAllCurrencies.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(67, 98);
            label4.Name = "label4";
            label4.Size = new Size(63, 15);
            label4.TabIndex = 7;
            label4.Text = "Currencies";
            // 
            // btnCalculater
            // 
            btnCalculater.BackColor = Color.White;
            btnCalculater.Cursor = Cursors.Hand;
            btnCalculater.FlatAppearance.BorderSize = 0;
            btnCalculater.FlatStyle = FlatStyle.Flat;
            btnCalculater.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalculater.Location = new Point(683, 36);
            btnCalculater.Name = "btnCalculater";
            btnCalculater.Size = new Size(168, 33);
            btnCalculater.TabIndex = 6;
            btnCalculater.Text = "Calculator";
            btnCalculater.UseVisualStyleBackColor = false;
            btnCalculater.Click += btnCalculater_Click;
            // 
            // btnRefreshLiveRate
            // 
            btnRefreshLiveRate.BackColor = Color.FromArgb(22, 163, 74);
            btnRefreshLiveRate.Cursor = Cursors.Hand;
            btnRefreshLiveRate.FlatAppearance.BorderSize = 0;
            btnRefreshLiveRate.FlatStyle = FlatStyle.Flat;
            btnRefreshLiveRate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefreshLiveRate.ForeColor = Color.White;
            btnRefreshLiveRate.Location = new Point(484, 34);
            btnRefreshLiveRate.Name = "btnRefreshLiveRate";
            btnRefreshLiveRate.Size = new Size(181, 37);
            btnRefreshLiveRate.TabIndex = 3;
            btnRefreshLiveRate.Text = "Refresh Live Rates";
            btnRefreshLiveRate.UseVisualStyleBackColor = false;
            btnRefreshLiveRate.Click += btnRefreshLiveRate_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(33, 38);
            label3.Name = "label3";
            label3.Size = new Size(183, 25);
            label3.TabIndex = 2;
            label3.Text = "Currency Exchange";
            // 
            // CurrencyControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlClients);
            Name = "CurrencyControl";
            Size = new Size(1141, 673);
            Load += CurrencyControl_Load;
            pnlClients.ResumeLayout(false);
            pnlClients.PerformLayout();
            panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAllCurrencies).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlClients;
        private TextBox txtSearch;
        private Label lblCurrencyCount;
        private Panel panel4;
        private DataGridView dgvAllCurrencies;
        private Label label4;
        private Button btnCalculater;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnRefreshLiveRate;
        private Label label3;
        private Label lblLastUpdate;
    }
}
