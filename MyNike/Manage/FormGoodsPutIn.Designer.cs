namespace MyNike.Manage
{
    partial class FormGoodsPutIn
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
            label3 = new Label();
            txtCode = new TextBox();
            txtName = new TextBox();
            btRead = new Button();
            label4 = new Label();
            cbType = new ComboBox();
            label5 = new Label();
            txtStorePrice = new TextBox();
            label6 = new Label();
            txtSalePrice = new TextBox();
            label7 = new Label();
            txtDiscount = new TextBox();
            label8 = new Label();
            txtNumber = new TextBox();
            label9 = new Label();
            btPutIn = new Button();
            btCancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 20);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 0;
            label1.Text = "入库信息";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(52, 56);
            label2.Name = "label2";
            label2.Size = new Size(105, 20);
            label2.TabIndex = 1;
            label2.Text = "货号/条形码：";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(72, 97);
            label3.Name = "label3";
            label3.Size = new Size(84, 20);
            label3.TabIndex = 2;
            label3.Text = "商品名称：";
            // 
            // txtCode
            // 
            txtCode.Location = new Point(162, 53);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(210, 27);
            txtCode.TabIndex = 3;
            // 
            // txtName
            // 
            txtName.Location = new Point(162, 94);
            txtName.Name = "txtName";
            txtName.Size = new Size(319, 27);
            txtName.TabIndex = 3;
            // 
            // btRead
            // 
            btRead.Location = new Point(387, 52);
            btRead.Name = "btRead";
            btRead.Size = new Size(94, 29);
            btRead.TabIndex = 4;
            btRead.Text = "读取信息";
            btRead.UseVisualStyleBackColor = true;
            btRead.Click += btRead_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(73, 139);
            label4.Name = "label4";
            label4.Size = new Size(84, 20);
            label4.TabIndex = 2;
            label4.Text = "商品分类：";
            // 
            // cbType
            // 
            cbType.FormattingEnabled = true;
            cbType.Location = new Point(162, 135);
            cbType.Name = "cbType";
            cbType.Size = new Size(151, 28);
            cbType.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(72, 179);
            label5.Name = "label5";
            label5.Size = new Size(84, 20);
            label5.TabIndex = 2;
            label5.Text = "进货价格：";
            // 
            // txtStorePrice
            // 
            txtStorePrice.Location = new Point(162, 176);
            txtStorePrice.Name = "txtStorePrice";
            txtStorePrice.Size = new Size(151, 27);
            txtStorePrice.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(72, 224);
            label6.Name = "label6";
            label6.Size = new Size(84, 20);
            label6.TabIndex = 2;
            label6.Text = "销售价格：";
            // 
            // txtSalePrice
            // 
            txtSalePrice.Location = new Point(162, 221);
            txtSalePrice.Name = "txtSalePrice";
            txtSalePrice.Size = new Size(151, 27);
            txtSalePrice.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(102, 266);
            label7.Name = "label7";
            label7.Size = new Size(54, 20);
            label7.TabIndex = 7;
            label7.Text = "折扣：";
            // 
            // txtDiscount
            // 
            txtDiscount.Location = new Point(162, 263);
            txtDiscount.Name = "txtDiscount";
            txtDiscount.Size = new Size(75, 27);
            txtDiscount.TabIndex = 8;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(42, 306);
            label8.Name = "label8";
            label8.Size = new Size(114, 20);
            label8.TabIndex = 9;
            label8.Text = "本次入库数量：";
            // 
            // txtNumber
            // 
            txtNumber.Location = new Point(162, 303);
            txtNumber.Name = "txtNumber";
            txtNumber.Size = new Size(75, 27);
            txtNumber.TabIndex = 8;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.Red;
            label9.Location = new Point(243, 266);
            label9.Name = "label9";
            label9.Size = new Size(244, 20);
            label9.TabIndex = 10;
            label9.Text = "0到1之间的小数，比如0.8代表八折";
            // 
            // btPutIn
            // 
            btPutIn.Location = new Point(124, 379);
            btPutIn.Name = "btPutIn";
            btPutIn.Size = new Size(94, 29);
            btPutIn.TabIndex = 11;
            btPutIn.Text = "入库";
            btPutIn.UseVisualStyleBackColor = true;
            btPutIn.Click += btPutIn_Click;
            // 
            // btCancel
            // 
            btCancel.Location = new Point(278, 379);
            btCancel.Name = "btCancel";
            btCancel.Size = new Size(94, 29);
            btCancel.TabIndex = 12;
            btCancel.Text = "取消";
            btCancel.UseVisualStyleBackColor = true;
            btCancel.Click += btCancel_Click;
            // 
            // FormGoodsPutIn
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(526, 450);
            Controls.Add(btCancel);
            Controls.Add(btPutIn);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(txtNumber);
            Controls.Add(txtDiscount);
            Controls.Add(label7);
            Controls.Add(txtSalePrice);
            Controls.Add(txtStorePrice);
            Controls.Add(cbType);
            Controls.Add(btRead);
            Controls.Add(txtName);
            Controls.Add(label6);
            Controls.Add(txtCode);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormGoodsPutIn";
            StartPosition = FormStartPosition.CenterParent;
            Text = "商品入库";
            Load += FormGoodsPutIn_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtCode;
        private TextBox txtName;
        private Button btRead;
        private Label label4;
        private ComboBox cbType;
        private Label label5;
        private TextBox txtStorePrice;
        private Label label6;
        private TextBox txtSalePrice;
        private Label label7;
        private TextBox txtDiscount;
        private Label label8;
        private TextBox txtNumber;
        private Label label9;
        private Button btPutIn;
        private Button btCancel;
    }
}