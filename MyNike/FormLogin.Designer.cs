namespace MyNike
{
    partial class FormLogin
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
            btLogin = new Button();
            txtPwd = new TextBox();
            txtAcc = new TextBox();
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // btLogin
            // 
            btLogin.Location = new Point(115, 171);
            btLogin.Name = "btLogin";
            btLogin.Size = new Size(94, 29);
            btLogin.TabIndex = 9;
            btLogin.Text = "登陆";
            btLogin.UseVisualStyleBackColor = true;
            btLogin.Click += btLogin_Click;
            // 
            // txtPwd
            // 
            txtPwd.Location = new Point(115, 119);
            txtPwd.Name = "txtPwd";
            txtPwd.Size = new Size(199, 27);
            txtPwd.TabIndex = 8;
            txtPwd.Text = "123456";
            // 
            // txtAcc
            // 
            txtAcc.Location = new Point(115, 80);
            txtAcc.Name = "txtAcc";
            txtAcc.Size = new Size(199, 27);
            txtAcc.TabIndex = 7;
            txtAcc.Text = "13587690674";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(55, 122);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 6;
            label2.Text = "密码：";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 80);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 5;
            label1.Text = "用户名：";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label3.ForeColor = Color.Red;
            label3.Location = new Point(115, 20);
            label3.Name = "label3";
            label3.Size = new Size(129, 37);
            label3.TabIndex = 10;
            label3.Text = "用户登陆";
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(365, 225);
            Controls.Add(label3);
            Controls.Add(btLogin);
            Controls.Add(txtPwd);
            Controls.Add(txtAcc);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "系统登陆";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btLogin;
        private TextBox txtPwd;
        private TextBox txtAcc;
        private Label label2;
        private Label label1;
        private Label label3;
    }
}