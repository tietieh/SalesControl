namespace MyNike.Manage
{
    partial class FormCash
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
            txtCode = new TextBox();
            label2 = new Label();
            cbSalesMan = new ComboBox();
            label3 = new Label();
            lblReceiptsCode = new Label();
            lvGoods = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            splitContainer1 = new SplitContainer();
            lblSumMoney = new Label();
            lblNumber = new Label();
            lblCashMan = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            button1 = new Button();
            txtChanged = new TextBox();
            txtReceived = new TextBox();
            txtReceiving = new TextBox();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            columnHeader8 = new ColumnHeader();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(161, 30);
            label1.TabIndex = 0;
            label1.Text = "货号/条形码：";
            // 
            // txtCode
            // 
            txtCode.Font = new Font("Microsoft YaHei UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 134);
            txtCode.Location = new Point(164, 6);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(226, 37);
            txtCode.TabIndex = 1;
            txtCode.KeyPress += txtCode_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label2.Location = new Point(419, 9);
            label2.Name = "label2";
            label2.Size = new Size(105, 30);
            label2.TabIndex = 0;
            label2.Text = "导购员：";
            // 
            // cbSalesMan
            // 
            cbSalesMan.Font = new Font("Microsoft YaHei UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 134);
            cbSalesMan.FormattingEnabled = true;
            cbSalesMan.Location = new Point(516, 6);
            cbSalesMan.Name = "cbSalesMan";
            cbSalesMan.Size = new Size(151, 38);
            cbSalesMan.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label3.Location = new Point(703, 9);
            label3.Name = "label3";
            label3.Size = new Size(151, 30);
            label3.TabIndex = 0;
            label3.Text = "小票流水号：";
            // 
            // lblReceiptsCode
            // 
            lblReceiptsCode.AutoSize = true;
            lblReceiptsCode.Font = new Font("Microsoft YaHei UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblReceiptsCode.Location = new Point(860, 9);
            lblReceiptsCode.Name = "lblReceiptsCode";
            lblReceiptsCode.Size = new Size(113, 30);
            lblReceiptsCode.TabIndex = 0;
            lblReceiptsCode.Text = "**********";
            // 
            // lvGoods
            // 
            lvGoods.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvGoods.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6, columnHeader7, columnHeader8 });
            lvGoods.Font = new Font("Microsoft YaHei UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lvGoods.FullRowSelect = true;
            lvGoods.Location = new Point(0, 55);
            lvGoods.Name = "lvGoods";
            lvGoods.Size = new Size(1404, 306);
            lvGoods.TabIndex = 3;
            lvGoods.UseCompatibleStateImageBehavior = false;
            lvGoods.View = View.Details;
            lvGoods.KeyPress += lvGoods_KeyPress;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "条码";
            columnHeader1.Width = 150;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "商品名称";
            columnHeader2.Width = 500;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "商品类别";
            columnHeader3.Width = 150;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "零售价";
            columnHeader4.Width = 150;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "折扣";
            columnHeader5.Width = 150;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "折后价";
            columnHeader6.Width = 150;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "数量";
            columnHeader7.Width = 150;
            // 
            // splitContainer1
            // 
            splitContainer1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            splitContainer1.Location = new Point(2, 363);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.BackColor = SystemColors.ActiveBorder;
            splitContainer1.Panel1.Controls.Add(lblSumMoney);
            splitContainer1.Panel1.Controls.Add(lblNumber);
            splitContainer1.Panel1.Controls.Add(lblCashMan);
            splitContainer1.Panel1.Controls.Add(label7);
            splitContainer1.Panel1.Controls.Add(label6);
            splitContainer1.Panel1.Controls.Add(label5);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.BackColor = SystemColors.ActiveCaption;
            splitContainer1.Panel2.Controls.Add(button1);
            splitContainer1.Panel2.Controls.Add(txtChanged);
            splitContainer1.Panel2.Controls.Add(txtReceived);
            splitContainer1.Panel2.Controls.Add(txtReceiving);
            splitContainer1.Panel2.Controls.Add(label12);
            splitContainer1.Panel2.Controls.Add(label11);
            splitContainer1.Panel2.Controls.Add(label10);
            splitContainer1.Size = new Size(1402, 266);
            splitContainer1.SplitterDistance = 701;
            splitContainer1.TabIndex = 4;
            // 
            // lblSumMoney
            // 
            lblSumMoney.AutoSize = true;
            lblSumMoney.Font = new Font("Microsoft YaHei UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblSumMoney.Location = new Point(99, 71);
            lblSumMoney.Name = "lblSumMoney";
            lblSumMoney.Size = new Size(169, 48);
            lblSumMoney.TabIndex = 0;
            lblSumMoney.Text = "￥0.00元";
            // 
            // lblNumber
            // 
            lblNumber.AutoSize = true;
            lblNumber.Font = new Font("Microsoft YaHei UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblNumber.Location = new Point(200, 162);
            lblNumber.Name = "lblNumber";
            lblNumber.Size = new Size(42, 48);
            lblNumber.TabIndex = 0;
            lblNumber.Text = "0";
            // 
            // lblCashMan
            // 
            lblCashMan.AutoSize = true;
            lblCashMan.Font = new Font("Microsoft YaHei UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblCashMan.Location = new Point(529, 162);
            lblCashMan.Name = "lblCashMan";
            lblCashMan.Size = new Size(71, 48);
            lblCashMan.TabIndex = 0;
            lblCashMan.Text = "***";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft YaHei UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label7.Location = new Point(355, 162);
            label7.Name = "label7";
            label7.Size = new Size(168, 48);
            label7.TabIndex = 0;
            label7.Text = "收银员：";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft YaHei UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label6.Location = new Point(10, 162);
            label6.Name = "label6";
            label6.Size = new Size(205, 48);
            label6.TabIndex = 0;
            label6.Text = "商品数量：";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft YaHei UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label5.Location = new Point(10, 71);
            label5.Name = "label5";
            label5.Size = new Size(94, 48);
            label5.TabIndex = 0;
            label5.Text = "共：";
            // 
            // button1
            // 
            button1.Font = new Font("Microsoft YaHei UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 134);
            button1.Location = new Point(484, 98);
            button1.Name = "button1";
            button1.Size = new Size(145, 66);
            button1.TabIndex = 2;
            button1.Text = "结   算";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtChanged
            // 
            txtChanged.Font = new Font("Microsoft YaHei UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 134);
            txtChanged.Location = new Point(153, 175);
            txtChanged.Name = "txtChanged";
            txtChanged.Size = new Size(200, 54);
            txtChanged.TabIndex = 1;
            // 
            // txtReceived
            // 
            txtReceived.Font = new Font("Microsoft YaHei UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 134);
            txtReceived.Location = new Point(153, 105);
            txtReceived.Name = "txtReceived";
            txtReceived.Size = new Size(200, 54);
            txtReceived.TabIndex = 1;
            txtReceived.KeyPress += txtReceived_KeyPress;
            // 
            // txtReceiving
            // 
            txtReceiving.Font = new Font("Microsoft YaHei UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 134);
            txtReceiving.Location = new Point(153, 36);
            txtReceiving.Name = "txtReceiving";
            txtReceiving.Size = new Size(200, 54);
            txtReceiving.TabIndex = 1;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft YaHei UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label12.Location = new Point(38, 175);
            label12.Name = "label12";
            label12.Size = new Size(131, 48);
            label12.TabIndex = 0;
            label12.Text = "找零：";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft YaHei UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label11.Location = new Point(38, 105);
            label11.Name = "label11";
            label11.Size = new Size(131, 48);
            label11.TabIndex = 0;
            label11.Text = "实收：";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft YaHei UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label10.Location = new Point(38, 36);
            label10.Name = "label10";
            label10.Size = new Size(131, 48);
            label10.TabIndex = 0;
            label10.Text = "应收：";
            // 
            // columnHeader8
            // 
            columnHeader8.Text = "编号";
            columnHeader8.Width = 0;
            // 
            // FormCash
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1406, 628);
            Controls.Add(splitContainer1);
            Controls.Add(lvGoods);
            Controls.Add(cbSalesMan);
            Controls.Add(txtCode);
            Controls.Add(lblReceiptsCode);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormCash";
            Text = "收银台";
            WindowState = FormWindowState.Maximized;
            FormClosed += FormCash_FormClosed;
            Load += FormCash_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtCode;
        private Label label2;
        private ComboBox cbSalesMan;
        private Label label3;
        private Label lblReceiptsCode;
        private ListView lvGoods;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
        private SplitContainer splitContainer1;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label lblCashMan;
        private Label lblNumber;
        private Button button1;
        private TextBox txtChanged;
        private TextBox txtReceived;
        private TextBox txtReceiving;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label lblSumMoney;
        private ColumnHeader columnHeader8;
    }
}