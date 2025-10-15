namespace MyNike.Basic
{
    partial class FormSalesMan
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
            components = new System.ComponentModel.Container();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            contextMenuStrip1 = new ContextMenuStrip(components);
            删除ToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtName = new TextBox();
            txtMobile = new TextBox();
            txtPwd = new TextBox();
            cbGender = new ComboBox();
            label6 = new Label();
            txtWage = new TextBox();
            label7 = new Label();
            txtRate = new TextBox();
            label8 = new Label();
            cbRole = new ComboBox();
            button1 = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7 });
            dataGridView1.ContextMenuStrip = contextMenuStrip1;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(803, 383);
            dataGridView1.TabIndex = 0;
            dataGridView1.Click += dataGridView1_Click;
            // 
            // Column1
            // 
            Column1.DataPropertyName = "SalesmanID";
            Column1.HeaderText = "员工编号";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Visible = false;
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.DataPropertyName = "SalesmanName";
            Column2.HeaderText = "员工姓名";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.DataPropertyName = "Mobile";
            Column3.HeaderText = "手机号码";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.DataPropertyName = "Gender";
            Column4.HeaderText = "性别";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            Column4.Width = 125;
            // 
            // Column5
            // 
            Column5.DataPropertyName = "Wage";
            Column5.HeaderText = "基本工资";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            Column5.Width = 125;
            // 
            // Column6
            // 
            Column6.DataPropertyName = "CommissionRate";
            Column6.HeaderText = "提成比例";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            Column6.Width = 125;
            // 
            // Column7
            // 
            Column7.DataPropertyName = "Role";
            Column7.HeaderText = "员工角色";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.ReadOnly = true;
            Column7.Width = 125;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { 删除ToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(109, 28);
            // 
            // 删除ToolStripMenuItem
            // 
            删除ToolStripMenuItem.Name = "删除ToolStripMenuItem";
            删除ToolStripMenuItem.Size = new Size(108, 24);
            删除ToolStripMenuItem.Text = "删除";
            删除ToolStripMenuItem.Click += 删除ToolStripMenuItem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(809, 9);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 1;
            label1.Text = "员工信息";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(840, 38);
            label2.Name = "label2";
            label2.Size = new Size(84, 20);
            label2.TabIndex = 2;
            label2.Text = "员工姓名：";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(840, 77);
            label3.Name = "label3";
            label3.Size = new Size(84, 20);
            label3.TabIndex = 2;
            label3.Text = "手机号码：";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(840, 119);
            label4.Name = "label4";
            label4.Size = new Size(86, 20);
            label4.TabIndex = 2;
            label4.Text = "密        码：";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(840, 165);
            label5.Name = "label5";
            label5.Size = new Size(86, 20);
            label5.TabIndex = 2;
            label5.Text = "性        别：";
            // 
            // txtName
            // 
            txtName.Location = new Point(919, 38);
            txtName.Name = "txtName";
            txtName.Size = new Size(181, 27);
            txtName.TabIndex = 3;
            // 
            // txtMobile
            // 
            txtMobile.Location = new Point(919, 75);
            txtMobile.Name = "txtMobile";
            txtMobile.Size = new Size(181, 27);
            txtMobile.TabIndex = 3;
            // 
            // txtPwd
            // 
            txtPwd.Location = new Point(919, 117);
            txtPwd.Name = "txtPwd";
            txtPwd.Size = new Size(181, 27);
            txtPwd.TabIndex = 3;
            txtPwd.UseSystemPasswordChar = true;
            // 
            // cbGender
            // 
            cbGender.FormattingEnabled = true;
            cbGender.Location = new Point(919, 162);
            cbGender.Name = "cbGender";
            cbGender.Size = new Size(181, 28);
            cbGender.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(840, 202);
            label6.Name = "label6";
            label6.Size = new Size(84, 20);
            label6.TabIndex = 2;
            label6.Text = "基本工资：";
            // 
            // txtWage
            // 
            txtWage.Location = new Point(919, 200);
            txtWage.Name = "txtWage";
            txtWage.Size = new Size(181, 27);
            txtWage.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(840, 239);
            label7.Name = "label7";
            label7.Size = new Size(84, 20);
            label7.TabIndex = 2;
            label7.Text = "提成比例：";
            // 
            // txtRate
            // 
            txtRate.Location = new Point(919, 237);
            txtRate.Name = "txtRate";
            txtRate.Size = new Size(181, 27);
            txtRate.TabIndex = 3;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(840, 276);
            label8.Name = "label8";
            label8.Size = new Size(84, 20);
            label8.TabIndex = 2;
            label8.Text = "员工角色：";
            // 
            // cbRole
            // 
            cbRole.FormattingEnabled = true;
            cbRole.Location = new Point(919, 276);
            cbRole.Name = "cbRole";
            cbRole.Size = new Size(181, 28);
            cbRole.TabIndex = 4;
            // 
            // button1
            // 
            button1.Location = new Point(840, 331);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 5;
            button1.Text = "新增员工";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(1006, 331);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 5;
            button2.Text = "修改员工";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // FormSalesMan
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1148, 386);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(cbRole);
            Controls.Add(cbGender);
            Controls.Add(txtPwd);
            Controls.Add(txtRate);
            Controls.Add(txtWage);
            Controls.Add(txtMobile);
            Controls.Add(label8);
            Controls.Add(txtName);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormSalesMan";
            StartPosition = FormStartPosition.CenterParent;
            Text = "员工管理";
            Load += FormSalesMan_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtName;
        private TextBox txtMobile;
        private TextBox txtPwd;
        private ComboBox cbGender;
        private Label label6;
        private TextBox txtWage;
        private Label label7;
        private TextBox txtRate;
        private Label label8;
        private ComboBox cbRole;
        private Button button1;
        private Button button2;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem 删除ToolStripMenuItem;
    }
}