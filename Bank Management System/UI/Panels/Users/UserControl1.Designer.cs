namespace Bank_Management_System.UI.Panels.Users
{
    partial class UserControl1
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
            txtSearch = new TextBox();
            lblUserCount = new Label();
            panel4 = new Panel();
            dgvAllUsers = new DataGridView();
            label4 = new Label();
            btnRefresh = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAddUser = new Button();
            label3 = new Label();
            pnlClients.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAllUsers).BeginInit();
            SuspendLayout();
            // 
            // pnlClients
            // 
            pnlClients.BackColor = Color.FromArgb(243, 244, 246);
            pnlClients.Controls.Add(txtSearch);
            pnlClients.Controls.Add(lblUserCount);
            pnlClients.Controls.Add(panel4);
            pnlClients.Controls.Add(label4);
            pnlClients.Controls.Add(btnRefresh);
            pnlClients.Controls.Add(btnDelete);
            pnlClients.Controls.Add(btnEdit);
            pnlClients.Controls.Add(btnAddUser);
            pnlClients.Controls.Add(label3);
            pnlClients.Dock = DockStyle.Fill;
            pnlClients.Location = new Point(0, 0);
            pnlClients.Name = "pnlClients";
            pnlClients.Size = new Size(1141, 673);
            pnlClients.TabIndex = 4;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Location = new Point(126, 38);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by username or name...";
            txtSearch.Size = new Size(239, 23);
            txtSearch.TabIndex = 9;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblUserCount
            // 
            lblUserCount.AutoSize = true;
            lblUserCount.Location = new Point(36, 98);
            lblUserCount.Name = "lblUserCount";
            lblUserCount.Size = new Size(13, 15);
            lblUserCount.TabIndex = 8;
            lblUserCount.Text = "0";
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(dgvAllUsers);
            panel4.Location = new Point(26, 129);
            panel4.Name = "panel4";
            panel4.Size = new Size(1255, 586);
            panel4.TabIndex = 0;
            // 
            // dgvAllUsers
            // 
            dgvAllUsers.AllowUserToAddRows = false;
            dgvAllUsers.AllowUserToDeleteRows = false;
            dgvAllUsers.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dgvAllUsers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvAllUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAllUsers.BackgroundColor = Color.White;
            dgvAllUsers.BorderStyle = BorderStyle.None;
            dgvAllUsers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvAllUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvAllUsers.ColumnHeadersHeight = 32;
            dgvAllUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvAllUsers.DefaultCellStyle = dataGridViewCellStyle3;
            dgvAllUsers.EnableHeadersVisualStyles = false;
            dgvAllUsers.GridColor = Color.FromArgb(209, 213, 219);
            dgvAllUsers.Location = new Point(24, 17);
            dgvAllUsers.Name = "dgvAllUsers";
            dgvAllUsers.ReadOnly = true;
            dgvAllUsers.RowHeadersVisible = false;
            dgvAllUsers.RowHeadersWidth = 51;
            dgvAllUsers.RowTemplate.Height = 30;
            dgvAllUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAllUsers.Size = new Size(1209, 560);
            dgvAllUsers.TabIndex = 0;
            dgvAllUsers.CellDoubleClick += dgvAllUsers_CellDoubleClick;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(64, 98);
            label4.Name = "label4";
            label4.Size = new Size(43, 15);
            label4.TabIndex = 7;
            label4.Text = "User(s)";
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.White;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(731, 33);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 33);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(623, 31);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 36);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(37, 99, 235);
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(515, 31);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(100, 36);
            btnEdit.TabIndex = 4;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAddUser
            // 
            btnAddUser.BackColor = Color.FromArgb(22, 163, 74);
            btnAddUser.Cursor = Cursors.Hand;
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddUser.ForeColor = Color.White;
            btnAddUser.Location = new Point(377, 31);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(130, 37);
            btnAddUser.TabIndex = 3;
            btnAddUser.Text = "+ Add User";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(33, 38);
            label3.Name = "label3";
            label3.Size = new Size(60, 25);
            label3.TabIndex = 2;
            label3.Text = "Users";
            // 
            // UserControl1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlClients);
            Name = "UserControl1";
            Size = new Size(1141, 673);
            Load += UserControl1_Load;
            pnlClients.ResumeLayout(false);
            pnlClients.PerformLayout();
            panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAllUsers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlClients;
        private TextBox txtSearch;
        private Label lblUserCount;
        private Panel panel4;
        private DataGridView dgvAllUsers;
        private Label label4;
        private Button btnRefresh;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAddUser;
        private Label label3;
    }
}
