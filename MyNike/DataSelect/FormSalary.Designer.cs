namespace MyNike.DataSelect
{
    partial class FormSalary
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
            dTPStart = new DateTimePicker();
            dTPEnd = new DateTimePicker();
            label2 = new Label();
            label3 = new Label();
            cbTimeSelect = new ComboBox();
            button1 = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 0;
            label1.Text = "工资月份";
            // 
            // dTPStart
            // 
            dTPStart.Location = new Point(202, 37);
            dTPStart.Name = "dTPStart";
            dTPStart.Size = new Size(166, 27);
            dTPStart.TabIndex = 1;
            // 
            // dTPEnd
            // 
            dTPEnd.Location = new Point(411, 37);
            dTPEnd.Name = "dTPEnd";
            dTPEnd.Size = new Size(165, 27);
            dTPEnd.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(145, 40);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 3;
            label2.Text = "日期：";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(377, 40);
            label3.Name = "label3";
            label3.Size = new Size(24, 20);
            label3.TabIndex = 3;
            label3.Text = "至";
            // 
            // cbTimeSelect
            // 
            cbTimeSelect.FormattingEnabled = true;
            cbTimeSelect.Items.AddRange(new object[] { "本月", "上个月" });
            cbTimeSelect.Location = new Point(598, 36);
            cbTimeSelect.Name = "cbTimeSelect";
            cbTimeSelect.Size = new Size(94, 28);
            cbTimeSelect.TabIndex = 4;
            cbTimeSelect.Text = "本月";
            cbTimeSelect.SelectedIndexChanged += cbTimeSelect_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.Location = new Point(718, 36);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 5;
            button1.Text = "核    算";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(1, 85);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(931, 364);
            dataGridView1.TabIndex = 6;
            // 
            // FormSalary
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(932, 450);
            Controls.Add(dataGridView1);
            Controls.Add(button1);
            Controls.Add(cbTimeSelect);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dTPEnd);
            Controls.Add(dTPStart);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormSalary";
            Text = "工资核算";
            Load += FormSalary_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DateTimePicker dTPStart;
        private DateTimePicker dTPEnd;
        private Label label2;
        private Label label3;
        private ComboBox cbTimeSelect;
        private Button button1;
        private DataGridView dataGridView1;
    }
}