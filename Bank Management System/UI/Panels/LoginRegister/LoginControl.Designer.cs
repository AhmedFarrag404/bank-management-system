namespace Bank_Management_System.UI.Panels.LoginRegister
{
    partial class LoginControl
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
            lblLoginsCount = new Label();
            panel4 = new Panel();
            dgvAllLogins = new DataGridView();
            label4 = new Label();
            btnRefresh = new Button();
            label3 = new Label();
            pnlClients.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAllLogins).BeginInit();
            SuspendLayout();
            // 
            // pnlClients
            // 
            pnlClients.BackColor = Color.FromArgb(243, 244, 246);
            pnlClients.Controls.Add(lblLoginsCount);
            pnlClients.Controls.Add(panel4);
            pnlClients.Controls.Add(label4);
            pnlClients.Controls.Add(btnRefresh);
            pnlClients.Controls.Add(label3);
            pnlClients.Dock = DockStyle.Fill;
            pnlClients.Location = new Point(0, 0);
            pnlClients.Name = "pnlClients";
            pnlClients.Size = new Size(1141, 673);
            pnlClients.TabIndex = 5;
            // 
            // lblLoginsCount
            // 
            lblLoginsCount.AutoSize = true;
            lblLoginsCount.Location = new Point(36, 98);
            lblLoginsCount.Name = "lblLoginsCount";
            lblLoginsCount.Size = new Size(13, 15);
            lblLoginsCount.TabIndex = 8;
            lblLoginsCount.Text = "0";
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(dgvAllLogins);
            panel4.Location = new Point(26, 129);
            panel4.Name = "panel4";
            panel4.Size = new Size(1255, 586);
            panel4.TabIndex = 0;
            // 
            // dgvAllLogins
            // 
            dgvAllLogins.AllowUserToAddRows = false;
            dgvAllLogins.AllowUserToDeleteRows = false;
            dgvAllLogins.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dgvAllLogins.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvAllLogins.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAllLogins.BackgroundColor = Color.White;
            dgvAllLogins.BorderStyle = BorderStyle.None;
            dgvAllLogins.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvAllLogins.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvAllLogins.ColumnHeadersHeight = 32;
            dgvAllLogins.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvAllLogins.DefaultCellStyle = dataGridViewCellStyle3;
            dgvAllLogins.EnableHeadersVisualStyles = false;
            dgvAllLogins.GridColor = Color.FromArgb(209, 213, 219);
            dgvAllLogins.Location = new Point(24, 17);
            dgvAllLogins.Name = "dgvAllLogins";
            dgvAllLogins.ReadOnly = true;
            dgvAllLogins.RowHeadersVisible = false;
            dgvAllLogins.RowHeadersWidth = 51;
            dgvAllLogins.RowTemplate.Height = 30;
            dgvAllLogins.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAllLogins.Size = new Size(1209, 560);
            dgvAllLogins.TabIndex = 0;
            dgvAllLogins.CellFormatting += dgvAllLogins_CellFormatting;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(50, 98);
            label4.Name = "label4";
            label4.Size = new Size(90, 15);
            label4.TabIndex = 7;
            label4.Text = "Login Record(s)";
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.White;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(204, 36);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 33);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(33, 38);
            label3.Name = "label3";
            label3.Size = new Size(148, 25);
            label3.TabIndex = 2;
            label3.Text = "Login Resgister";
            // 
            // LoginControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlClients);
            Name = "LoginControl";
            Size = new Size(1141, 673);
            Load += LoginControl_Load;
            pnlClients.ResumeLayout(false);
            pnlClients.PerformLayout();
            panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAllLogins).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlClients;
        private Label lblLoginsCount;
        private Panel panel4;
        private DataGridView dgvAllLogins;
        private Label label4;
        private Button btnRefresh;
        private Label label3;
    }
}
