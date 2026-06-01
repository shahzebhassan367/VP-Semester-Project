namespace SplitPay.Admin
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            dataGridView2 = new DataGridView();
            dataGridViewUsers = new DataGridView();
            tabPage2 = new TabPage();
            tabPage3 = new TabPage();
            dataGridViewExpenses = new DataGridView();
            btnRefreshUsers = new Button();
            dataGridViewGroups = new DataGridView();
            btnRefreshGroups = new Button();
            btnRefreshExpenses = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUsers).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewExpenses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewGroups).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Location = new Point(242, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1142, 555);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(btnRefreshExpenses);
            tabPage1.Controls.Add(dataGridView2);
            tabPage1.Controls.Add(dataGridViewUsers);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1134, 522);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "User";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Dock = DockStyle.Fill;
            dataGridView2.Location = new Point(3, 3);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(1128, 516);
            dataGridView2.TabIndex = 1;
            // 
            // dataGridViewUsers
            // 
            dataGridViewUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewUsers.Location = new Point(-218, -118);
            dataGridViewUsers.Name = "dataGridViewUsers";
            dataGridViewUsers.RowHeadersWidth = 51;
            dataGridViewUsers.Size = new Size(1420, 469);
            dataGridViewUsers.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1134, 522);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Groups";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(dataGridViewExpenses);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(1134, 522);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Expenses";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // dataGridViewExpenses
            // 
            dataGridViewExpenses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewExpenses.Location = new Point(511, 16);
            dataGridViewExpenses.Name = "dataGridViewExpenses";
            dataGridViewExpenses.RowHeadersWidth = 51;
            dataGridViewExpenses.Size = new Size(414, 433);
            dataGridViewExpenses.TabIndex = 0;
            // 
            // btnRefreshUsers
            // 
            btnRefreshUsers.Location = new Point(116, 255);
            btnRefreshUsers.Name = "btnRefreshUsers";
            btnRefreshUsers.Size = new Size(58, 29);
            btnRefreshUsers.TabIndex = 2;
            btnRefreshUsers.Text = "Refresh Users";
            btnRefreshUsers.UseVisualStyleBackColor = true;
            btnRefreshUsers.Click += btnRefreshUsers_Click_1;
            // 
            // dataGridViewGroups
            // 
            dataGridViewGroups.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewGroups.Location = new Point(0, 0);
            dataGridViewGroups.Name = "dataGridViewGroups";
            dataGridViewGroups.RowHeadersWidth = 51;
            dataGridViewGroups.Size = new Size(247, 700);
            dataGridViewGroups.TabIndex = 3;
            // 
            // btnRefreshGroups
            // 
            btnRefreshGroups.Location = new Point(44, 377);
            btnRefreshGroups.Name = "btnRefreshGroups";
            btnRefreshGroups.Size = new Size(94, 29);
            btnRefreshGroups.TabIndex = 4;
            btnRefreshGroups.Text = "Refresh Groups";
            btnRefreshGroups.UseVisualStyleBackColor = true;
            btnRefreshGroups.Click += btnRefreshGroups_Click_1;
            // 
            // btnRefreshExpenses
            // 
            btnRefreshExpenses.Location = new Point(109, 348);
            btnRefreshExpenses.Name = "btnRefreshExpenses";
            btnRefreshExpenses.Size = new Size(94, 29);
            btnRefreshExpenses.TabIndex = 5;
            btnRefreshExpenses.Text = "Refresh Expenses";
            btnRefreshExpenses.UseVisualStyleBackColor = true;
            btnRefreshExpenses.Click += btnRefreshExpenses_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1379, 816);
            Controls.Add(btnRefreshGroups);
            Controls.Add(dataGridViewGroups);
            Controls.Add(btnRefreshUsers);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUsers).EndInit();
            tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewExpenses).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewGroups).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private DataGridView dataGridView2;
        private DataGridView dataGridViewUsers;
        private Button btnRefreshUsers;
        private DataGridView dataGridViewGroups;
        private Button btnRefreshGroups;
        private DataGridView dataGridViewExpenses;
        private Button btnRefreshExpenses;
    }
}
