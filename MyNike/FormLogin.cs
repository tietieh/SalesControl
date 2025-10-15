using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MyNike.Manage;

namespace MyNike
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btLogin_Click(object sender, EventArgs e)
        {
            if (this.txtAcc.Text.Equals("") || this.txtPwd.Text.Equals(""))
            {
                MessageBox.Show("用户名和密码不能为空");
                return;
            }
            DBhelper.PrepareSql("select * from SalesMan where Mobile = @Mobile and Pwd = @Pwd");
            DBhelper.SetParameter("Mobile", this.txtAcc.Text);
            DBhelper.SetParameter("Pwd", this.txtPwd.Text);
            DataTable dt = new DataTable();
            dt = DBhelper.ExecQuery();
            if (dt.Rows.Count == 1)
            {
                if (dt.Rows[0]["Role"].ToString().Equals("导购员"))
                {
                    MessageBox.Show("只有店长和收银员可以登陆系统");
                    return;
                }
                if (dt.Rows[0]["Role"].ToString().Equals("店长"))
                {
                    LoginConfig.SalesmanID = int.Parse(dt.Rows[0]["SalesmanID"].ToString());
                    LoginConfig.SalesmanName = dt.Rows[0]["SalesmanName"].ToString();
                    LoginConfig.Mobile = dt.Rows[0]["SalesmanID"].ToString();
                    LoginConfig.Role = dt.Rows[0]["Role"].ToString();
                    FormMain formMain = new FormMain();
                    formMain.Show();
                    this.Hide();
                    return;
                }
                if (dt.Rows[0]["Role"].ToString().Equals("收银员"))
                {
                    LoginConfig.SalesmanID = int.Parse(dt.Rows[0]["SalesmanID"].ToString());
                    LoginConfig.SalesmanName = dt.Rows[0]["SalesmanName"].ToString();
                    LoginConfig.Mobile = dt.Rows[0]["SalesmanID"].ToString();
                    LoginConfig.Role = dt.Rows[0]["Role"].ToString();
                    FormCash formCash = new FormCash();
                    formCash.Show();
                    this.Hide();
                    return;
                }
                return;
            }
            else
            {
                MessageBox.Show("用户名或密码错误");
            }
        }
    }
}
