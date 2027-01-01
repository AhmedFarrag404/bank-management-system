namespace Bank_Management_System
{
    partial class ClientControl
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
            flowLayoutPanel1 = new FlowLayoutPanel();
            txtSearch = new TextBox();
            btnAddClient = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            lblClientsCount = new Label();
            panel4 = new Panel();
            dgvAllClients = new DataGridView();
            lblAccessDenied = new Label();
            lblClientCountLabel = new Label();
            label3 = new Label();
            pnlClients.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAllClients).BeginInit();
            SuspendLayout();
            // 
            // pnlClients
            // 
            pnlClients.BackColor = Color.FromArgb(243, 244, 246);
            pnlClients.Controls.Add(flowLayoutPanel1);
            pnlClients.Controls.Add(lblClientsCount);
            pnlClients.Controls.Add(panel4);
            pnlClients.Controls.Add(lblClientCountLabel);
            pnlClients.Controls.Add(label3);
            pnlClients.Dock = DockStyle.Fill;
            pnlClients.Location = new Point(0, 0);
            pnlClients.Name = "pnlClients";
            pnlClients.Size = new Size(1141, 673);
            pnlClients.TabIndex = 3;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(txtSearch);
            flowLayoutPanel1.Controls.Add(btnAddClient);
            flowLayoutPanel1.Controls.Add(btnEdit);
            flowLayoutPanel1.Controls.Add(btnDelete);
            flowLayoutPanel1.Controls.Add(btnRefresh);
            flowLayoutPanel1.Location = new Point(121, 31);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(741, 50);
            flowLayoutPanel1.TabIndex = 10;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 8.25F);
            txtSearch.Location = new Point(3, 8);
            txtSearch.Margin = new Padding(3, 8, 3, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by account number or name...";
            txtSearch.Size = new Size(239, 22);
            txtSearch.TabIndex = 9;
            txtSearch.TextChanged += txtSearch_TextChanged_1;
            // 
            // btnAddClient
            // 
            btnAddClient.BackColor = Color.FromArgb(22, 163, 74);
            btnAddClient.Cursor = Cursors.Hand;
            btnAddClient.FlatAppearance.BorderSize = 0;
            btnAddClient.FlatStyle = FlatStyle.Flat;
            btnAddClient.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddClient.ForeColor = Color.White;
            btnAddClient.Location = new Point(250, 5);
            btnAddClient.Margin = new Padding(5, 5, 3, 3);
            btnAddClient.Name = "btnAddClient";
            btnAddClient.Size = new Size(130, 37);
            btnAddClient.TabIndex = 7;
            btnAddClient.Text = "+ Add Client";
            btnAddClient.UseVisualStyleBackColor = false;
            btnAddClient.Click += btnAddClient_Click_1;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(37, 99, 235);
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(386, 5);
            btnEdit.Margin = new Padding(3, 5, 3, 3);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(100, 36);
            btnEdit.TabIndex = 8;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click_1;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(492, 5);
            btnDelete.Margin = new Padding(3, 5, 3, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 36);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click_1;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.White;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(598, 5);
            btnRefresh.Margin = new Padding(3, 5, 3, 3);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 33);
            btnRefresh.TabIndex = 10;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click_1;
            // 
            // lblClientsCount
            // 
            lblClientsCount.AutoSize = true;
            lblClientsCount.Location = new Point(36, 98);
            lblClientsCount.Name = "lblClientsCount";
            lblClientsCount.Size = new Size(13, 15);
            lblClientsCount.TabIndex = 8;
            lblClientsCount.Text = "0";
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(dgvAllClients);
            panel4.Controls.Add(lblAccessDenied);
            panel4.Location = new Point(26, 129);
            panel4.Name = "panel4";
            panel4.Size = new Size(1255, 586);
            panel4.TabIndex = 0;
            // 
            // dgvAllClients
            // 
            dgvAllClients.AllowUserToAddRows = false;
            dgvAllClients.AllowUserToDeleteRows = false;
            dgvAllClients.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dgvAllClients.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvAllClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAllClients.BackgroundColor = Color.White;
            dgvAllClients.BorderStyle = BorderStyle.None;
            dgvAllClients.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvAllClients.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvAllClients.ColumnHeadersHeight = 32;
            dgvAllClients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvAllClients.DefaultCellStyle = dataGridViewCellStyle3;
            dgvAllClients.EnableHeadersVisualStyles = false;
            dgvAllClients.GridColor = Color.FromArgb(209, 213, 219);
            dgvAllClients.Location = new Point(23, 13);
            dgvAllClients.Name = "dgvAllClients";
            dgvAllClients.ReadOnly = true;
            dgvAllClients.RowHeadersVisible = false;
            dgvAllClients.RowHeadersWidth = 51;
            dgvAllClients.RowTemplate.Height = 30;
            dgvAllClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAllClients.Size = new Size(1209, 560);
            dgvAllClients.TabIndex = 1;
            // 
            // lblAccessDenied
            // 
            lblAccessDenied.AutoSize = true;
            lblAccessDenied.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAccessDenied.ForeColor = Color.FromArgb(220, 38, 38);
            lblAccessDenied.Location = new Point(432, 221);
            lblAccessDenied.Name = "lblAccessDenied";
            lblAccessDenied.Size = new Size(616, 19);
            lblAccessDenied.TabIndex = 0;
            lblAccessDenied.Text = "\"Access Denied! You don't have permission to view the client list.\\r\\nContact your Admin.\";";
            lblAccessDenied.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblClientCountLabel
            // 
            lblClientCountLabel.AutoSize = true;
            lblClientCountLabel.Location = new Point(64, 98);
            lblClientCountLabel.Name = "lblClientCountLabel";
            lblClientCountLabel.Size = new Size(51, 15);
            lblClientCountLabel.TabIndex = 7;
            lblClientCountLabel.Text = "Client(s)";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlText;
            label3.Location = new Point(33, 35);
            label3.Name = "label3";
            label3.Size = new Size(71, 25);
            label3.TabIndex = 2;
            label3.Text = "Clients";
            // 
            // ClientControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlClients);
            Name = "ClientControl";
            Size = new Size(1141, 673);
            Load += ClientControl_Load;
            pnlClients.ResumeLayout(false);
            pnlClients.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAllClients).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlClients;
        private TextBox txtSearch;
        private Label lblClientsCount;
        private Panel panel4;
        private Label lblClientCountLabel;
        private Label label3;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button btnAddClient;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private DataGridView dgvAllClients;
        private Label lblAccessDenied;
    }
}
