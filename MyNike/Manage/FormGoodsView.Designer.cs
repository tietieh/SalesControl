namespace MyNike.Manage
{
    partial class FormGoodsView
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtCode = new TextBox();
            cbType = new ComboBox();
            label4 = new Label();
            txtName = new TextBox();
            btSearch = new Button();
            label5 = new Label();
            label6 = new Label();
            dTPStart = new DateTimePicker();
            dTPEnd = new DateTimePicker();
            cbSelectTime = new ComboBox();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            Column9 = new DataGridViewTextBoxColumn();
            lblCount = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 18);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 0;
            label1.Text = "查询条件";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 48);
            label2.Name = "label2";
            label2.Size = new Size(105, 20);
            label2.TabIndex = 1;
            label2.Text = "货号/条形码：";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(76, 85);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 2;
            label3.Text = "分类：";
            // 
            // txtCode
            // 
            txtCode.Location = new Point(125, 45);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(167, 27);
            txtCode.TabIndex = 3;
            // 
            // cbType
            // 
            cbType.FormattingEnabled = true;
            cbType.Location = new Point(125, 81);
            cbType.Name = "cbType";
            cbType.Size = new Size(167, 28);
            cbType.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(317, 48);
            label4.Name = "label4";
            label4.Size = new Size(84, 20);
            label4.TabIndex = 5;
            label4.Text = "商品名称：";
            // 
            // txtName
            // 
            txtName.Location = new Point(401, 45);
            txtName.Name = "txtName";
            txtName.Size = new Size(167, 27);
            txtName.TabIndex = 3;
            // 
            // btSearch
            // 
            btSearch.Location = new Point(317, 81);
            btSearch.Name = "btSearch";
            btSearch.Size = new Size(94, 29);
            btSearch.TabIndex = 6;
            btSearch.Text = "查询";
            btSearch.UseVisualStyleBackColor = true;
            btSearch.Click += btSearch_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(610, 48);
            label5.Name = "label5";
            label5.Size = new Size(84, 20);
            label5.TabIndex = 7;
            label5.Text = "入库时间：";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(856, 48);
            label6.Name = "label6";
            label6.Size = new Size(24, 20);
            label6.TabIndex = 8;
            label6.Text = "至";
            // 
            // dTPStart
            // 
            dTPStart.Location = new Point(688, 46);
            dTPStart.Name = "dTPStart";
            dTPStart.Size = new Size(162, 27);
            dTPStart.TabIndex = 9;
            // 
            // dTPEnd
            // 
            dTPEnd.Location = new Point(886, 46);
            dTPEnd.Name = "dTPEnd";
            dTPEnd.Size = new Size(164, 27);
            dTPEnd.TabIndex = 10;
            // 
            // cbSelectTime
            // 
            cbSelectTime.FormattingEnabled = true;
            cbSelectTime.Items.AddRange(new object[] { "全部", "本日", "本周", "本月", "本年" });
            cbSelectTime.Location = new Point(1084, 45);
            cbSelectTime.Name = "cbSelectTime";
            cbSelectTime.Size = new Size(88, 28);
            cbSelectTime.TabIndex = 11;
            cbSelectTime.Text = "全部";
            cbSelectTime.SelectedIndexChanged += cbSelectTime_SelectedIndexChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 255, 192);
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7, Column8, Column9 });
            dataGridView1.Location = new Point(1, 127);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1193, 323);
            dataGridView1.TabIndex = 12;
            // 
            // Column1
            // 
            Column1.DataPropertyName = "GoodsID";
            Column1.HeaderText = "ID";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.DataPropertyName = "BarCode";
            Column2.HeaderText = "货号/条形码";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.DataPropertyName = "GoodsName";
            Column3.HeaderText = "商品名称";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.DataPropertyName = "TypeName";
            Column4.HeaderText = "商品类别";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            Column4.Width = 125;
            // 
            // Column5
            // 
            Column5.DataPropertyName = "StorePrice";
            Column5.HeaderText = "进货价";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            Column5.Width = 125;
            // 
            // Column6
            // 
            Column6.DataPropertyName = "SalePrice";
            Column6.HeaderText = "零售价";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            Column6.Width = 125;
            // 
            // Column7
            // 
            Column7.DataPropertyName = "Discount";
            Column7.HeaderText = "折扣";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.ReadOnly = true;
            Column7.Width = 125;
            // 
            // Column8
            // 
            Column8.DataPropertyName = "StockNum";
            Column8.HeaderText = "当前库存";
            Column8.MinimumWidth = 6;
            Column8.Name = "Column8";
            Column8.ReadOnly = true;
            Column8.Width = 125;
            // 
            // Column9
            // 
            Column9.DataPropertyName = "StockDate";
            Column9.HeaderText = "入库时间";
            Column9.MinimumWidth = 6;
            Column9.Name = "Column9";
            Column9.ReadOnly = true;
            Column9.Width = 140;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft YaHei UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblCount.Location = new Point(434, 79);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(106, 31);
            lblCount.TabIndex = 13;
            lblCount.Text = "记录行数";
            // 
            // FormGoodsView
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1196, 450);
            Controls.Add(lblCount);
            Controls.Add(dataGridView1);
            Controls.Add(cbSelectTime);
            Controls.Add(dTPEnd);
            Controls.Add(dTPStart);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(btSearch);
            Controls.Add(label4);
            Controls.Add(cbType);
            Controls.Add(txtName);
            Controls.Add(txtCode);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormGoodsView";
            StartPosition = FormStartPosition.CenterParent;
            Text = "商品浏览";
            Load += FormGoodsView_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtCode;
        private ComboBox cbType;
        private Label label4;
        private TextBox txtName;
        private Button btSearch;
        private Label label5;
        private Label label6;
        private DateTimePicker dTPStart;
        private DateTimePicker dTPEnd;
        private ComboBox cbSelectTime;
        private DataGridView dataGridView1;
        private Label lblCount;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn Column9;
    }
}