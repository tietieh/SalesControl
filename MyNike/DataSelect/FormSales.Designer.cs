namespace MyNike.DataSelect
{
    partial class FormSales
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
            label1 = new Label();
            label2 = new Label();
            cbSalesMan = new ComboBox();
            label3 = new Label();
            dTPStart = new DateTimePicker();
            label4 = new Label();
            dTPEnd = new DateTimePicker();
            cbSelectTime = new ComboBox();
            button1 = new Button();
            dataGridView1 = new DataGridView();
            label5 = new Label();
            lblCount = new Label();
            lblMoney = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 16);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 0;
            label1.Text = "统计条件";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(86, 48);
            label2.Name = "label2";
            label2.Size = new Size(69, 20);
            label2.TabIndex = 1;
            label2.Text = "导购员：";
            // 
            // cbSalesMan
            // 
            cbSalesMan.FormattingEnabled = true;
            cbSalesMan.Location = new Point(160, 44);
            cbSalesMan.Name = "cbSalesMan";
            cbSalesMan.Size = new Size(151, 28);
            cbSalesMan.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(337, 49);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 3;
            label3.Text = "日期：";
            // 
            // dTPStart
            // 
            dTPStart.Location = new Point(389, 46);
            dTPStart.Name = "dTPStart";
            dTPStart.Size = new Size(164, 27);
            dTPStart.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(559, 49);
            label4.Name = "label4";
            label4.Size = new Size(24, 20);
            label4.TabIndex = 5;
            label4.Text = "至";
            // 
            // dTPEnd
            // 
            dTPEnd.Location = new Point(589, 46);
            dTPEnd.Name = "dTPEnd";
            dTPEnd.Size = new Size(163, 27);
            dTPEnd.TabIndex = 6;
            // 
            // cbSelectTime
            // 
            cbSelectTime.FormattingEnabled = true;
            cbSelectTime.Items.AddRange(new object[] { "本日", "本周", "本月", "本年" });
            cbSelectTime.Location = new Point(771, 46);
            cbSelectTime.Name = "cbSelectTime";
            cbSelectTime.Size = new Size(84, 28);
            cbSelectTime.TabIndex = 7;
            cbSelectTime.Text = "本日";
            cbSelectTime.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.Location = new Point(879, 46);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 8;
            button1.Text = "查    询";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(2, 95);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(988, 291);
            dataGridView1.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(19, 403);
            label5.Name = "label5";
            label5.Size = new Size(69, 20);
            label5.TabIndex = 10;
            label5.Text = "统计结果";
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft YaHei UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblCount.Location = new Point(19, 446);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(183, 36);
            lblCount.TabIndex = 11;
            lblCount.Text = "销售记录？条";
            // 
            // lblMoney
            // 
            lblMoney.AutoSize = true;
            lblMoney.Font = new Font("Microsoft YaHei UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblMoney.Location = new Point(19, 494);
            lblMoney.Name = "lblMoney";
            lblMoney.Size = new Size(379, 36);
            lblMoney.TabIndex = 11;
            lblMoney.Text = "销售金额￥？元，利润￥？元";
            // 
            // FormSales
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(991, 549);
            Controls.Add(lblMoney);
            Controls.Add(lblCount);
            Controls.Add(label5);
            Controls.Add(dataGridView1);
            Controls.Add(button1);
            Controls.Add(cbSelectTime);
            Controls.Add(dTPEnd);
            Controls.Add(label4);
            Controls.Add(dTPStart);
            Controls.Add(label3);
            Controls.Add(cbSalesMan);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormSales";
            Text = "销售统计";
            Load += FormSales_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ComboBox cbSalesMan;
        private Label label3;
        private DateTimePicker dTPStart;
        private Label label4;
        private DateTimePicker dTPEnd;
        private ComboBox cbSelectTime;
        private Button button1;
        private DataGridView dataGridView1;
        private Label label5;
        private Label lblCount;
        private Label lblMoney;
    }
}