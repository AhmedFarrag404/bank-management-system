namespace BankMangementSystem
{
    partial class BankSystem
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
            pnlMainMenu = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnClients = new Button();
            btnTransactions = new Button();
            btnManageUsers = new Button();
            btnShowLoginRegister = new Button();
            btnShowCurrencyExchange = new Button();
            btnLogout = new Button();
            label1 = new Label();
            pnlHeader = new Panel();
            label2 = new Label();
            lblCurrentUser = new Label();
            lblDate = new Label();
            pnlConent = new Panel();
            pnlMainMenu.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMainMenu
            // 
            pnlMainMenu.BackColor = Color.FromArgb(31, 41, 55);
            pnlMainMenu.Controls.Add(flowLayoutPanel1);
            pnlMainMenu.Controls.Add(btnLogout);
            pnlMainMenu.Controls.Add(label1);
            pnlMainMenu.Dock = DockStyle.Left;
            pnlMainMenu.Location = new Point(0, 0);
            pnlMainMenu.Name = "pnlMainMenu";
            pnlMainMenu.Size = new Size(230, 842);
            pnlMainMenu.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel1.Controls.Add(btnClients);
            flowLayoutPanel1.Controls.Add(btnTransactions);
            flowLayoutPanel1.Controls.Add(btnManageUsers);
            flowLayoutPanel1.Controls.Add(btnShowLoginRegister);
            flowLayoutPanel1.Controls.Add(btnShowCurrencyExchange);
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(3, 65);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(0, 10, 0, 0);
            flowLayoutPanel1.Size = new Size(227, 381);
            flowLayoutPanel1.TabIndex = 7;
            flowLayoutPanel1.WrapContents = false;
            // 
            // btnClients
            // 
            btnClients.Cursor = Cursors.Hand;
            btnClients.FlatAppearance.BorderSize = 0;
            btnClients.FlatStyle = FlatStyle.Flat;
            btnClients.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClients.ForeColor = SystemColors.Control;
            btnClients.Location = new Point(0, 10);
            btnClients.Margin = new Padding(0, 0, 0, 5);
            btnClients.Name = "btnClients";
            btnClients.Padding = new Padding(26, 0, 0, 0);
            btnClients.Size = new Size(225, 50);
            btnClients.TabIndex = 1;
            btnClients.Text = "Clients";
            btnClients.TextAlign = ContentAlignment.MiddleLeft;
            btnClients.UseVisualStyleBackColor = true;
            btnClients.Click += btnClients_Click_1;
            // 
            // btnTransactions
            // 
            btnTransactions.Cursor = Cursors.Hand;
            btnTransactions.FlatAppearance.BorderSize = 0;
            btnTransactions.FlatStyle = FlatStyle.Flat;
            btnTransactions.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTransactions.ForeColor = SystemColors.Control;
            btnTransactions.Location = new Point(0, 65);
            btnTransactions.Margin = new Padding(0, 0, 0, 5);
            btnTransactions.Name = "btnTransactions";
            btnTransactions.Padding = new Padding(26, 0, 0, 0);
            btnTransactions.Size = new Size(225, 50);
            btnTransactions.TabIndex = 2;
            btnTransactions.Text = "Transactions";
            btnTransactions.TextAlign = ContentAlignment.MiddleLeft;
            btnTransactions.UseVisualStyleBackColor = true;
            btnTransactions.Click += btnTransactions_Click;
            // 
            // btnManageUsers
            // 
            btnManageUsers.Cursor = Cursors.Hand;
            btnManageUsers.FlatAppearance.BorderSize = 0;
            btnManageUsers.FlatStyle = FlatStyle.Flat;
            btnManageUsers.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnManageUsers.ForeColor = SystemColors.Control;
            btnManageUsers.Location = new Point(0, 120);
            btnManageUsers.Margin = new Padding(0, 0, 0, 5);
            btnManageUsers.Name = "btnManageUsers";
            btnManageUsers.Padding = new Padding(26, 0, 0, 0);
            btnManageUsers.Size = new Size(225, 50);
            btnManageUsers.TabIndex = 3;
            btnManageUsers.Text = "Manage Users";
            btnManageUsers.TextAlign = ContentAlignment.MiddleLeft;
            btnManageUsers.UseVisualStyleBackColor = true;
            btnManageUsers.Click += btnManageUsers_Click_1;
            // 
            // btnShowLoginRegister
            // 
            btnShowLoginRegister.Cursor = Cursors.Hand;
            btnShowLoginRegister.FlatAppearance.BorderSize = 0;
            btnShowLoginRegister.FlatStyle = FlatStyle.Flat;
            btnShowLoginRegister.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnShowLoginRegister.ForeColor = SystemColors.Control;
            btnShowLoginRegister.Location = new Point(0, 175);
            btnShowLoginRegister.Margin = new Padding(0, 0, 0, 5);
            btnShowLoginRegister.Name = "btnShowLoginRegister";
            btnShowLoginRegister.Padding = new Padding(26, 0, 0, 0);
            btnShowLoginRegister.Size = new Size(225, 50);
            btnShowLoginRegister.TabIndex = 4;
            btnShowLoginRegister.Text = "Login Register";
            btnShowLoginRegister.TextAlign = ContentAlignment.MiddleLeft;
            btnShowLoginRegister.UseVisualStyleBackColor = true;
            btnShowLoginRegister.Click += btnShowLoginRegister_Click;
            // 
            // btnShowCurrencyExchange
            // 
            btnShowCurrencyExchange.Cursor = Cursors.Hand;
            btnShowCurrencyExchange.FlatAppearance.BorderSize = 0;
            btnShowCurrencyExchange.FlatStyle = FlatStyle.Flat;
            btnShowCurrencyExchange.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnShowCurrencyExchange.ForeColor = SystemColors.Control;
            btnShowCurrencyExchange.Location = new Point(0, 230);
            btnShowCurrencyExchange.Margin = new Padding(0, 0, 0, 5);
            btnShowCurrencyExchange.Name = "btnShowCurrencyExchange";
            btnShowCurrencyExchange.Padding = new Padding(26, 0, 0, 0);
            btnShowCurrencyExchange.Size = new Size(225, 50);
            btnShowCurrencyExchange.TabIndex = 5;
            btnShowCurrencyExchange.Text = "Currency Exchange";
            btnShowCurrencyExchange.TextAlign = ContentAlignment.MiddleLeft;
            btnShowCurrencyExchange.UseVisualStyleBackColor = true;
            btnShowCurrencyExchange.Click += btnShowCurrencyExchange_Click;
            // 
            // btnLogout
            // 
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.FromArgb(252, 165, 165);
            btnLogout.Location = new Point(0, 782);
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(16, 0, 0, 0);
            btnLogout.Size = new Size(230, 60);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(30, 20);
            label1.Name = "label1";
            label1.Size = new Size(94, 19);
            label1.TabIndex = 0;
            label1.Text = "Bank System";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(label2);
            pnlHeader.Controls.Add(lblCurrentUser);
            pnlHeader.Controls.Add(lblDate);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(230, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1310, 53);
            pnlHeader.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(26, 0);
            label2.Name = "label2";
            label2.Size = new Size(47, 19);
            label2.TabIndex = 2;
            label2.Text = "User :";
            // 
            // lblCurrentUser
            // 
            lblCurrentUser.AutoSize = true;
            lblCurrentUser.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentUser.Location = new Point(70, 0);
            lblCurrentUser.Name = "lblCurrentUser";
            lblCurrentUser.Size = new Size(39, 19);
            lblCurrentUser.TabIndex = 1;
            lblCurrentUser.Text = "User";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(1100, 9);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(38, 19);
            lblDate.TabIndex = 0;
            lblDate.Text = "Date";
            // 
            // pnlConent
            // 
            pnlConent.BackColor = Color.FromArgb(243, 244, 246);
            pnlConent.Dock = DockStyle.Fill;
            pnlConent.Location = new Point(230, 53);
            pnlConent.Name = "pnlConent";
            pnlConent.Size = new Size(1310, 789);
            pnlConent.TabIndex = 2;
            // 
            // BankSystem
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1540, 842);
            Controls.Add(pnlConent);
            Controls.Add(pnlHeader);
            Controls.Add(pnlMainMenu);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 5, 3, 5);
            Name = "BankSystem";
            Text = "Bank System";
            WindowState = FormWindowState.Maximized;
            Load += BankSystem_Load;
            pnlMainMenu.ResumeLayout(false);
            pnlMainMenu.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMainMenu;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlConent;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lblCurrentUser;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button btnShowCurrencyExchange;
        private System.Windows.Forms.Label lblClientsCount;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtSearch;
        private DataGridView dgvAllClients;
        private Label label2;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button button5;
        private Button btnShowLoginRegister;
        private Button btnManageUsers;
        private Button btnTransactions;
        private Button btnClients;
    }
}

